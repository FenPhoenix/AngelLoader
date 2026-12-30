#define FenGen_TypeSource

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using JetBrains.Annotations;
using static AL_Common.FenGenAttributes;
using static AngelLoader.GameSupport;
using static AngelLoader.Misc;
using static AngelLoader.Utils;

namespace AngelLoader.DataClasses;

internal sealed class ExpandableDate
{
    private bool _expanded;
    private DateTime? _dateTime;

    internal string UnixDateString = "";

    internal DateTime? DateTime
    {
        get
        {
            if (!_expanded)
            {
                _dateTime = ConvertHexUnixDateToDateTime(UnixDateString);
                _expanded = true;
            }

            return _dateTime;
        }
        set
        {
            _dateTime = value;
            UnixDateString = value != null
                ? new DateTimeOffset((DateTime)value).ToUnixTimeSeconds().ToString("X", CultureInfo.InvariantCulture)
                : "";
            _expanded = true;
        }
    }
}

internal sealed class ExpandableDate_FromTicks
{
    private readonly long _ticks;
    private DateTime? _dateTime;

    public ExpandableDate_FromTicks(long ticks) => _ticks = ticks;

    internal DateTime DateTime
    {
        get
        {
            _dateTime ??= DateTime.FromFileTimeUtc(_ticks).ToLocalTime();
            return (DateTime)_dateTime;
        }
    }
}

public sealed class AltTitlesList
{
    // ~65% of known FMs as of 2024-02-16 have <2 alternate titles
    private object? _values;

    public int Count;

    [MemberNotNull(nameof(_values))]
    private void InitValuesToList()
    {
        if (_values is not List<string>)
        {
            _values = new List<string>();
        }
    }

    public void Add(string value)
    {
        if (Count == 0)
        {
            _values = value;
        }
        else
        {
            string? prevSingle = _values as string;
            InitValuesToList();
            List<string> list = Unsafe.As<List<string>>(_values);
            if (prevSingle != null)
            {
                list.Add(prevSingle);
            }
            list.Add(value);
        }
        ++Count;
    }

    public void ClearAndAddTitleAndAltTitles(string title, string[] altTitles)
    {
        _values = title;
        Count = 1;

        if (altTitles.Length == 0) return;

        string? prevSingle = _values as string;
        InitValuesToList();
        List<string> list = Unsafe.As<List<string>>(_values);
        if (prevSingle != null)
        {
            list.Add(prevSingle);
        }
        list.AddRange_Small(altTitles);
        Count += altTitles.Length;
    }

    public void Clear()
    {
        if (_values is string)
        {
            _values = "";
        }
        else if (_values != null)
        {
            Unsafe.As<List<string>>(_values).Clear();
        }
        Count = 0;
    }

    public string this[int index]
    {
        get
        {
            if (index == 0 && _values is string str)
            {
                return str;
            }
            else if (_values != null)
            {
                return Unsafe.As<List<string>>(_values)[index];
            }
            else
            {
                ThrowHelper.IndexOutOfRange();
                return null;
            }
        }
    }
}

/*
@MEM(Readme code pages collection):
A List is half the size of a Dictionary (40 bytes vs. 80 bytes). If we wanted to be maximally compact even in the
worst case, we could use a List. That means linear searches, but the most readmes any known FM has is 8, and it's
almost unimaginable that any non-troll FM would have enough for a linear search to become a problem.
*/
public sealed class ReadmeCodePagesCollection
{
    // ~77% of known FMs as of 2024-02-16 have <2 readmes
    private object? _values;

    #region Massive disgusting hack

    // Because of enumerators being allocated 8 trillion times, let's do this horrible thing where the generated
    // FMData.ini writer code does the type switch itself.

    public bool TryGetDictionary([NotNullWhen(true)] out DictionaryI<int>? result)
    {
        if (_values is DictionaryI<int> dict)
        {
            result = dict;
            return true;
        }
        else
        {
            result = null;
            return false;
        }
    }

    private static readonly KeyValuePair<string, int> _blankSingle = new();

    public bool TryGetSingle(out KeyValuePair<string, int> result)
    {
        if (_values is KeyValuePair<string, int> single)
        {
            result = single;
            return true;
        }
        else
        {
            result = _blankSingle;
            return false;
        }
    }

    #endregion

    [MemberNotNull(nameof(_values))]
    private void InitValuesToDict()
    {
        if (_values is not DictionaryI<int>)
        {
            _values = new DictionaryI<int>();
        }
    }

    public bool TryGetValue(string key, out int value)
    {
        if (_values != null)
        {
            if (_values is KeyValuePair<string, int> single)
            {
                if (key == single.Key)
                {
                    value = single.Value;
                    return true;
                }
            }
            else if (_values is DictionaryI<int> dict)
            {
                return dict.TryGetValue(key, out value);
            }
        }

        value = 0;
        return false;
    }

    public int this[string key]
    {
        set
        {
            if (_values == null)
            {
                _values = new KeyValuePair<string, int>(key, value);
            }
            else if (_values is KeyValuePair<string, int> single)
            {
                if (key.EqualsI(single.Key))
                {
                    _values = new KeyValuePair<string, int>(key, value);
                }
                else
                {
                    InitValuesToDict();
                    DictionaryI<int> dict = Unsafe.As<DictionaryI<int>>(_values);
                    dict[single.Key] = single.Value;
                    dict[key] = value;
                }
            }
            else
            {
                DictionaryI<int> dict = Unsafe.As<DictionaryI<int>>(_values);
                dict[key] = value;
            }
        }
    }
}

// IMPORTANT: Do not rename elements or compatibility will break!
[Flags]
[FenGenEnumNames]
[FenGenEnumCount]
internal enum CustomResources : ushort
{
    None = 0,
    Map = 1,
    Automap = 2,
    Scripts = 4,
    Textures = 8,
    Sounds = 16,
    Objects = 32,
    Creatures = 64,
    Motions = 128,
    Movies = 256,
    Subtitles = 512,
}

[Flags]
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
[FenGenEnumCount(-1)]
public enum Difficulty : uint
{
    None = 0,
    Normal = 1,
    Hard = 2,
    Expert = 4,
    Extreme = 8,
}

#if DateAccTest
public enum DateAccuracy
{
    Null,
    Red,
    Yellow,
    Green,
}
#endif

/// <summary>
/// Cheesy hack to make sure exceptions are thrown in the same places as before - on access of the path properties.
/// And because we're not actually modifying the global config object anymore, we're thread-safe now too.
/// </summary>
public sealed class DarkLoaderBackupContext
{
    private readonly Exception? DarkLoaderBackupPathException;
    private readonly Exception? DarkLoaderOriginalBackupPathException;

    public DarkLoaderBackupContext()
    {
        try
        {
            _darkLoaderBackupPath = Path.Combine(Global.Config.FMsBackupPath, Paths.DarkLoaderSaveBakDir);
            DarkLoaderBackupPathException = null;
        }
        catch (Exception ex)
        {
            _darkLoaderBackupPath = "";
            DarkLoaderBackupPathException = ex;
        }

        try
        {
            _darkLoaderOriginalBackupPath = Path.Combine(Global.Config.FMsBackupPath, Paths.DarkLoaderSaveOrigBakDir);
            DarkLoaderOriginalBackupPathException = null;
        }
        catch (Exception ex)
        {
            _darkLoaderOriginalBackupPath = "";
            DarkLoaderOriginalBackupPathException = ex;
        }
    }

    private readonly string _darkLoaderBackupPath;
    public string DarkLoaderBackupPath =>
        DarkLoaderBackupPathException == null
            ? _darkLoaderBackupPath
            : throw DarkLoaderBackupPathException;

    private readonly string _darkLoaderOriginalBackupPath;
    public string DarkLoaderOriginalBackupPath =>
        DarkLoaderOriginalBackupPathException == null
            ? _darkLoaderOriginalBackupPath
            : throw DarkLoaderOriginalBackupPathException;
}

#region Columns

public sealed class ColumnData
{
    public Column Id;

    private int _displayIndex;
    public int DisplayIndex { get => _displayIndex; set => _displayIndex = value.Clamp(0, ColumnCount - 1); }

    private int _width = Defaults.ColumnWidth;
    public int Width { get => _width; set => _width = value.Clamp(Defaults.MinColumnWidth, 65536); }

    public bool Visible = true;
}

public sealed class ColumnDataArray
{
    private readonly ColumnData[] _columns;

    public ColumnDataArray()
    {
        _columns = new ColumnData[ColumnCount];
        // Must set the display indexes, otherwise we crash!
        for (int i = 0; i < ColumnCount; i++)
        {
            _columns[i] = new ColumnData { Id = (Column)i, DisplayIndex = i };
        }
    }

    public ColumnData this[int index] => _columns[index];

    public IEnumerator<ColumnData> GetEnumerator()
    {
        foreach (ColumnData column in _columns)
        {
            yield return column;
        }
    }

    public ColumnDataArray OrderById()
    {
        ColumnData[] columnsArray = _columns.OrderBy(static x => x.Id).ToArray();
        ColumnDataArray ret = new();
        for (int i = 0; i < ColumnCount; i++)
        {
            ret._columns[i] = columnsArray[i];
        }
        return ret;
    }

    public ColumnDataArray OrderByDisplayIndex()
    {
        ColumnData[] columnsArray = _columns.OrderBy(static x => x.DisplayIndex).ToArray();
        ColumnDataArray ret = new();
        for (int i = 0; i < ColumnCount; i++)
        {
            ret._columns[i] = columnsArray[i];
        }
        return ret;
    }

    public void CopyTo(ColumnDataArray dest) => Array.Copy(_columns, dest._columns, ColumnCount);
}

[FenGenEnumCount]
[FenGenEnumumeratedArray]
public enum Column
{
#if DateAccTest
    DateAccuracy,
#endif
    Game,
    Installed,
    MissionCount,
    Title,
    Archive,
    Author,
    Size,
    Rating,
    Finished,
    ReleaseDate,
    LastPlayed,
    DateAdded,
    PlayTime,
    DisabledMods,
    Comment,
}

#endregion

[FenGenEnumCount]
public enum HideableFilterControls
{
    Title,
    Author,
    ReleaseDate,
    LastPlayed,
    Tags,
    FinishedState,
    Rating,
    ShowUnsupported,
    ShowUnavailable,
    ShowRecentAtTop,
}

internal enum GameOrganization
{
    ByTab,
    OneList,
}

public enum RatingDisplayStyle
{
    NewDarkLoader,
    FMSel,
}

internal enum DateFormat
{
    CurrentCultureShort,
    CurrentCultureLong,
    Custom,
}

[Flags]
internal enum FinishedState : uint
{
    Null = 0,
    Finished = 1,
    Unfinished = 2,
}

internal enum BackupFMData
{
    SavesAndScreensOnly,
    AllChangedFiles,
}

internal enum ConfirmBeforeInstall
{
    Always,
    OnlyForMultiple,
    Never,
}

internal enum RunThiefBuddyOnFMPlay
{
    Always,
    Ask,
    Never,
}

public enum VisualTheme
{
    Classic,
    Dark,
}

public enum CheckForUpdates
{
    FirstTimeAsk,
    True,
    False,
}

public enum IOThreadsMode
{
    Auto,
    Custom,
}

public enum IOThreadingLevel
{
    Read,
    ReadWrite,
}

public enum DriveMultithreadingLevel
{
    Single,
    Read,
    ReadWrite,
    Auto,
}

public enum ThreadablePathType
{
    FMInstallPath,
    BackupPath,
    ArchivePath,
    TempPath,
    FMCachePath,
}

#region FM tabs

// IMPORTANT(FM tabs enum): Do not rename members, they're used in the config file
[FenGenEnumCount]
[FenGenEnumumeratedArray]
internal enum FMTab
{
    Statistics,
    EditFM,
    Comment,
    Tags,
    Patch,
    Mods,
    Screenshots,
}

public enum FMTabVisibleIn
{
    None,
    Top,
    Bottom,
}

internal sealed class FMTabData
{
    private int _displayIndex;
    internal int DisplayIndex { get => _displayIndex; set => _displayIndex = value.Clamp(0, FMTabCount - 1); }

    internal FMTabVisibleIn Visible = FMTabVisibleIn.Top;
}

internal sealed class FMTabsData
{
    internal readonly FMTabData[] Tabs = InitializedArray<FMTabData>(FMTabCount);

    internal FMTab SelectedTab = FMTab.Statistics;
    internal FMTab SelectedTab2 = FMTab.Statistics;

    internal FMTabsData() => ResetAllDisplayIndexes();

    internal FMTabData GetTab(FMTab tab) => Tabs[(int)tab];

    internal void EnsureValidity()
    {
        #region Fallback if multiple tabs have the same display index

        HashSet<int> displayIndexesSet = new();
        foreach (FMTabData tab in Tabs)
        {
            if (!displayIndexesSet.Add(tab.DisplayIndex))
            {
                ResetAllDisplayIndexes();
                break;
            }
        }

        #endregion

        if (NoneVisible()) SetAllVisible(FMTabVisibleIn.Top);

        // Fallback if selected tab is not marked as visible
        if (GetTab(SelectedTab).Visible != FMTabVisibleIn.Top)
        {
            for (int i = 0; i < FMTabCount; i++)
            {
                if (Tabs[i].Visible == FMTabVisibleIn.Top)
                {
                    SelectedTab = (FMTab)i;
                    break;
                }
            }
        }
        if (GetTab(SelectedTab2).Visible != FMTabVisibleIn.Bottom)
        {
            for (int i = 0; i < FMTabCount; i++)
            {
                if (Tabs[i].Visible == FMTabVisibleIn.Bottom)
                {
                    SelectedTab2 = (FMTab)i;
                    break;
                }
            }
        }
    }

    private bool NoneVisible()
    {
        foreach (FMTabData tab in Tabs)
        {
            if (tab.Visible != FMTabVisibleIn.None) return false;
        }
        return true;
    }

    private void SetAllVisible(FMTabVisibleIn visible)
    {
        foreach (FMTabData tab in Tabs)
        {
            tab.Visible = visible;
        }
    }

    private void ResetAllDisplayIndexes()
    {
        for (int i = 0; i < Tabs.Length; i++)
        {
            Tabs[i].DisplayIndex = i;
        }
    }
}

#endregion

#region Filter

public sealed class Filter
{
    internal void ClearAll(bool clearGames = true)
    {
        ClearTitle();
        ClearAuthor();
        if (clearGames) ClearGames();
        ClearTags();
        ClearRating();
        ClearReleaseDate();
        ClearLastPlayed();
        ClearFinished();
    }

    internal void ClearHideableFilter(HideableFilterControls filter)
    {
        switch (filter)
        {
            case HideableFilterControls.Title:
                ClearTitle();
                break;
            case HideableFilterControls.Author:
                ClearAuthor();
                break;
            case HideableFilterControls.ReleaseDate:
                ClearReleaseDate();
                break;
            case HideableFilterControls.LastPlayed:
                ClearLastPlayed();
                break;
            case HideableFilterControls.Tags:
                ClearTags();
                break;
            case HideableFilterControls.FinishedState:
                ClearFinished();
                break;
            case HideableFilterControls.Rating:
                ClearRating();
                break;
        }
    }

    private void ClearTitle() => Title = "";

    private void ClearAuthor() => Author = "";

    private void ClearGames() => Games = Game.Null;

    private void ClearTags() => Tags.Clear();

    private void ClearRating()
    {
        _ratingFrom = -1;
        _ratingTo = 10;
    }

    private void ClearReleaseDate()
    {
        ReleaseDateFrom = null;
        ReleaseDateTo = null;
    }

    private void ClearLastPlayed()
    {
        LastPlayedFrom = null;
        LastPlayedTo = null;
    }

    private void ClearFinished() => Finished = FinishedState.Null;

    internal string Title = "";
    internal string Author = "";
    internal Game Games = Game.Null;
    internal readonly TagsFilter Tags = new();

    #region Rating

    internal void SetRatingFromAndTo(int from, int to)
    {
        RatingFrom = Math.Min(from, to);
        RatingTo = Math.Max(from, to);
    }

    private int _ratingFrom = -1;
    internal int RatingFrom { get => _ratingFrom; set => _ratingFrom = value.SetRatingClamped(); }

    private int _ratingTo = 10;
    internal int RatingTo { get => _ratingTo; set => _ratingTo = value.SetRatingClamped(); }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal bool RatingIsSet() => this is not { _ratingFrom: -1, _ratingTo: 10 };

    #endregion

    internal void SetDateFromAndTo(bool lastPlayed, DateTime? from, DateTime? to)
    {
        if (from != null && to != null && from.Value.CompareTo((DateTime)to) > 0)
        {
            if (lastPlayed)
            {
                LastPlayedFrom = to;
                LastPlayedTo = from;
            }
            else
            {
                ReleaseDateFrom = to;
                ReleaseDateTo = from;
            }
        }
        else
        {
            if (lastPlayed)
            {
                LastPlayedFrom = from;
                LastPlayedTo = to;
            }
            else
            {
                ReleaseDateFrom = from;
                ReleaseDateTo = to;
            }
        }
    }

    #region Release date

    internal DateTime? ReleaseDateFrom;
    internal DateTime? ReleaseDateTo;

    #endregion

    #region Last played

    internal DateTime? LastPlayedFrom;
    internal DateTime? LastPlayedTo;

    #endregion

    internal FinishedState Finished = FinishedState.Null;

    internal void DeepCopyTo(Filter dest)
    {
        dest.ClearAll();
        dest.Title = Title;
        dest.Author = Author;
        dest.SetRatingFromAndTo(RatingFrom, RatingTo);

        dest.SetDateFromAndTo(lastPlayed: false, ReleaseDateFrom, ReleaseDateTo);
        dest.SetDateFromAndTo(lastPlayed: true, LastPlayedFrom, LastPlayedTo);

        dest.Finished = Finished;
        dest.Games = Games;
        Tags.DeepCopyTo(dest.Tags);
    }
}

internal sealed class TagsFilter
{
    internal readonly FMCategoriesCollection AndTags = new();
    internal readonly FMCategoriesCollection OrTags = new();
    internal readonly FMCategoriesCollection NotTags = new();

    internal void Clear()
    {
        AndTags.Clear();
        OrTags.Clear();
        NotTags.Clear();
    }

    internal bool IsEmpty() => AndTags.Count == 0 &&
                               OrTags.Count == 0 &&
                               NotTags.Count == 0;

    internal void DeepCopyTo(TagsFilter dest)
    {
        AndTags.DeepCopyTo(dest.AndTags);
        OrTags.DeepCopyTo(dest.OrTags);
        NotTags.DeepCopyTo(dest.NotTags);
    }
}

#endregion

[FenGenEnumCount]
[FenGenEnumumeratedArray]
internal enum SettingsTab
{
    Paths,
    Appearance,
    AudioFiles,
    ThiefBuddy,
    Update,
    IOThreading,
    // Ideally Other will always be at the bottom
    Other,
}

/*
TODO: This name is confusing, it sounds like it refers to an entire FanMission object or something
Naming this is brutally difficult. If we call it SelectedFM, it sounds like it's encapsulating an entire
FM object, and var names ("selectedFM" / "selFM") sound like they're of type FanMission. FMSelectionData
or FMSelectionInfo is likely to be shortened to fmSelData/fmSelInfo, and then it sounds like we're talking
about FMSel the application. Calling it FMInstNameAndScrollIndex is clear and descriptive but annoyingly
long and shortening it is impossible (fmINASI?!). Also, we have multiple of them (one per game tab and then
one global), so that would now be FMInstNameAndScrollIndexes which is an awkward half-plural.
SelectionMetadata? SelectedFMTag/Handle? Maybe we put an underscore like fm_SelData?
Maybe FMInstNameAndScrollIndex really is the least worst name here.
*/
public sealed class SelectedFM
{
    internal void DeepCopyTo(SelectedFM dest)
    {
        dest.IndexFromTop = IndexFromTop;
        dest.InstalledName = InstalledName;
    }

    internal void Clear()
    {
        IndexFromTop = 0;
        InstalledName = "";
    }

    internal string InstalledName = "";

    private int _indexFromTop;
    /// <summary>
    /// The index relative to the first displayed item (not the first item period) in the list.
    /// </summary>
    internal int IndexFromTop { get => _indexFromTop; set => _indexFromTop = value.ClampToZero(); }
}

internal sealed class GameTabsState
{
    internal GameTabsState() => InitializeArrays(SupportedGameCount, out _selectedFMs, out _filters);

    #region Selected FMs

    private readonly SelectedFM[] _selectedFMs;

    internal SelectedFM GetSelectedFM(GameIndex index) => _selectedFMs[(uint)index];

    #endregion

    #region Filters

    private readonly Filter[] _filters;

    internal Filter GetFilter(GameIndex index) => _filters[(uint)index];

    #endregion

    // TODO: Add sorted column / sort order as a per-tab thing

    internal void DeepCopyTo(GameTabsState dest)
    {
        for (int i = 0; i < SupportedGameCount; i++)
        {
            _selectedFMs[i].DeepCopyTo(dest._selectedFMs[i]);
            _filters[i].DeepCopyTo(dest._filters[i]);
        }
    }

    internal void ClearAllSelectedFMs()
    {
        foreach (SelectedFM selectedFM in _selectedFMs)
        {
            selectedFM.Clear();
        }
    }

    internal void ClearAllFilters()
    {
        foreach (Filter filter in _filters)
        {
            filter.ClearAll();
        }
    }
}

internal enum ModType
{
    ModPath,
    UberModPath,
    MPModPath,
    MPUberModPath,
}

[StructLayout(LayoutKind.Auto)]
internal readonly struct Mod
{
    internal readonly string InternalName;
    internal readonly bool IsUber;

    internal Mod(string internalName, ModType type)
    {
        InternalName = internalName;
        IsUber = type is ModType.UberModPath or ModType.MPUberModPath;
    }
}

[FenGenEnumCount]
[FenGenEnumumeratedArray]
internal enum NewDarkArgument
{
    force_windowed,
    new_mantle,
    legacy_32bit_txtpal,
    postprocess,
    enable_subtitles,
}
