//#define FILTER_TIMING_TEST

using System;
using AngelLoader.DataClasses;
using static AngelLoader.GameSupport;
using static AngelLoader.Global;

namespace AngelLoader;

internal static class Filtering
{
    /// <summary>
    /// Very simple "fuzzy" search, only finds exact strings or strings present with other chars in between.
    /// <br/>
    /// Does no Levenshtein or anything fancy.
    /// </summary>
    /// <param name="hay"></param>
    /// <param name="needle"></param>
    /// <returns></returns>
    private static (bool Matched, bool ExactMatch)
    ContainsI_Subsequence(this string hay, string needle)
    {
        var fail = (false, false);

        int hayLength = hay.Length;
        int needleLength = needle.Length;

        if (needleLength == 0) return fail;
        // Don't do a needle > hay length check, because we want to support many duplicate chars (possibly
        // beyond the hay length) in the needle

        /*
        This algo sometimes rejects results that have the actual exact string in them, and if you try to
        tune it so it doesn't, then it gets other problems. It's just too simplistic to really work that
        well, so do a strict check first to cover that case.
        */
        if (hay.ContainsI(needle)) return (true, true);

        // Repetition everywhere so that we make sure only the ascii path runs if it's ascii, because with
        // big if((this and that) or that) statements, the non-ascii path always runs even if we're ascii and
        // blah.

        int needleUsed = 0;
        int skippedInARow = 0;

        char needleFirstChar = needle[0];

        int startIndex = -1;
        for (int i = 0; i < hayLength; i++)
        {
            if (BothAreAscii(hay[i], needleFirstChar))
            {
                if (hay[i].EqualsIAscii(needleFirstChar))
                {
                    startIndex = i;
                    break;
                }
            }
            else if (hay[i].EqualsIAscii(needleFirstChar) || hay[i].ToString().EqualsI(needleFirstChar.ToString()))
            {
                startIndex = i;
                break;
            }
        }

        if (startIndex == -1) return fail;

        for (int i = startIndex; i < hayLength; ++i)
        {
            if (needleUsed == needleLength)
            {
                return (true, false);
            }

            if (skippedInARow > 2) return fail;

            char hayChar = hay[i];
            char needleChar = needle[needleUsed];

            // Don't allocate unless we need to...
            if (BothAreAscii(hayChar, needleChar))
            {
                if (hayChar.EqualsIAscii(needleChar))
                {
                    skippedInARow = 0;
                    char lastChar;
                    char currentChar;
                    do
                    {
                        ++needleUsed;
                        lastChar = needleChar;
                    } while (needleUsed < needleLength - 1 && ((currentChar = needle[needleUsed]).EqualsIAscii(lastChar) || char.IsWhiteSpace(currentChar)));
                }
                else if (!char.IsWhiteSpace(hayChar))
                {
                    ++skippedInARow;
                }
            }
            else
            {
                if (hayChar.EqualsIAscii(needleChar) || hayChar.ToString().EqualsI(needleChar.ToString()))
                {
                    skippedInARow = 0;
                    char lastChar;
                    do
                    {
                        ++needleUsed;
                        lastChar = needleChar;
                    } while (needleUsed < needleLength - 1 && needle[needleUsed].EqualsIAscii(lastChar));
                }
                else if (!char.IsWhiteSpace(hayChar))
                {
                    ++skippedInARow;
                }
            }
        }

        return (needleUsed == needleLength, false);
    }

    internal static (bool Matched, bool ExactMatch)
    ContainsI_TextFilter(this string hay, string needle)
    {
        if (Config.EnableFuzzySearch)
        {
            return hay.ContainsI_Subsequence(needle);
        }
        else
        {
            bool contains = hay.ContainsI(needle);
            return (contains, contains);
        }
    }

    internal static (bool Matched, bool ExactMatch)
    FMTitleContains_AllTests(FanMission fm, string title, string titleTrimmed)
    {
        const int archiveMinLength = 3;
        const int archiveMaxLength = 4;

        bool extIsArchive = fm.Archive.ExtIsArchive();
        if (extIsArchive &&
            // Efficiency to avoid full equality comparison if possible
            titleTrimmed.Length.IsBetween(archiveMinLength, archiveMaxLength) &&
            titleTrimmed[0] == '.' &&
            // @RAR: Rule of three, let's pack these away in an array or something
            (titleTrimmed.EqualsI(".zip") ||
             titleTrimmed.EqualsI(".7z") ||
             titleTrimmed.EqualsI(".rar")))
        {
            bool matched = fm.Archive.EndsWithI(titleTrimmed);
            return (matched, matched);
        }
        else
        {
            var titleContains = fm.Title.ContainsI_TextFilter(title);
            return titleContains.Matched
                ? titleContains
                : extIsArchive
                    ? (fm.Archive.IndexOf(title, 0, fm.Archive.LastIndexOf('.'), StringComparison.OrdinalIgnoreCase) > -1, true)
                    // @T1R: Will we have TDM-like FMs where they're always installed and in the same place?
                    : fm.Game == Game.TDM ? (fm.DisplayArchive.IndexOf(title, 0, StringComparison.OrdinalIgnoreCase) > -1, true)
                    : (false, false);
        }
    }

    private static bool FilterTags(
        FMCategoriesCollection fmTags,
        FMCategoriesCollection andTags,
        FMCategoriesCollection orTags,
        FMCategoriesCollection notTags)
    {
        if (fmTags.Count == 0 && notTags.Count == 0)
        {
            return false;
        }

        // I don't ever want to see these damn things again

        #region And

        if (andTags.Count > 0)
        {
            bool andPass = true;
            foreach (CatAndTagsList andTag in andTags)
            {
                if (!fmTags.TryGetValue(andTag.Category, out FMTagsCollection? match))
                {
                    andPass = false;
                    break;
                }

                if (andTag.Tags.Count > 0)
                {
                    foreach (string andTagTag in andTag.Tags)
                    {
                        if (!match.Contains(andTagTag))
                        {
                            andPass = false;
                            break;
                        }
                    }

                    if (!andPass) break;
                }
            }

            if (!andPass)
            {
                return false;
            }
        }

        #endregion

        #region Or

        if (orTags.Count > 0)
        {
            bool orPass = false;
            foreach (CatAndTagsList orTag in orTags)
            {
                if (!fmTags.TryGetValue(orTag.Category, out FMTagsCollection? match))
                {
                    continue;
                }

                if (orTag.Tags.Count > 0)
                {
                    foreach (string orTagTag in orTag.Tags)
                    {
                        if (match.Contains(orTagTag))
                        {
                            orPass = true;
                            break;
                        }
                    }

                    if (orPass) break;
                }
                else
                {
                    orPass = true;
                }
            }

            if (!orPass)
            {
                return false;
            }
        }

        #endregion

        #region Not

        if (notTags.Count > 0)
        {
            bool notPass = true;
            foreach (CatAndTagsList notTag in notTags)
            {
                if (!fmTags.TryGetValue(notTag.Category, out FMTagsCollection? match))
                {
                    continue;
                }

                if (notTag.Tags.Count == 0)
                {
                    notPass = false;
                    continue;
                }

                if (notTag.Tags.Count > 0)
                {
                    foreach (string notTagTag in notTag.Tags)
                    {
                        if (match.Contains(notTagTag))
                        {
                            notPass = false;
                            break;
                        }
                    }

                    if (!notPass) break;
                }
            }

            if (!notPass)
            {
                return false;
            }
        }

        #endregion

        return true;
    }

    internal static (FanMission? TitleExactMatch, FanMission? AuthorExactMatch)
    SetFilter()
    {
#if DEBUG || (Release_Testing && !RT_StartupOnly)
        Core.View.SetDebug2Text(int.TryParseInvariant(Core.View.GetDebug2Text(), out int result) ? (result + 1).ToStrInv() : "1");
#endif

#if FILTER_TIMING_TEST
        System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
#endif

        (FanMission? titleExactMatch, FanMission? authorExactMatch) ret = (null, null);

        Filter viewFilter = Core.View.GetFilter();

        #region Set filters that are stored in control state

        viewFilter.Title = Core.View.GetTitleFilter();
        viewFilter.Author = Core.View.GetAuthorFilter();

        viewFilter.Games = Core.View.GetGameFiltersEnabled();

        viewFilter.Finished = FinishedState.Null;
        if (Core.View.GetFinishedFilter()) viewFilter.Finished |= FinishedState.Finished;
        if (Core.View.GetUnfinishedFilter()) viewFilter.Finished |= FinishedState.Unfinished;

        #endregion

        ListFast<int> filterShownIndexList = Core.View.GetFilterShownIndexList();

        // Match capacity at the start and then add without grow checks for perf
        filterShownIndexList.EnsureCapacity(FMsViewList.Count);
        filterShownIndexList.ClearFast();

        // Only ever add to the filter shown index list, don't subtract, as that requires constantly copying list
        // items and is therefore like eight trillion times slower.

        string title = viewFilter.Title;
        string author = viewFilter.Author;
        bool titleIsWhitespace = title.IsWhiteSpace();
        string titleTrimmed = title.Trim();
        bool authorIsWhitespace = author.IsWhiteSpace();
        bool showUnsupported = Core.View.GetShowUnsupportedFilter();
        FMCategoriesCollection andTags = viewFilter.Tags.AndTags;
        FMCategoriesCollection orTags = viewFilter.Tags.OrTags;
        FMCategoriesCollection notTags = viewFilter.Tags.NotTags;
        bool ratingIsSet = viewFilter.RatingIsSet();
        int filterRatingFrom = viewFilter.RatingFrom;
        int filterRatingTo = viewFilter.RatingTo;
        DateTime? filterReleaseDateFrom = viewFilter.ReleaseDateFrom;
        DateTime? filterReleaseDateTo = viewFilter.ReleaseDateTo;
        bool releaseDateFilterSet = filterReleaseDateFrom != null || filterReleaseDateTo != null;
        DateTime? filterLastPlayedFrom = viewFilter.LastPlayedFrom;
        DateTime? filterLastPlayedTo = viewFilter.LastPlayedTo;
        bool lastPlayedFilterSet = filterLastPlayedFrom != null || filterLastPlayedTo != null;
        bool showAvailable = Core.View.GetShowUnavailableFMsFilter();
        FinishedState finished = viewFilter.Finished;
        Game games = viewFilter.Games;

        for (int i = 0; i < FMsViewList.Count; i++)
        {
            FanMission fm = FMsViewList[i];

            // Always show pinned FMs, but filter out recent ones as normal.
            if (!fm.Pinned)
            {
                (bool Match, bool ExactMatch) match;

                #region Title

                if (!titleIsWhitespace)
                {
                    if (!(match = FMTitleContains_AllTests(fm, title, titleTrimmed)).Match)
                    {
                        continue;
                    }
                    else if (match.ExactMatch && ret.titleExactMatch == null)
                    {
                        ret.titleExactMatch = fm;
                    }
                }

                #endregion

                #region Author

                if (!authorIsWhitespace)
                {
                    if (!(match = fm.Author.ContainsI_TextFilter(author)).Match)
                    {
                        continue;
                    }
                    else if (match.ExactMatch && ret.authorExactMatch == null)
                    {
                        ret.authorExactMatch = fm;
                    }
                }

                #endregion

                #region Tags

                if (andTags.Count > 0 ||
                    orTags.Count > 0 ||
                    notTags.Count > 0)
                {
                    if (!FilterTags(fm.Tags, andTags, orTags, notTags)) continue;
                }

                #endregion

                #region Rating

                if (ratingIsSet)
                {
                    int fmRating = fm.Rating;
                    if (fmRating < filterRatingFrom || fmRating > filterRatingTo)
                    {
                        continue;
                    }
                }

                #endregion

                #region Release date

                if (releaseDateFilterSet)
                {
                    if (fm.ReleaseDate.DateTime == null ||
                        (filterReleaseDateFrom != null &&
                         fm.ReleaseDate.DateTime.Value.Date.CompareTo(filterReleaseDateFrom.Value.Date) < 0) ||
                        (filterReleaseDateTo != null &&
                         fm.ReleaseDate.DateTime.Value.Date.CompareTo(filterReleaseDateTo.Value.Date) > 0))
                    {
                        continue;
                    }
                }

                #endregion

                #region Last played

                if (lastPlayedFilterSet)
                {
                    if (fm.LastPlayed.DateTime == null ||
                        (filterLastPlayedFrom != null &&
                         fm.LastPlayed.DateTime.Value.Date.CompareTo(filterLastPlayedFrom.Value.Date) < 0) ||
                        (filterLastPlayedTo != null &&
                         fm.LastPlayed.DateTime.Value.Date.CompareTo(filterLastPlayedTo.Value.Date) > 0))
                    {
                        continue;
                    }
                }

                #endregion

                #region Finished

                if (finished > FinishedState.Null)
                {
                    uint fmFinished = fm.FinishedOn;
                    bool fmFinishedOnUnknown = fm.FinishedOnUnknown;

                    if (((fmFinished > 0 || fmFinishedOnUnknown) &&
                         !finished.HasFlagFast(FinishedState.Finished)) ||
                        (fmFinished == 0 && !fmFinishedOnUnknown &&
                         !finished.HasFlagFast(FinishedState.Unfinished)))
                    {
                        continue;
                    }
                }

                #endregion
            }

            #region Marked unavailable

            if (!showAvailable)
            {
                if (fm.MarkedUnavailable)
                {
                    continue;
                }
            }
            else
            {
                if (!fm.MarkedUnavailable)
                {
                    continue;
                }
            }

            #endregion

            #region Show unsupported

            if (!showUnsupported)
            {
                if (fm.Game == Game.Unsupported)
                {
                    continue;
                }
            }

            #endregion

            #region Games

            if (games > Game.Null)
            {
                if (GameIsKnownAndSupported(fm.Game) &&
                    (Config.GameOrganization == GameOrganization.ByTab ||
                     // Hide recent FMs that don't match the game filter, but not pinned ones
                     !fm.Pinned
                     ) &&
                    !games.HasFlagFast(fm.Game))
                {
                    continue;
                }
            }

            #endregion

            filterShownIndexList.AddFast(i);
        }

#if FILTER_TIMING_TEST
        sw.Stop();
        System.Diagnostics.Trace.WriteLine("Filter took: " + sw.Elapsed);
#endif

        return ret;
    }
}
