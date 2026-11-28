#define FenGen_ConfigDest

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using AngelLoader.DataClasses;
using static AngelLoader.GameSupport;
using static AngelLoader.Misc;
using static AngelLoader.Utils;

namespace AngelLoader;

// We still don't generate this, because complication yadda yadda.
// But we use a game prefix detector that brings back the per-game automation at runtime, but way faster
// than before. So we're only a little slower than full code generation, but way less error-prone than fully
// manually written per-game duplicated code.

// This file should have had sections from the start, but now that it got released without, we can't really
// change it without breaking compatibility. Oh well.

// A note about floats:
// When storing and reading floats, it's imperative that we specify InvariantInfo. Otherwise the decimal
// separator is culture-dependent, and it could end up as ',' when we expect '.'. And then we could end up
// with "5.001" being "5,001", and now we're in for a bad time.

internal static partial class Ini
{
    private enum ConfigField
    {
        Config_SettingsTab_Set,
        Config_SettingsWindowSize_Set,
        Config_SettingsWindowSplitterDistance_Set,
        Config_SettingsPathsVScrollPos_Set,
        Config_SettingsAppearanceVScrollPos_Set,
        Config_SettingsAudioFilesVScrollPos_Set,
        Config_SettingsOtherVScrollPos_Set,
        Config_SettingsThiefBuddyVScrollPos_Set,
        Config_SettingsUpdateVScrollPos_Set,
        Config_SettingsIOThreadingVScrollPos_Set,
        Config_LaunchGamesWithSteam_Set,
        Config_SteamExe_Set,
        Config_RunThiefBuddyOnFMPlay_Set,
        Config_FMsBackupPath_Set,
        Config_FMArchivePath_Set,
        Config_FMArchivePathsIncludeSubfolders_Set,
        Config_GameOrganization_Set,
        Config_UseShortGameTabNames_Set,
        Config_EnableArticles_Set,
        Config_Articles_Set,
        Config_MoveArticlesToEnd_Set,
        Config_RatingDisplayStyle_Set,
        Config_RatingUseStars_Set,
        Config_DateFormat_Set,
        Config_DateCustomFormat1_Set,
        Config_DateCustomSeparator1_Set,
        Config_DateCustomFormat2_Set,
        Config_DateCustomSeparator2_Set,
        Config_DateCustomFormat3_Set,
        Config_DateCustomSeparator3_Set,
        Config_DateCustomFormat4_Set,
        Config_DaysRecent_Set,
        Config_ConvertWAVsTo16BitOnInstall_Set,
        Config_ConvertMP3sToWAVsOnInstall_ND128_Set,
        Config_ConvertOGGsToWAVsOnInstall_Set,
        Config_UseOldMantlingForOldDarkFMs_Set,
        Config_HideUninstallButton_Set,
        Config_HideFMListZoomButtons_Set,
        Config_HideExitButton_Set,
        Config_HideWebSearchButton_Set,
        Config_ConfirmInstall_Set,
        Config_ConfirmUninstall_Set,
        Config_BackupFMData_Set,
        Config_BackupAlwaysAsk_Set,
        Config_Language_Set,
        Config_WebSearchUrl_Set,
        Config_ConfirmPlayOnDCOrEnter_Set,
        Config_VisualTheme_Set,
        Config_FilterVisibleTitle_Set,
        Config_FilterVisibleAuthor_Set,
        Config_FilterVisibleReleaseDate_Set,
        Config_FilterVisibleLastPlayed_Set,
        Config_FilterVisibleTags_Set,
        Config_FilterVisibleFinishedState_Set,
        Config_FilterVisibleRating_Set,
        Config_FilterVisibleShowUnsupported_Set,
        Config_FilterVisibleShowUnavailable_Set,
        Config_FilterVisibleShowRecentAtTop_Set,
        Config_FilterGames_Set,
        Config_FilterTitle_Set,
        Config_FilterAuthor_Set,
        Config_FilterReleaseDateFrom_Set,
        Config_FilterReleaseDateTo_Set,
        Config_FilterLastPlayedFrom_Set,
        Config_FilterLastPlayedTo_Set,
        Config_FilterFinishedStates_Set,
        Config_FilterRatingFrom_Set,
        Config_FilterRatingTo_Set,
        Config_FilterTagsAnd_Set,
        Config_FilterTagsOr_Set,
        Config_FilterTagsNot_Set,
        Config_NewMantling_Set,
        Config_DisabledMods_Set,
        Config_Exe_Set,
        Config_UseSteam_Set,
        Config_GameFilterVisible_Set,
        Config_SelFMInstDir_Set,
        Config_SelFMIndexFromTop_Set,
        Config_ShowRecentAtTop_Set,
        Config_ShowUnsupported_Set,
        Config_ShowUnavailableFMs_Set,
        Config_FMsListFontSizeInPoints_Set,
        Config_SortedColumn_Set,
        Config_SortDirection_Set,
#if DateAccTest
        Config_ColumnDateAccuracy_Set,
#endif
        Config_ColumnGame_Set,
        Config_ColumnInstalled_Set,
        Config_ColumnMisCount_Set,
        Config_ColumnTitle_Set,
        Config_ColumnArchive_Set,
        Config_ColumnAuthor_Set,
        Config_ColumnSize_Set,
        Config_ColumnRating_Set,
        Config_ColumnFinished_Set,
        Config_ColumnReleaseDate_Set,
        Config_ColumnLastPlayed_Set,
        Config_ColumnDateAdded_Set,
        Config_ColumnPlayTime_Set,
        Config_ColumnDisabledMods_Set,
        Config_ColumnComment_Set,
        Config_MainWindowState_Set,
        Config_MainWindowSize_Set,
        Config_MainWindowLocation_Set,
        Config_MainSplitterPercent_Set,
        Config_TopSplitterPercent_Set,
        Config_BottomSplitterPercent_Set,
        Config_TopFMTabsPanelCollapsed_Set,
        Config_BottomFMTabsPanelCollapsed_Set,
        Config_GameTab_Set,
        Config_FMTab_Set,
        Config_FMTab2_Set,
        Config_StatsTabPosition_Set,
        Config_StatsTabVisible_Set,
        Config_EditFMTabPosition_Set,
        Config_EditFMTabVisible_Set,
        Config_CommentTabPosition_Set,
        Config_CommentTabVisible_Set,
        Config_TagsTabPosition_Set,
        Config_TagsTabVisible_Set,
        Config_PatchTabPosition_Set,
        Config_PatchTabVisible_Set,
        Config_ModsTabPosition_Set,
        Config_ModsTabVisible_Set,
        Config_ScreenshotsTabPosition_Set,
        Config_ScreenshotsTabVisible_Set,
        Config_ReadmeZoomFactor_Set,
        Config_ReadmeUseFixedWidthFont_Set,
        Config_EnableCharacterDetailFix_Set,
        Config_PlayOriginalSeparateButtons_Set,
        Config_AskedToScanForMisCounts_Set,
        Config_EnableFuzzySearch_Set,
        Config_CheckForUpdates_Set,
        Config_ScreenshotGammaPercent_Set,
        Config_IOThreadsMode_Set,
        Config_CustomIOThreadCount_Set,
        Config_DriveMultithreadingLevel_Set,
        Config_ShowPresetTags_Set,
        Config_ExcludeSoundDirsFromBackupAndRestore_Set,
        Config_GameFilterVisibleT1_Set,
        Config_GameFilterVisibleT2_Set,
        Config_GameFilterVisibleT3_Set,
        Config_GameFilterVisibleSS2_Set,
    }

    private static Dictionary<string, ConfigField>
    CreateConfigDictionary() => new(CachedKeyComparer)
    {
        #region Settings window state

        { "SettingsTab", ConfigField.Config_SettingsTab_Set },
        { "SettingsWindowSize", ConfigField.Config_SettingsWindowSize_Set },
        { "SettingsWindowSplitterDistance", ConfigField.Config_SettingsWindowSplitterDistance_Set },
        { "SettingsPathsVScrollPos", ConfigField.Config_SettingsPathsVScrollPos_Set },
        { "SettingsAppearanceVScrollPos", ConfigField.Config_SettingsAppearanceVScrollPos_Set },
        { "SettingsAudioFilesVScrollPos", ConfigField.Config_SettingsAudioFilesVScrollPos_Set },
        { "SettingsOtherVScrollPos", ConfigField.Config_SettingsOtherVScrollPos_Set },
        { "SettingsThiefBuddyVScrollPos", ConfigField.Config_SettingsThiefBuddyVScrollPos_Set },
        { "SettingsUpdateVScrollPos", ConfigField.Config_SettingsUpdateVScrollPos_Set },
        { "SettingsIOThreadingVScrollPos", ConfigField.Config_SettingsIOThreadingVScrollPos_Set },

        #endregion

        { "LaunchGamesWithSteam", ConfigField.Config_LaunchGamesWithSteam_Set },
        { "SteamExe", ConfigField.Config_SteamExe_Set },
        { "RunThiefBuddyOnFMPlay", ConfigField.Config_RunThiefBuddyOnFMPlay_Set },
        { "FMsBackupPath", ConfigField.Config_FMsBackupPath_Set },
        { "FMArchivePath", ConfigField.Config_FMArchivePath_Set },
        { "FMArchivePathsIncludeSubfolders", ConfigField.Config_FMArchivePathsIncludeSubfolders_Set },
        { "GameOrganization", ConfigField.Config_GameOrganization_Set },
        { "UseShortGameTabNames", ConfigField.Config_UseShortGameTabNames_Set },
        { "EnableArticles", ConfigField.Config_EnableArticles_Set },
        { "Articles", ConfigField.Config_Articles_Set },
        { "MoveArticlesToEnd", ConfigField.Config_MoveArticlesToEnd_Set },
        { "RatingDisplayStyle", ConfigField.Config_RatingDisplayStyle_Set },
        { "RatingUseStars", ConfigField.Config_RatingUseStars_Set },

        #region Date format

        { "DateFormat", ConfigField.Config_DateFormat_Set },
        { "DateCustomFormat1", ConfigField.Config_DateCustomFormat1_Set },
        { "DateCustomSeparator1", ConfigField.Config_DateCustomSeparator1_Set },
        { "DateCustomFormat2", ConfigField.Config_DateCustomFormat2_Set },
        { "DateCustomSeparator2", ConfigField.Config_DateCustomSeparator2_Set },
        { "DateCustomFormat3", ConfigField.Config_DateCustomFormat3_Set },
        { "DateCustomSeparator3", ConfigField.Config_DateCustomSeparator3_Set },
        { "DateCustomFormat4", ConfigField.Config_DateCustomFormat4_Set },

        #endregion

        { "DaysRecent", ConfigField.Config_DaysRecent_Set },
        { "ConvertWAVsTo16BitOnInstall", ConfigField.Config_ConvertWAVsTo16BitOnInstall_Set },
        { "ConvertMP3sToWAVsOnInstall_ND128", ConfigField.Config_ConvertMP3sToWAVsOnInstall_ND128_Set },
        { "ConvertOGGsToWAVsOnInstall", ConfigField.Config_ConvertOGGsToWAVsOnInstall_Set },
        { "UseOldMantlingForOldDarkFMs", ConfigField.Config_UseOldMantlingForOldDarkFMs_Set },
        { "HideUninstallButton", ConfigField.Config_HideUninstallButton_Set },
        { "HideFMListZoomButtons", ConfigField.Config_HideFMListZoomButtons_Set },
        { "HideExitButton", ConfigField.Config_HideExitButton_Set },
        { "HideWebSearchButton", ConfigField.Config_HideWebSearchButton_Set },
        { "ConfirmBeforeInstall", ConfigField.Config_ConfirmInstall_Set },
        { "ConfirmUninstall", ConfigField.Config_ConfirmUninstall_Set },
        { "BackupFMData", ConfigField.Config_BackupFMData_Set },
        { "BackupAlwaysAsk", ConfigField.Config_BackupAlwaysAsk_Set },
        { "Language", ConfigField.Config_Language_Set },
        { "WebSearchUrl", ConfigField.Config_WebSearchUrl_Set },
        { "ConfirmPlayOnDCOrEnter", ConfigField.Config_ConfirmPlayOnDCOrEnter_Set },
        { "VisualTheme", ConfigField.Config_VisualTheme_Set },

        #region Filter visibilities

        { "FilterVisibleTitle", ConfigField.Config_FilterVisibleTitle_Set },
        { "FilterVisibleAuthor", ConfigField.Config_FilterVisibleAuthor_Set },
        { "FilterVisibleReleaseDate", ConfigField.Config_FilterVisibleReleaseDate_Set },
        { "FilterVisibleLastPlayed", ConfigField.Config_FilterVisibleLastPlayed_Set },
        { "FilterVisibleTags", ConfigField.Config_FilterVisibleTags_Set },
        { "FilterVisibleFinishedState", ConfigField.Config_FilterVisibleFinishedState_Set },
        { "FilterVisibleRating", ConfigField.Config_FilterVisibleRating_Set },
        { "FilterVisibleShowUnsupported", ConfigField.Config_FilterVisibleShowUnsupported_Set },
        { "FilterVisibleShowUnavailable", ConfigField.Config_FilterVisibleShowUnavailable_Set },
        { "FilterVisibleShowRecentAtTop", ConfigField.Config_FilterVisibleShowRecentAtTop_Set },

        #endregion

        #region Filter values

        { "FilterGames", ConfigField.Config_FilterGames_Set },
        { "FilterTitle", ConfigField.Config_FilterTitle_Set },
        { "FilterAuthor", ConfigField.Config_FilterAuthor_Set },
        { "FilterReleaseDateFrom", ConfigField.Config_FilterReleaseDateFrom_Set },
        { "FilterReleaseDateTo", ConfigField.Config_FilterReleaseDateTo_Set },
        { "FilterLastPlayedFrom", ConfigField.Config_FilterLastPlayedFrom_Set },
        { "FilterLastPlayedTo", ConfigField.Config_FilterLastPlayedTo_Set },
        { "FilterFinishedStates", ConfigField.Config_FilterFinishedStates_Set },
        { "FilterRatingFrom", ConfigField.Config_FilterRatingFrom_Set },
        { "FilterRatingTo", ConfigField.Config_FilterRatingTo_Set },
        { "FilterTagsAnd", ConfigField.Config_FilterTagsAnd_Set },
        { "FilterTagsOr", ConfigField.Config_FilterTagsOr_Set },
        { "FilterTagsNot", ConfigField.Config_FilterTagsNot_Set },

        #endregion

        #region Per-game fields

        { "NewMantling", ConfigField.Config_NewMantling_Set },

        { "DisabledMods", ConfigField.Config_DisabledMods_Set },

        { "Exe", ConfigField.Config_Exe_Set },

        { "UseSteam", ConfigField.Config_UseSteam_Set },

        { "GameFilterVisible", ConfigField.Config_GameFilterVisible_Set },

        { "SelFMInstDir", ConfigField.Config_SelFMInstDir_Set },
        { "SelFMIndexFromTop", ConfigField.Config_SelFMIndexFromTop_Set },

        #endregion

        { "ShowRecentAtTop", ConfigField.Config_ShowRecentAtTop_Set },
        { "ShowUnsupported", ConfigField.Config_ShowUnsupported_Set },
        { "ShowUnavailableFMs", ConfigField.Config_ShowUnavailableFMs_Set },
        { "FMsListFontSizeInPoints", ConfigField.Config_FMsListFontSizeInPoints_Set },

        { "SortedColumn", ConfigField.Config_SortedColumn_Set },
        { "SortDirection", ConfigField.Config_SortDirection_Set },

        #region Columns

#if DateAccTest
        { "ColumnDateAccuracy", ConfigField.Config_ColumnDateAccuracy_Set },
#endif
        { "ColumnGame", ConfigField.Config_ColumnGame_Set },
        { "ColumnInstalled", ConfigField.Config_ColumnInstalled_Set },
        { "ColumnMissionCount", ConfigField.Config_ColumnMisCount_Set },
        { "ColumnTitle", ConfigField.Config_ColumnTitle_Set },
        { "ColumnArchive", ConfigField.Config_ColumnArchive_Set },
        { "ColumnAuthor", ConfigField.Config_ColumnAuthor_Set },
        { "ColumnSize", ConfigField.Config_ColumnSize_Set },
        { "ColumnRating", ConfigField.Config_ColumnRating_Set },
        { "ColumnFinished", ConfigField.Config_ColumnFinished_Set },
        { "ColumnReleaseDate", ConfigField.Config_ColumnReleaseDate_Set },
        { "ColumnLastPlayed", ConfigField.Config_ColumnLastPlayed_Set },
        { "ColumnDateAdded", ConfigField.Config_ColumnDateAdded_Set },
        { "ColumnPlayTime", ConfigField.Config_ColumnPlayTime_Set },
        { "ColumnDisabledMods", ConfigField.Config_ColumnDisabledMods_Set },
        { "ColumnComment", ConfigField.Config_ColumnComment_Set },

        #endregion

        { "MainWindowState", ConfigField.Config_MainWindowState_Set },
        { "MainWindowSize", ConfigField.Config_MainWindowSize_Set },
        { "MainWindowLocation", ConfigField.Config_MainWindowLocation_Set },

        { "MainSplitterPercent", ConfigField.Config_MainSplitterPercent_Set },
        { "TopSplitterPercent", ConfigField.Config_TopSplitterPercent_Set },
        { "BottomSplitterPercent", ConfigField.Config_BottomSplitterPercent_Set },
        { "TopRightPanelCollapsed", ConfigField.Config_TopFMTabsPanelCollapsed_Set },
        { "BottomRightPanelCollapsed", ConfigField.Config_BottomFMTabsPanelCollapsed_Set },
        { "GameTab", ConfigField.Config_GameTab_Set },

        #region FM tabs

        { "SelectedTab1", ConfigField.Config_FMTab_Set },
        { "SelectedTab2", ConfigField.Config_FMTab2_Set },

        { "StatsTabPosition", ConfigField.Config_StatsTabPosition_Set },
        { "StatsTabVisible", ConfigField.Config_StatsTabVisible_Set },

        { "EditFMTabPosition", ConfigField.Config_EditFMTabPosition_Set },
        { "EditFMTabVisible", ConfigField.Config_EditFMTabVisible_Set },

        { "CommentTabPosition", ConfigField.Config_CommentTabPosition_Set },
        { "CommentTabVisible", ConfigField.Config_CommentTabVisible_Set },

        { "TagsTabPosition", ConfigField.Config_TagsTabPosition_Set },
        { "TagsTabVisible", ConfigField.Config_TagsTabVisible_Set },

        { "PatchTabPosition", ConfigField.Config_PatchTabPosition_Set },
        { "PatchTabVisible", ConfigField.Config_PatchTabVisible_Set },

        { "ModsTabPosition", ConfigField.Config_ModsTabPosition_Set },
        { "ModsTabVisible", ConfigField.Config_ModsTabVisible_Set },

        { "ScreenshotsTabPosition", ConfigField.Config_ScreenshotsTabPosition_Set },
        { "ScreenshotsTabVisible", ConfigField.Config_ScreenshotsTabVisible_Set },

        #endregion

        { "ReadmeZoomFactor", ConfigField.Config_ReadmeZoomFactor_Set },
        { "ReadmeUseFixedWidthFont", ConfigField.Config_ReadmeUseFixedWidthFont_Set },
        { "EnableCharacterDetailFix", ConfigField.Config_EnableCharacterDetailFix_Set },

        { "PlayOriginalSeparateButtons", ConfigField.Config_PlayOriginalSeparateButtons_Set },
        { "AskedToScanForMisCounts", ConfigField.Config_AskedToScanForMisCounts_Set },
        { "EnableFuzzySearch", ConfigField.Config_EnableFuzzySearch_Set },
        { "CheckForUpdates", ConfigField.Config_CheckForUpdates_Set },
        { "ScreenshotGammaPercent", ConfigField.Config_ScreenshotGammaPercent_Set },

        { "IOThreadsMode", ConfigField.Config_IOThreadsMode_Set },
        { "CustomIOThreadCount", ConfigField.Config_CustomIOThreadCount_Set },
        { "DriveMultithreadingLevel", ConfigField.Config_DriveMultithreadingLevel_Set },

        { "ShowPresetTags", ConfigField.Config_ShowPresetTags_Set },
        { "ExcludeSoundDirsFromBackupAndRestore", ConfigField.Config_ExcludeSoundDirsFromBackupAndRestore_Set },

        #region Backward compatibility

        { "TopRightTab", ConfigField.Config_FMTab_Set },

        /*
        I put the game type as the suffix rather than the prefix on these for some reason, and then put
        them in the next public release. So now I have to support reading them suffixed. But let's just
        write them out prefixed from now on to nip this inconsistency in the bud. That way we don't have
        to add suffix support to our prefix detector and slow it down with a weird edge case.
        Note that even if we add more games, we don't have to - and shouldn't - add them here.
        Because the old app versions that need these won't support the new games anyway, and the new app
        versions that support the new games will also have the new prefixed format in the config.
        Or else they'll be reading from an old config that won't have data for the new game(s) anyway.
        */

        { "GameFilterVisibleT1", ConfigField.Config_GameFilterVisibleT1_Set },
        { "GameFilterVisibleT2", ConfigField.Config_GameFilterVisibleT2_Set },
        { "GameFilterVisibleT3", ConfigField.Config_GameFilterVisibleT3_Set },
        { "GameFilterVisibleSS2", ConfigField.Config_GameFilterVisibleSS2_Set },

        #endregion
    };

    // Read only the theme, hopefully from the top, for perf
    internal static (VisualTheme Theme, bool FollowSystemTheme)
    ReadThemeFromConfigIni(string path)
    {
        try
        {
            using StreamReader sr = new(path);
            while (sr.ReadLine() is { } line)
            {
                string lineT = line.Trim();
                if (lineT.StartsWithFast("VisualTheme="))
                {
                    if (lineT.ValueEqualsIAscii("FollowSystemTheme", 12))
                    {
                        return (Core.GetSystemTheme(), true);
                    }
                    else if (lineT.ValueEqualsIAscii("Dark", 12))
                    {
                        return (VisualTheme.Dark, false);
                    }
                    else
                    {
                        return (VisualTheme.Classic, false);
                    }
                }
            }

            return (Core.GetSystemTheme(), true);
        }
        catch
        {
            return (Core.GetSystemTheme(), true);
        }
    }

    internal static unsafe void ReadConfigIni(string path, ConfigData config)
    {
        List<string> iniLines = File_ReadAllLines_List(path);

        // We only read config once on startup, so GC the dictionary after we're done with it
        var configDict = CreateConfigDictionary();

        for (int li = 0; li < iniLines.Count; li++)
        {
            string lineTS = iniLines[li].TrimStart();

            if (lineTS.Length == 0 || lineTS[0] == ';') continue;

            int eqIndex = lineTS.IndexOf('=');
            if (eqIndex > -1)
            {
                string valRaw = lineTS.Substring(eqIndex + 1);
                string valTrimmed = valRaw.Trim();

                GameIndex gameIndex = GameIndex.Thief1;
                bool ignoreGameIndex = true;

                for (int sgcI = 0; sgcI < SupportedGameCount; sgcI++)
                {
                    GameIndex loopGameIndex = (GameIndex)sgcI;
                    string prefix = GetGamePrefix(loopGameIndex);
                    if (lineTS.StartsWithFast(prefix))
                    {
                        gameIndex = loopGameIndex;
                        ignoreGameIndex = false;
                        lineTS = lineTS.Substring(prefix.Length);
                        break;
                    }
                }

                if (configDict.TryGetValue(lineTS, out ConfigField configField))
                {
                    switch (configField)
                    {
                        case ConfigField.Config_SettingsTab_Set:
                        {
                            FieldInfo? field = typeof(SettingsTab).GetField(valTrimmed, _bFlagsEnum);
                            if (field != null)
                            {
                                config.SettingsTab = (SettingsTab)field.GetValue(null);
                            }
                            break;
                        }
                        case ConfigField.Config_SettingsWindowSize_Set:
                        {
                            if (TryParseIntPair(valTrimmed, out int width, out int height))
                            {
                                config.SettingsWindowSize = new Size(width, height);
                            }
                            break;
                        }
                        case ConfigField.Config_SettingsWindowSplitterDistance_Set:
                        {
                            if (int.TryParseInvariant(valTrimmed, out int result))
                            {
                                config.SettingsWindowSplitterDistance = result;
                            }
                            break;
                        }
                        case ConfigField.Config_SettingsPathsVScrollPos_Set:
                        {
                            if (int.TryParseInvariant(valTrimmed, out int result))
                            {
                                config.SetSettingsTabVScrollPos(SettingsTab.Paths, result);
                            }
                            break;
                        }
                        case ConfigField.Config_SettingsAppearanceVScrollPos_Set:
                        {
                            if (int.TryParseInvariant(valTrimmed, out int result))
                            {
                                config.SetSettingsTabVScrollPos(SettingsTab.Appearance, result);
                            }
                            break;
                        }
                        case ConfigField.Config_SettingsAudioFilesVScrollPos_Set:
                        {
                            if (int.TryParseInvariant(valTrimmed, out int result))
                            {
                                config.SetSettingsTabVScrollPos(SettingsTab.AudioFiles, result);
                            }
                            break;
                        }
                        case ConfigField.Config_SettingsOtherVScrollPos_Set:
                        {
                            if (int.TryParseInvariant(valTrimmed, out int result))
                            {
                                config.SetSettingsTabVScrollPos(SettingsTab.Other, result);
                            }
                            break;
                        }
                        case ConfigField.Config_SettingsThiefBuddyVScrollPos_Set:
                        {
                            if (int.TryParseInvariant(valTrimmed, out int result))
                            {
                                config.SetSettingsTabVScrollPos(SettingsTab.ThiefBuddy, result);
                            }
                            break;
                        }
                        case ConfigField.Config_SettingsUpdateVScrollPos_Set:
                        {
                            if (int.TryParseInvariant(valTrimmed, out int result))
                            {
                                config.SetSettingsTabVScrollPos(SettingsTab.Update, result);
                            }
                            break;
                        }
                        case ConfigField.Config_SettingsIOThreadingVScrollPos_Set:
                        {
                            if (int.TryParseInvariant(valTrimmed, out int result))
                            {
                                config.SetSettingsTabVScrollPos(SettingsTab.IOThreading, result);
                            }
                            break;
                        }
                        case ConfigField.Config_LaunchGamesWithSteam_Set:
                        {
                            config.LaunchGamesWithSteam = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_SteamExe_Set:
                        {
                            config.SteamExe = valTrimmed;
                            break;
                        }
                        case ConfigField.Config_RunThiefBuddyOnFMPlay_Set:
                        {
                            FieldInfo? field = typeof(RunThiefBuddyOnFMPlay).GetField(valTrimmed, _bFlagsEnum);
                            if (field != null)
                            {
                                config.RunThiefBuddyOnFMPlay = (RunThiefBuddyOnFMPlay)field.GetValue(null);
                            }
                            break;
                        }
                        case ConfigField.Config_FMsBackupPath_Set:
                        {
                            config.FMsBackupPath = valTrimmed;
                            break;
                        }
                        case ConfigField.Config_FMArchivePath_Set:
                        {
                            config.FMArchivePaths.Add(valTrimmed);
                            break;
                        }
                        case ConfigField.Config_FMArchivePathsIncludeSubfolders_Set:
                        {
                            config.FMArchivePathsIncludeSubfolders = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_GameOrganization_Set:
                        {
                            FieldInfo? field = typeof(GameOrganization).GetField(valTrimmed, _bFlagsEnum);
                            if (field != null)
                            {
                                config.GameOrganization = (GameOrganization)field.GetValue(null);
                            }
                            break;
                        }
                        case ConfigField.Config_UseShortGameTabNames_Set:
                        {
                            config.UseShortGameTabNames = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_EnableArticles_Set:
                        {
                            config.EnableArticles = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_Articles_Set:
                        {
                            string[] articles = valTrimmed.Split(CA_Comma, StringSplitOptions.RemoveEmptyEntries);
                            for (int a = 0; a < articles.Length; a++)
                            {
                                articles[a] = articles[a].Trim();
                            }
                            config.Articles.ClearAndAdd_Small(articles.Distinct(StringComparer.OrdinalIgnoreCase).ToArray());
                            break;
                        }
                        case ConfigField.Config_MoveArticlesToEnd_Set:
                        {
                            config.MoveArticlesToEnd = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_RatingDisplayStyle_Set:
                        {
                            FieldInfo? field = typeof(RatingDisplayStyle).GetField(valTrimmed, _bFlagsEnum);
                            if (field != null)
                            {
                                config.RatingDisplayStyle = (RatingDisplayStyle)field.GetValue(null);
                            }
                            break;
                        }
                        case ConfigField.Config_RatingUseStars_Set:
                        {
                            config.RatingUseStars = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_DateFormat_Set:
                        {
                            FieldInfo? field = typeof(DateFormat).GetField(valTrimmed, _bFlagsEnum);
                            if (field != null)
                            {
                                config.DateFormat = (DateFormat)field.GetValue(null);
                            }
                            break;
                        }
                        case ConfigField.Config_DateCustomFormat1_Set:
                        {
                            config.DateCustomFormat1 = valRaw;
                            break;
                        }
                        case ConfigField.Config_DateCustomSeparator1_Set:
                        {
                            config.DateCustomSeparator1 = valRaw;
                            break;
                        }
                        case ConfigField.Config_DateCustomFormat2_Set:
                        {
                            config.DateCustomFormat2 = valRaw;
                            break;
                        }
                        case ConfigField.Config_DateCustomSeparator2_Set:
                        {
                            config.DateCustomSeparator2 = valRaw;
                            break;
                        }
                        case ConfigField.Config_DateCustomFormat3_Set:
                        {
                            config.DateCustomFormat3 = valRaw;
                            break;
                        }
                        case ConfigField.Config_DateCustomSeparator3_Set:
                        {
                            config.DateCustomSeparator3 = valRaw;
                            break;
                        }
                        case ConfigField.Config_DateCustomFormat4_Set:
                        {
                            config.DateCustomFormat4 = valRaw;
                            break;
                        }
                        case ConfigField.Config_DaysRecent_Set:
                        {
                            if (uint.TryParseInvariant(valTrimmed, out uint result))
                            {
                                config.DaysRecent = result;
                            }
                            break;
                        }
                        case ConfigField.Config_ConvertOGGsToWAVsOnInstall_Set:
                        {
                            config.ConvertOGGsToWAVsOnInstall = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_ConvertWAVsTo16BitOnInstall_Set:
                        {
                            config.ConvertWAVsTo16BitOnInstall = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_ConvertMP3sToWAVsOnInstall_ND128_Set:
                        {
                            config.ConvertMP3sToWAVsOnInstall_ND128 = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_UseOldMantlingForOldDarkFMs_Set:
                        {
                            config.UseOldMantlingForOldDarkFMs = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_HideUninstallButton_Set:
                        {
                            config.HideUninstallButton = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_HideFMListZoomButtons_Set:
                        {
                            config.HideFMListZoomButtons = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_HideExitButton_Set:
                        {
                            config.HideExitButton = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_HideWebSearchButton_Set:
                        {
                            config.HideWebSearchButton = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_ConfirmInstall_Set:
                        {
                            FieldInfo? field = typeof(ConfirmBeforeInstall).GetField(valTrimmed, _bFlagsEnum);
                            if (field != null)
                            {
                                config.ConfirmBeforeInstall = (ConfirmBeforeInstall)field.GetValue(null);
                            }
                            break;
                        }
                        case ConfigField.Config_ConfirmUninstall_Set:
                        {
                            config.ConfirmUninstall = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_BackupFMData_Set:
                        {
                            FieldInfo? field = typeof(BackupFMData).GetField(valTrimmed, _bFlagsEnum);
                            if (field != null)
                            {
                                config.BackupFMData = (BackupFMData)field.GetValue(null);
                            }
                            break;
                        }
                        case ConfigField.Config_BackupAlwaysAsk_Set:
                        {
                            config.BackupAlwaysAsk = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_Language_Set:
                        {
                            config.Language = valTrimmed;
                            break;
                        }
                        case ConfigField.Config_WebSearchUrl_Set:
                        {
                            config.SetWebSearchUrl(gameIndex, valRaw);
                            break;
                        }
                        case ConfigField.Config_ConfirmPlayOnDCOrEnter_Set:
                        {
                            config.ConfirmPlayOnDCOrEnter = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_VisualTheme_Set:
                        {
                            if (valTrimmed == "FollowSystemTheme")
                            {
                                config.FollowSystemTheme = true;
                                config.VisualTheme = Core.GetSystemTheme();
                            }
                            else
                            {
                                config.FollowSystemTheme = false;
                                FieldInfo? field = typeof(VisualTheme).GetField(valTrimmed, _bFlagsEnum);
                                if (field != null)
                                {
                                    config.VisualTheme = (VisualTheme)field.GetValue(null);
                                }
                            }
                            break;
                        }
                        case ConfigField.Config_FilterVisibleTitle_Set:
                        {
                            config.FilterControlVisibilities[(int)HideableFilterControls.Title] = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_FilterVisibleAuthor_Set:
                        {
                            config.FilterControlVisibilities[(int)HideableFilterControls.Author] = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_FilterVisibleReleaseDate_Set:
                        {
                            config.FilterControlVisibilities[(int)HideableFilterControls.ReleaseDate] = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_FilterVisibleLastPlayed_Set:
                        {
                            config.FilterControlVisibilities[(int)HideableFilterControls.LastPlayed] = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_FilterVisibleTags_Set:
                        {
                            config.FilterControlVisibilities[(int)HideableFilterControls.Tags] = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_FilterVisibleFinishedState_Set:
                        {
                            config.FilterControlVisibilities[(int)HideableFilterControls.FinishedState] = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_FilterVisibleRating_Set:
                        {
                            config.FilterControlVisibilities[(int)HideableFilterControls.Rating] = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_FilterVisibleShowUnsupported_Set:
                        {
                            config.FilterControlVisibilities[(int)HideableFilterControls.ShowUnsupported] = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_FilterVisibleShowUnavailable_Set:
                        {
                            config.FilterControlVisibilities[(int)HideableFilterControls.ShowUnavailable] = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_FilterVisibleShowRecentAtTop_Set:
                        {
                            config.FilterControlVisibilities[(int)HideableFilterControls.ShowRecentAtTop] = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_FilterGames_Set:
                        {
                            string[] iniGames = valTrimmed.Split(CA_Comma, StringSplitOptions.RemoveEmptyEntries);
                            foreach (string iniGame in iniGames)
                            {
                                FieldInfo? field = typeof(Game).GetField(iniGame.Trim(), _bFlagsEnum);
                                if (field != null)
                                {
                                    config.Filter.Games |= (Game)field.GetValue(null);
                                }
                            }
                            break;
                        }
                        case ConfigField.Config_FilterTitle_Set:
                        {
                            GetFilter(config, gameIndex, ignoreGameIndex).Title = valRaw;
                            break;
                        }
                        case ConfigField.Config_FilterAuthor_Set:
                        {
                            GetFilter(config, gameIndex, ignoreGameIndex).Author = valRaw;
                            break;
                        }
                        case ConfigField.Config_FilterReleaseDateFrom_Set:
                        {
                            GetFilter(config, gameIndex, ignoreGameIndex).ReleaseDateFrom = ConvertHexUnixDateToDateTime(valTrimmed);
                            break;
                        }
                        case ConfigField.Config_FilterReleaseDateTo_Set:
                        {
                            GetFilter(config, gameIndex, ignoreGameIndex).ReleaseDateTo = ConvertHexUnixDateToDateTime(valTrimmed);
                            break;
                        }
                        case ConfigField.Config_FilterLastPlayedFrom_Set:
                        {
                            GetFilter(config, gameIndex, ignoreGameIndex).LastPlayedFrom = ConvertHexUnixDateToDateTime(valTrimmed);
                            break;
                        }
                        case ConfigField.Config_FilterLastPlayedTo_Set:
                        {
                            GetFilter(config, gameIndex, ignoreGameIndex).LastPlayedTo = ConvertHexUnixDateToDateTime(valTrimmed);
                            break;
                        }
                        case ConfigField.Config_FilterFinishedStates_Set:
                        {
                            ReadFinishedStates(GetFilter(config, gameIndex, ignoreGameIndex), valTrimmed);
                            break;
                        }
                        case ConfigField.Config_FilterRatingFrom_Set:
                        {
                            if (int.TryParseInvariant(valTrimmed, out int result))
                            {
                                GetFilter(config, gameIndex, ignoreGameIndex).RatingFrom = result;
                            }
                            break;
                        }
                        case ConfigField.Config_FilterRatingTo_Set:
                        {
                            if (int.TryParseInvariant(valTrimmed, out int result))
                            {
                                GetFilter(config, gameIndex, ignoreGameIndex).RatingTo = result;
                            }
                            break;
                        }
                        case ConfigField.Config_FilterTagsAnd_Set:
                        {
                            ReadFilterTags(valRaw, GetFilter(config, gameIndex, ignoreGameIndex).Tags.AndTags);
                            break;
                        }
                        case ConfigField.Config_FilterTagsOr_Set:
                        {
                            ReadFilterTags(valRaw, GetFilter(config, gameIndex, ignoreGameIndex).Tags.OrTags);
                            break;
                        }
                        case ConfigField.Config_FilterTagsNot_Set:
                        {
                            ReadFilterTags(valRaw, GetFilter(config, gameIndex, ignoreGameIndex).Tags.NotTags);
                            break;
                        }
                        case ConfigField.Config_NewMantling_Set:
                        {
                            config.SetNewMantling(gameIndex, valTrimmed.EqualsTrue() ? true : valTrimmed.EqualsFalse() ? false : null);
                            break;
                        }
                        case ConfigField.Config_DisabledMods_Set:
                        {
                            config.SetDisabledMods(gameIndex, valTrimmed);
                            break;
                        }
                        case ConfigField.Config_Exe_Set:
                        {
                            config.SetGameExe(gameIndex, valTrimmed);
                            break;
                        }
                        case ConfigField.Config_UseSteam_Set:
                        {
                            config.SetUseSteamSwitch(gameIndex, valTrimmed.EqualsTrue());
                            break;
                        }
                        case ConfigField.Config_GameFilterVisible_Set:
                        {
                            config.GameFilterControlVisibilities[(int)gameIndex] = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_GameFilterVisibleT1_Set:
                        {
                            config.GameFilterControlVisibilities[(int)GameIndex.Thief1] = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_GameFilterVisibleT2_Set:
                        {
                            config.GameFilterControlVisibilities[(int)GameIndex.Thief2] = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_GameFilterVisibleT3_Set:
                        {
                            config.GameFilterControlVisibilities[(int)GameIndex.Thief3] = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_GameFilterVisibleSS2_Set:
                        {
                            config.GameFilterControlVisibilities[(int)GameIndex.SS2] = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_ShowRecentAtTop_Set:
                        {
                            config.ShowRecentAtTop = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_ShowUnsupported_Set:
                        {
                            config.ShowUnsupported = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_ShowUnavailableFMs_Set:
                        {
                            config.ShowUnavailableFMs = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_FMsListFontSizeInPoints_Set:
                        {
                            if (float.TryParseInvariant(valTrimmed, out float result))
                            {
                                config.FMsListFontSizeInPoints = result;
                            }
                            break;
                        }
                        case ConfigField.Config_SortedColumn_Set:
                        {
                            FieldInfo? field = typeof(Column).GetField(valTrimmed, _bFlagsEnum);
                            if (field != null)
                            {
                                config.SortedColumn = (Column)field.GetValue(null);
                            }
                            break;
                        }
                        case ConfigField.Config_SortDirection_Set:
                        {
                            FieldInfo? field = typeof(SortDirection).GetField(valTrimmed, _bFlagsEnum);
                            if (field != null)
                            {
                                config.SortDirection = (SortDirection)field.GetValue(null);
                            }
                            break;
                        }
#if DateAccTest
                        case ConfigField.Config_ColumnDateAccuracy_Set:
                        {
                            AddColumn(config, valTrimmed, Column.DateAccuracy);
                            break;
                        }
#endif
                        case ConfigField.Config_ColumnGame_Set:
                        {
                            AddColumn(config, valTrimmed, Column.Game);
                            break;
                        }
                        case ConfigField.Config_ColumnInstalled_Set:
                        {
                            AddColumn(config, valTrimmed, Column.Installed);
                            break;
                        }
                        case ConfigField.Config_ColumnMisCount_Set:
                        {
                            AddColumn(config, valTrimmed, Column.MissionCount);
                            break;
                        }
                        case ConfigField.Config_ColumnTitle_Set:
                        {
                            AddColumn(config, valTrimmed, Column.Title);
                            break;
                        }
                        case ConfigField.Config_ColumnArchive_Set:
                        {
                            AddColumn(config, valTrimmed, Column.Archive);
                            break;
                        }
                        case ConfigField.Config_ColumnAuthor_Set:
                        {
                            AddColumn(config, valTrimmed, Column.Author);
                            break;
                        }
                        case ConfigField.Config_ColumnSize_Set:
                        {
                            AddColumn(config, valTrimmed, Column.Size);
                            break;
                        }
                        case ConfigField.Config_ColumnRating_Set:
                        {
                            AddColumn(config, valTrimmed, Column.Rating);
                            break;
                        }
                        case ConfigField.Config_ColumnFinished_Set:
                        {
                            AddColumn(config, valTrimmed, Column.Finished);
                            break;
                        }
                        case ConfigField.Config_ColumnReleaseDate_Set:
                        {
                            AddColumn(config, valTrimmed, Column.ReleaseDate);
                            break;
                        }
                        case ConfigField.Config_ColumnLastPlayed_Set:
                        {
                            AddColumn(config, valTrimmed, Column.LastPlayed);
                            break;
                        }
                        case ConfigField.Config_ColumnDateAdded_Set:
                        {
                            AddColumn(config, valTrimmed, Column.DateAdded);
                            break;
                        }
                        case ConfigField.Config_ColumnPlayTime_Set:
                        {
                            AddColumn(config, valTrimmed, Column.PlayTime);
                            break;
                        }
                        case ConfigField.Config_ColumnDisabledMods_Set:
                        {
                            AddColumn(config, valTrimmed, Column.DisabledMods);
                            break;
                        }
                        case ConfigField.Config_ColumnComment_Set:
                        {
                            AddColumn(config, valTrimmed, Column.Comment);
                            break;
                        }
                        case ConfigField.Config_SelFMInstDir_Set:
                        {
                            GetSelectedFM(config, gameIndex, ignoreGameIndex).InstalledName = valTrimmed;
                            break;
                        }
                        case ConfigField.Config_SelFMIndexFromTop_Set:
                        {
                            if (int.TryParseInvariant(valTrimmed, out int result))
                            {
                                GetSelectedFM(config, gameIndex, ignoreGameIndex).IndexFromTop = result;
                            }
                            break;
                        }
                        case ConfigField.Config_MainWindowState_Set:
                        {
                            FieldInfo? field = typeof(WindowState).GetField(valTrimmed, _bFlagsEnum);
                            if (field != null)
                            {
                                config.MainWindowState = (WindowState)field.GetValue(null);
                            }
                            break;
                        }
                        case ConfigField.Config_MainWindowSize_Set:
                        {
                            if (TryParseIntPair(valTrimmed, out int width, out int height))
                            {
                                config.MainWindowSize = new Size(width, height);
                            }
                            break;
                        }
                        case ConfigField.Config_MainWindowLocation_Set:
                        {
                            if (TryParseIntPair(valTrimmed, out int x, out int y))
                            {
                                config.MainWindowLocation = new Point(x, y);
                            }
                            break;
                        }
                        case ConfigField.Config_MainSplitterPercent_Set:
                        {
                            if (float.TryParseInvariant(valTrimmed, out float result))
                            {
                                config.MainSplitterPercent = result;
                            }
                            break;
                        }
                        case ConfigField.Config_TopSplitterPercent_Set:
                        {
                            if (float.TryParseInvariant(valTrimmed, out float result))
                            {
                                config.TopSplitterPercent = result;
                            }
                            break;
                        }
                        case ConfigField.Config_BottomSplitterPercent_Set:
                        {
                            if (float.TryParseInvariant(valTrimmed, out float result))
                            {
                                config.BottomSplitterPercent = result;
                            }
                            break;
                        }
                        case ConfigField.Config_TopFMTabsPanelCollapsed_Set:
                        {
                            config.TopFMTabsPanelCollapsed = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_BottomFMTabsPanelCollapsed_Set:
                        {
                            config.BottomFMTabsPanelCollapsed = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_GameTab_Set:
                        {
                            FieldInfo? field = typeof(GameIndex).GetField(valTrimmed, _bFlagsEnum);
                            if (field != null)
                            {
                                config.GameTab = (GameIndex)field.GetValue(null);
                            }
                            break;
                        }
                        case ConfigField.Config_FMTab_Set:
                        {
                            FieldInfo? field = typeof(FMTab).GetField(valTrimmed, _bFlagsEnum);
                            if (field != null)
                            {
                                config.FMTabsData.SelectedTab = (FMTab)field.GetValue(null);
                            }
                            break;
                        }
                        case ConfigField.Config_FMTab2_Set:
                        {
                            FieldInfo? field = typeof(FMTab).GetField(valTrimmed, _bFlagsEnum);
                            if (field != null)
                            {
                                config.FMTabsData.SelectedTab2 = (FMTab)field.GetValue(null);
                            }
                            break;
                        }
                        case ConfigField.Config_StatsTabPosition_Set:
                        {
                            int.TryParseInvariant(valTrimmed, out int result);
                            config.FMTabsData.GetTab(FMTab.Statistics).DisplayIndex = result;
                            break;
                        }
                        case ConfigField.Config_StatsTabVisible_Set:
                        {
                            SetFMTabVisibility(config, FMTab.Statistics, valTrimmed);
                            break;
                        }
                        case ConfigField.Config_EditFMTabPosition_Set:
                        {
                            int.TryParseInvariant(valTrimmed, out int result);
                            config.FMTabsData.GetTab(FMTab.EditFM).DisplayIndex = result;
                            break;
                        }
                        case ConfigField.Config_EditFMTabVisible_Set:
                        {
                            SetFMTabVisibility(config, FMTab.EditFM, valTrimmed);
                            break;
                        }
                        case ConfigField.Config_CommentTabPosition_Set:
                        {
                            int.TryParseInvariant(valTrimmed, out int result);
                            config.FMTabsData.GetTab(FMTab.Comment).DisplayIndex = result;
                            break;
                        }
                        case ConfigField.Config_CommentTabVisible_Set:
                        {
                            SetFMTabVisibility(config, FMTab.Comment, valTrimmed);
                            break;
                        }
                        case ConfigField.Config_TagsTabPosition_Set:
                        {
                            int.TryParseInvariant(valTrimmed, out int result);
                            config.FMTabsData.GetTab(FMTab.Tags).DisplayIndex = result;
                            break;
                        }
                        case ConfigField.Config_TagsTabVisible_Set:
                        {
                            SetFMTabVisibility(config, FMTab.Tags, valTrimmed);
                            break;
                        }
                        case ConfigField.Config_PatchTabPosition_Set:
                        {
                            int.TryParseInvariant(valTrimmed, out int result);
                            config.FMTabsData.GetTab(FMTab.Patch).DisplayIndex = result;
                            break;
                        }
                        case ConfigField.Config_PatchTabVisible_Set:
                        {
                            SetFMTabVisibility(config, FMTab.Patch, valTrimmed);
                            break;
                        }
                        case ConfigField.Config_ModsTabPosition_Set:
                        {
                            int.TryParseInvariant(valTrimmed, out int result);
                            config.FMTabsData.GetTab(FMTab.Mods).DisplayIndex = result;
                            break;
                        }
                        case ConfigField.Config_ModsTabVisible_Set:
                        {
                            SetFMTabVisibility(config, FMTab.Mods, valTrimmed);
                            break;
                        }
                        case ConfigField.Config_ScreenshotsTabPosition_Set:
                        {
                            int.TryParseInvariant(valTrimmed, out int result);
                            config.FMTabsData.GetTab(FMTab.Screenshots).DisplayIndex = result;
                            break;
                        }
                        case ConfigField.Config_ScreenshotsTabVisible_Set:
                        {
                            SetFMTabVisibility(config, FMTab.Screenshots, valTrimmed);
                            break;
                        }
                        case ConfigField.Config_ReadmeZoomFactor_Set:
                        {
                            if (float.TryParseInvariant(valTrimmed, out float result))
                            {
                                config.ReadmeZoomFactor = result;
                            }
                            break;
                        }
                        case ConfigField.Config_ReadmeUseFixedWidthFont_Set:
                        {
                            config.ReadmeUseFixedWidthFont = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_EnableCharacterDetailFix_Set:
                        {
                            config.EnableCharacterDetailFix = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_PlayOriginalSeparateButtons_Set:
                        {
                            config.PlayOriginalSeparateButtons = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_AskedToScanForMisCounts_Set:
                        {
                            config.AskedToScanForMisCounts = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_EnableFuzzySearch_Set:
                        {
                            config.EnableFuzzySearch = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_CheckForUpdates_Set:
                        {
                            FieldInfo? field = typeof(CheckForUpdates).GetField(valTrimmed, _bFlagsEnum);
                            if (field != null)
                            {
                                config.CheckForUpdates = (CheckForUpdates)field.GetValue(null);
                            }
                            break;
                        }
                        case ConfigField.Config_ScreenshotGammaPercent_Set:
                        {
                            if (int.TryParseInvariant(valTrimmed, out int result))
                            {
                                config.ScreenshotGammaPercent = result;
                            }
                            break;
                        }
                        case ConfigField.Config_IOThreadsMode_Set:
                        {
                            FieldInfo? field = typeof(IOThreadsMode).GetField(valTrimmed, _bFlagsEnum);
                            if (field != null)
                            {
                                config.IOThreadsMode = (IOThreadsMode)field.GetValue(null);
                            }
                            break;
                        }
                        case ConfigField.Config_CustomIOThreadCount_Set:
                        {
                            if (int.TryParseInvariant(valTrimmed, out int result))
                            {
                                config.CustomIOThreadCount = result;
                            }
                            break;
                        }
                        case ConfigField.Config_DriveMultithreadingLevel_Set:
                        {
                            string[] values = valTrimmed.Split(CA_Comma, StringSplitOptions.RemoveEmptyEntries);
                            foreach (string value in values)
                            {
                                string[] letterAndThreadability = value.Split(CA_Colon, StringSplitOptions.RemoveEmptyEntries);
                                if (letterAndThreadability.Length != 2) continue;

                                string letter = letterAndThreadability[0].Trim();
                                if (letter.Length > 0)
                                {
                                    char letterChar = letter[0];

                                    string threadabilityStr = letterAndThreadability[1].Trim();
                                    FieldInfo? field = typeof(DriveMultithreadingLevel).GetField(threadabilityStr, _bFlagsEnum);
                                    if (field != null)
                                    {
                                        config.DriveLettersAndTypes[letterChar] = (DriveMultithreadingLevel)field.GetValue(null);
                                    }
                                }
                            }
                            break;
                        }
                        case ConfigField.Config_ShowPresetTags_Set:
                        {
                            config.ShowPresetTags = valTrimmed.EqualsTrue();
                            break;
                        }
                        case ConfigField.Config_ExcludeSoundDirsFromBackupAndRestore_Set:
                        {
                            // @ND128: Don't save/restore this option for now
                            //config.ExcludeSoundDirsFromBackupAndRestore = valTrimmed.EqualsTrue();
                            break;
                        }

                    }
                }
            }
        }

        // Vital, don't remove!
        FinalizeConfig(config);
    }

    private static void WriteConfigIniInternal(ConfigData config, string fileName)
    {
        using StreamWriter sw = new(fileName, false, Encoding.UTF8);

        /*
        Doing like 'sw.Append("Value").Append('=').AppendLine(config.Value)' makes us smaller because the "Value"
        string can be deduplicated with the one in the reader dictionary, whereas adding a '=' directly inline
        makes it a separate string, bloating up the file a bit. But, appending a '=' is inefficient, so whatever.
        */

        // Put this one first so it can be read quickly so we can get the theme quickly so we can show the
        // themed splash screen quickly
        sw.Append("VisualTheme=");
        if (config.FollowSystemTheme)
        {
            sw.Append("FollowSystemTheme").AppendLine();
        }
        else
        {
            sw.Append(config.VisualTheme).AppendLine();
        }

        #region Settings window

        #region Settings window state

        sw.Append("SettingsTab=").AppendLine(config.SettingsTab);
        sw.Append("SettingsWindowSize=").Append(config.SettingsWindowSize.Width).Append(',').AppendLine(config.SettingsWindowSize.Height);
        sw.Append("SettingsWindowSplitterDistance=").AppendLine(config.SettingsWindowSplitterDistance);

        sw.Append("SettingsPathsVScrollPos=").AppendLine(config.GetSettingsTabVScrollPos(SettingsTab.Paths));
        sw.Append("SettingsAppearanceVScrollPos=").AppendLine(config.GetSettingsTabVScrollPos(SettingsTab.Appearance));
        sw.Append("SettingsAudioFilesVScrollPos=").AppendLine(config.GetSettingsTabVScrollPos(SettingsTab.AudioFiles));
        sw.Append("SettingsOtherVScrollPos=").AppendLine(config.GetSettingsTabVScrollPos(SettingsTab.Other));
        sw.Append("SettingsThiefBuddyVScrollPos=").AppendLine(config.GetSettingsTabVScrollPos(SettingsTab.ThiefBuddy));
        sw.Append("SettingsUpdateVScrollPos=").AppendLine(config.GetSettingsTabVScrollPos(SettingsTab.Update));
        sw.Append("SettingsIOThreadingVScrollPos=").AppendLine(config.GetSettingsTabVScrollPos(SettingsTab.IOThreading));

        #endregion

        for (int i = 0; i < SupportedGameCount; i++)
        {
            GameIndex gameIndex = (GameIndex)i;
            if (GameIsDark(gameIndex))
            {
                string val = config.GetNewMantling(gameIndex) switch
                {
                    true => bool.TrueString,
                    false => bool.FalseString,
                    _ => "",
                };
                sw.Append(GetGamePrefix(gameIndex)).Append("NewMantling=").AppendLine(val);
            }
        }

        for (int i = 0; i < SupportedGameCount; i++)
        {
            GameIndex gameIndex = (GameIndex)i;
            if (GameSupportsMods(gameIndex))
            {
                sw.Append(GetGamePrefix(gameIndex)).Append("DisabledMods=").AppendLine(config.GetDisabledMods(gameIndex).Trim());
            }
        }

        #region Paths

        #region Game exes

        for (int i = 0; i < SupportedGameCount; i++)
        {
            GameIndex gameIndex = (GameIndex)i;
            sw.Append(GetGamePrefix(gameIndex)).Append("Exe=").AppendLine(config.GetGameExe(gameIndex).Trim());
        }

        #endregion

        #region Steam

        sw.Append("LaunchGamesWithSteam=").AppendLine(config.LaunchGamesWithSteam);

        for (int i = 0; i < SupportedGameCount; i++)
        {
            GameIndex gameIndex = (GameIndex)i;
            if (GetGameSteamId(gameIndex).IsEmpty()) continue;
            sw.Append(GetGamePrefix(gameIndex)).Append("UseSteam=").AppendLine(config.GetUseSteamSwitch(gameIndex));
        }

        sw.Append("SteamExe=").AppendLine(config.SteamExe);

        #endregion

        sw.Append("FMsBackupPath=").AppendLine(config.FMsBackupPath.Trim());
        foreach (string path in config.FMArchivePaths)
        {
            sw.Append("FMArchivePath=").AppendLine(path.Trim());
        }
        sw.Append("FMArchivePathsIncludeSubfolders=").AppendLine(config.FMArchivePathsIncludeSubfolders);

        #endregion

        sw.Append("GameOrganization=").AppendLine(config.GameOrganization);
        sw.Append("UseShortGameTabNames=").AppendLine(config.UseShortGameTabNames);

        sw.Append("EnableArticles=").AppendLine(config.EnableArticles);
        sw.Append("Articles=").AppendLine(string.Join(",", config.Articles));
        sw.Append("MoveArticlesToEnd=").AppendLine(config.MoveArticlesToEnd);

        sw.Append("RatingDisplayStyle=").AppendLine(config.RatingDisplayStyle);
        sw.Append("RatingUseStars=").AppendLine(config.RatingUseStars);

        sw.Append("DateFormat=").AppendLine(config.DateFormat);
        sw.Append("DateCustomFormat1=").AppendLine(config.DateCustomFormat1);
        sw.Append("DateCustomSeparator1=").AppendLine(config.DateCustomSeparator1);
        sw.Append("DateCustomFormat2=").AppendLine(config.DateCustomFormat2);
        sw.Append("DateCustomSeparator2=").AppendLine(config.DateCustomSeparator2);
        sw.Append("DateCustomFormat3=").AppendLine(config.DateCustomFormat3);
        sw.Append("DateCustomSeparator3=").AppendLine(config.DateCustomSeparator3);
        sw.Append("DateCustomFormat4=").AppendLine(config.DateCustomFormat4);

        sw.Append("DaysRecent=").AppendLine(config.DaysRecent);

        sw.Append("ConvertOGGsToWAVsOnInstall=").AppendLine(config.ConvertOGGsToWAVsOnInstall);
        sw.Append("ConvertWAVsTo16BitOnInstall=").AppendLine(config.ConvertWAVsTo16BitOnInstall);
        sw.Append("ConvertMP3sToWAVsOnInstall_ND128=").AppendLine(config.ConvertMP3sToWAVsOnInstall_ND128);
        sw.Append("UseOldMantlingForOldDarkFMs=").AppendLine(config.UseOldMantlingForOldDarkFMs);
        sw.Append("HideUninstallButton=").AppendLine(config.HideUninstallButton);
        sw.Append("HideFMListZoomButtons=").AppendLine(config.HideFMListZoomButtons);
        sw.Append("HideExitButton=").AppendLine(config.HideExitButton);
        sw.Append("HideWebSearchButton=").AppendLine(config.HideWebSearchButton);
        sw.Append("ConfirmBeforeInstall=").AppendLine(config.ConfirmBeforeInstall);
        sw.Append("ConfirmUninstall=").AppendLine(config.ConfirmUninstall);
        sw.Append("BackupFMData=").AppendLine(config.BackupFMData);
        sw.Append("BackupAlwaysAsk=").AppendLine(config.BackupAlwaysAsk);
        sw.Append("Language=").AppendLine(config.Language);
        for (int i = 0; i < SupportedGameCount; i++)
        {
            GameIndex gameIndex = (GameIndex)i;
            sw.Append(GetGamePrefix(gameIndex)).Append("WebSearchUrl=").AppendLine(config.GetWebSearchUrl(gameIndex));
        }
        sw.Append("ConfirmPlayOnDCOrEnter=").AppendLine(config.ConfirmPlayOnDCOrEnter);

        sw.Append("RunThiefBuddyOnFMPlay=").AppendLine(config.RunThiefBuddyOnFMPlay);

        #endregion

        #region Filters

        for (int i = 0; i < SupportedGameCount; i++)
        {
            sw.Append(GetGamePrefix((GameIndex)i)).Append("GameFilterVisible=").AppendLine(config.GameFilterControlVisibilities[i].ToString());
        }

        for (int i = 0; i < HideableFilterControlsCount; i++)
        {
            sw.Append("FilterVisible").Append((HideableFilterControls)i).Append('=').AppendLine(config.FilterControlVisibilities[i].ToString());
        }

        StringBuilder tagsToStringSB = new(FMTags.TagsToStringSBInitialCapacity);

        for (int i = 0; i < SupportedGameCount + 1; i++)
        {
            Filter filter = i == 0 ? config.Filter : config.GameTabsState.GetFilter((GameIndex)(i - 1));
            string p = i == 0 ? "" : GetGamePrefix((GameIndex)(i - 1));

            if (i == 0)
            {
                sw.Append("FilterGames=");
                CommaCombineGameFlags(sw, config.Filter.Games);
            }

            sw.Append(p).Append("FilterTitle=").AppendLine(filter.Title);
            sw.Append(p).Append("FilterAuthor=").AppendLine(filter.Author);

            sw.Append(p).Append("FilterReleaseDateFrom=").AppendLine(FilterDate(filter.ReleaseDateFrom));
            sw.Append(p).Append("FilterReleaseDateTo=").AppendLine(FilterDate(filter.ReleaseDateTo));

            sw.Append(p).Append("FilterLastPlayedFrom=").AppendLine(FilterDate(filter.LastPlayedFrom));
            sw.Append(p).Append("FilterLastPlayedTo=").AppendLine(FilterDate(filter.LastPlayedTo));

            sw.Append(p).Append("FilterFinishedStates=");
            CommaCombineFinishedStates(sw, filter.Finished);

            sw.Append(p).Append("FilterRatingFrom=").AppendLine(filter.RatingFrom);
            sw.Append(p).Append("FilterRatingTo=").AppendLine(filter.RatingTo);

            sw.Append(p).Append("FilterTagsAnd=").AppendLine(TagsToString(filter.Tags.AndTags, tagsToStringSB));
            sw.Append(p).Append("FilterTagsOr=").AppendLine(TagsToString(filter.Tags.OrTags, tagsToStringSB));
            sw.Append(p).Append("FilterTagsNot=").AppendLine(TagsToString(filter.Tags.NotTags, tagsToStringSB));
        }

        #endregion

        #region Columns

        sw.Append("SortedColumn=").AppendLine(config.SortedColumn);
        sw.Append("SortDirection=").AppendLine(config.SortDirection);
        sw.Append("ShowRecentAtTop=").AppendLine(config.ShowRecentAtTop);
        sw.Append("ShowUnsupported=").AppendLine(config.ShowUnsupported);
        sw.Append("ShowUnavailableFMs=").AppendLine(config.ShowUnavailableFMs);
        sw.Append("FMsListFontSizeInPoints=").AppendLine(config.FMsListFontSizeInPoints.ToStrInv());

        foreach (ColumnData col in config.Columns)
        {
            sw.Append("Column").Append(col.Id).Append('=').Append(col.DisplayIndex).Append(',').Append(col.Width).Append(',').AppendLine(col.Visible);
        }

        #endregion

        #region Selected FM

        for (int i = 0; i < SupportedGameCount + 1; i++)
        {
            SelectedFM selFM = i == 0 ? config.SelFM : config.GameTabsState.GetSelectedFM((GameIndex)(i - 1));
            string p = i == 0 ? "" : GetGamePrefix((GameIndex)(i - 1));

            sw.Append(p).Append("SelFMInstDir=").AppendLine(selFM.InstalledName);
            sw.Append(p).Append("SelFMIndexFromTop=").AppendLine(selFM.IndexFromTop);
        }

        #endregion

        #region Main window state

        sw.Append("MainWindowState=").AppendLine(config.MainWindowState);

        sw.Append("MainWindowSize=").Append(config.MainWindowSize.Width).Append(',').AppendLine(config.MainWindowSize.Height);
        sw.Append("MainWindowLocation=").Append(config.MainWindowLocation.X).Append(',').AppendLine(config.MainWindowLocation.Y);

        sw.Append("MainSplitterPercent=").AppendLine(config.MainSplitterPercent.ToStrInv());
        sw.Append("TopSplitterPercent=").AppendLine(config.TopSplitterPercent.ToStrInv());
        sw.Append("BottomSplitterPercent=").AppendLine(config.BottomSplitterPercent.ToStrInv());
        sw.Append("TopRightPanelCollapsed=").AppendLine(config.TopFMTabsPanelCollapsed);
        sw.Append("BottomRightPanelCollapsed=").AppendLine(config.BottomFMTabsPanelCollapsed);

        sw.Append("GameTab=").AppendLine(config.GameTab);
        sw.Append("SelectedTab1=").AppendLine(config.FMTabsData.SelectedTab);
        sw.Append("SelectedTab2=").AppendLine(config.FMTabsData.SelectedTab2);

        sw.Append("StatsTabPosition=").AppendLine(config.FMTabsData.GetTab(FMTab.Statistics).DisplayIndex);
        sw.Append("EditFMTabPosition=").AppendLine(config.FMTabsData.GetTab(FMTab.EditFM).DisplayIndex);
        sw.Append("CommentTabPosition=").AppendLine(config.FMTabsData.GetTab(FMTab.Comment).DisplayIndex);
        sw.Append("TagsTabPosition=").AppendLine(config.FMTabsData.GetTab(FMTab.Tags).DisplayIndex);
        sw.Append("PatchTabPosition=").AppendLine(config.FMTabsData.GetTab(FMTab.Patch).DisplayIndex);
        sw.Append("ModsTabPosition=").AppendLine(config.FMTabsData.GetTab(FMTab.Mods).DisplayIndex);
        sw.Append("ScreenshotsTabPosition=").AppendLine(config.FMTabsData.GetTab(FMTab.Screenshots).DisplayIndex);

        sw.Append("StatsTabVisible=").AppendLine(config.FMTabsData.GetTab(FMTab.Statistics).Visible);
        sw.Append("EditFMTabVisible=").AppendLine(config.FMTabsData.GetTab(FMTab.EditFM).Visible);
        sw.Append("CommentTabVisible=").AppendLine(config.FMTabsData.GetTab(FMTab.Comment).Visible);
        sw.Append("TagsTabVisible=").AppendLine(config.FMTabsData.GetTab(FMTab.Tags).Visible);
        sw.Append("PatchTabVisible=").AppendLine(config.FMTabsData.GetTab(FMTab.Patch).Visible);
        sw.Append("ModsTabVisible=").AppendLine(config.FMTabsData.GetTab(FMTab.Mods).Visible);
        sw.Append("ScreenshotsTabVisible=").AppendLine(config.FMTabsData.GetTab(FMTab.Screenshots).Visible);

        sw.Append("ReadmeZoomFactor=").AppendLine(config.ReadmeZoomFactor.ToStrInv());
        sw.Append("ReadmeUseFixedWidthFont=").AppendLine(config.ReadmeUseFixedWidthFont);

        #endregion

        sw.Append("EnableCharacterDetailFix=").AppendLine(config.EnableCharacterDetailFix);
        sw.Append("PlayOriginalSeparateButtons=").AppendLine(config.PlayOriginalSeparateButtons);
        sw.Append("AskedToScanForMisCounts=").AppendLine(config.AskedToScanForMisCounts);
        sw.Append("EnableFuzzySearch=").AppendLine(config.EnableFuzzySearch);
        sw.Append("CheckForUpdates=").AppendLine(config.CheckForUpdates);
        sw.Append("ScreenshotGammaPercent=").AppendLine(config.ScreenshotGammaPercent);

        sw.Append("IOThreadsMode=").AppendLine(config.IOThreadsMode);
        sw.Append("CustomIOThreadCount=").AppendLine(config.CustomIOThreadCount);
        sw.Append("DriveMultithreadingLevel=");
        var driveLettersAndTypes = config.DriveLettersAndTypes.ToArray_SortedByKey();
        for (int i = 0; i < driveLettersAndTypes.Length; i++)
        {
            var item = driveLettersAndTypes[i];
            if (i > 0) sw.Append(',');
            sw.Append(item.Key).Append(':').Append(item.Value);
        }
        sw.AppendLine();

        sw.Append("ShowPresetTags=").AppendLine(config.ShowPresetTags);
        // @ND128: Don't save/restore this option for now
        //sw.Append("ExcludeSoundDirsFromBackupAndRestore=").AppendLine(config.ExcludeSoundDirsFromBackupAndRestore);
    }
}
