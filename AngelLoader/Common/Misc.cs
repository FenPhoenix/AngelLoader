using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using AngelLoader.DataClasses;
using JetBrains.Annotations;
using static AngelLoader.GameSupport;
using static AngelLoader.Global;

namespace AngelLoader;

public static partial class Misc
{
    //internal const int AppConfigVersion = 1;
    // Commented so that old versions of AngelLoader will ignore it
    //internal const string ConfigVersionHeader = ";@Version:";

    #region Enums and enum-like

    public enum TDM_FileChanged
    {
        MissionInfo,
        CurrentFM,
    }

    public enum SortDirection : byte
    {
        Ascending,
        Descending,
    }

    public enum WindowState
    {
        Normal,
        Minimized,
        Maximized,
    }

    public enum MBoxIcon
    {
        None,
        Error,
        Warning,
        Information,
    }

    public enum MBoxButtons
    {
        OK,
        OKCancel,
        YesNoCancel,
        YesNo,
    }

    public enum MBoxButton
    {
        Yes,
        No,
        Cancel,
    }

    public enum ProgressSizeMode
    {
        Single,
        Double,
    }

    public enum ProgressType
    {
        Determinate,
        Indeterminate,
    }

    public enum ImportType
    {
        DarkLoader,
        FMSel,
        NewDarkLoader,
    }

    /*
    Wri is a "secret" format - it's a first-class type internally, but we don't document our support for
    it because it's really just a hack for Lucrative Opportunity and the format is not supported in full.
    Any other .wri files besides the one from Lucrative Opportunity are likely to be displayed incorrectly.
    And we don't want to give anyone any ideas to use this format (not like any modern program I know of
    can even write the .wri format, but still).
    */
    public enum ReadmeType
    {
        PlainText,
        RichText,
        HTML,
        GLML,
        Wri,
    }

    public static bool ReadmeTypeSupportsEncodingChange(ReadmeType readmeType) => readmeType is ReadmeType.PlainText or ReadmeType.GLML;

    public enum ReadmeLocalizableMessage
    {
        None,
        NoReadmeFound,
        UnableToLoadReadme,
    }

    internal enum AudioConvert
    {
        MP3ToWAV,
        OGGToWAV,
        WAVToWAV16,
    }

    // Non-consts for file size; these aren't perf-critical at all
    [SuppressMessage("ReSharper", "ConvertToConstant.Global")]
    internal static class HelpSections
    {
        internal static readonly string InitialSettings = "#initial_setup";

        internal static readonly string[] SettingsPages = GetEnumeratedArray(new (int, string)[SettingsTabCount]
        {
            ((int)SettingsTab.Paths, "#settings_paths_section"),
            ((int)SettingsTab.Appearance, "#settings_appearance_section"),
            ((int)SettingsTab.AudioFiles, "#settings_audio_files_section"),
            ((int)SettingsTab.Other, "#settings_other_section"),
            ((int)SettingsTab.ThiefBuddy, "#settings_thief_buddy_section"),
            ((int)SettingsTab.Update, "#settings_update_section"),
            ((int)SettingsTab.IOThreading, "#settings_io_threading_section"),
        });

        internal static readonly string MainWindow = "#main_window";
        internal static readonly string MissionList = "#mission_list";
        internal static readonly string ColumnHeaderContextMenu = "#column_header_context_menu";
        internal static readonly string FMContextMenu = "#fm_context_menu";

        private static readonly string[] FMTabs = GetEnumeratedArray(new (int, string)[FMTabCount]
        {
            ((int)FMTab.Statistics, "#stats_tab"),
            ((int)FMTab.EditFM, "#edit_fm_tab"),
            ((int)FMTab.Comment, "#comment_tab"),
            ((int)FMTab.Tags, "#tags_tab"),
            ((int)FMTab.Patch, "#patch_tab"),
            ((int)FMTab.Mods, "#mods_tab"),
            ((int)FMTab.Screenshots, "#screenshots_tab"),
        });

        internal static string GetFMTab(FMTab fmTab) => FMTabs[(int)fmTab];

        internal static readonly string ReadmeArea = "#readme_area";

        internal static readonly string ScanAllFMs = "#scan_all_fms";

        internal static readonly string MainMenu = "#main_menu";

        internal static readonly string GameVersions = "#game_versions";
    }

    #endregion

    internal static readonly SortDirection[] ColumnDefaultSortDirections = new SortDirection[ColumnCount];

    internal static readonly int CoreCount = Environment.ProcessorCount.ClampToMin(1);

    static Misc()
    {
        ColumnDefaultSortDirections[(int)Column.ReleaseDate] = SortDirection.Descending;
        ColumnDefaultSortDirections[(int)Column.LastPlayed] = SortDirection.Descending;
        ColumnDefaultSortDirections[(int)Column.DateAdded] = SortDirection.Descending;
        ColumnDefaultSortDirections[(int)Column.PlayTime] = SortDirection.Descending;
    }

    internal static readonly string[] ValidDateFormats = new[]
    {
        "",
        "d",
        "dd",
        "ddd",
        "dddd",
        "M",
        "MM",
        "MMM",
        "MMMM",
        "yy",
        "yyyy"
    };

    internal static readonly Action NullAction = static () => { };

    internal static readonly Task VoidTask = Task.CompletedTask;

    internal static class Defaults
    {
        #region Main window

        internal static readonly Size MainWindowSize = new Size(1280, 720);

        internal static readonly Point MainWindowLocation = new Point(50, 50);

        internal const int ColumnWidth = 100;
        internal const int MinColumnWidth = 25;

        internal const float TopSplitterPercent = 0.741f;
        internal const float MainSplitterPercent = 0.4425f;
        internal const float BottomSplitterPercent = 0.741f;

        internal const float FMsListFontSizeInPoints = 8.25f;

        #endregion

        #region Settings window

        // Used only as a last-resort fallback - it fits on a 720p screen, but is a really bad size for anything
        // larger. The Settings window tries to size itself to fit the Initial Settings contents on first startup.
        internal static readonly Size SettingsWindowSize = new Size(710, 708);
        internal const int SettingsWindowSplitterDistance = 155;

        #endregion

        internal const string DateCustomFormat1 = "dd";
        internal const string DateCustomSeparator1 = "/";
        internal const string DateCustomFormat2 = "MM";
        internal const string DateCustomSeparator2 = "/";
        internal const string DateCustomFormat3 = "yyyy";
        internal const string DateCustomSeparator3 = "";
        internal const string DateCustomFormat4 = "";

        public static readonly string[] WebSearchUrls = GetEnumeratedArray(new (int, string)[SupportedGameCount]
        {
            ((int)GameIndex.Thief1, "https://www.google.com/search?q=\"$TITLE$\" site:ttlg.com"),
            ((int)GameIndex.Thief2, "https://www.google.com/search?q=\"$TITLE$\" site:ttlg.com"),
            ((int)GameIndex.Thief3, "https://www.google.com/search?q=\"$TITLE$\" site:ttlg.com"),
            ((int)GameIndex.SS2,    "https://www.google.com/search?q=\"$TITLE$\" site:systemshock.org"),
            ((int)GameIndex.TDM,    "https://www.google.com/search?q=\"$TITLE$\" site:thedarkmod.com"),
        });

        internal const uint DaysRecent = 15;
        internal const uint MaxDaysRecent = 99999;
    }

    public static readonly string[] SupportedScreenshotExtensions =
    {
        // Common/likely ones first
        ".png",
        ".bmp",
        ".jpg",
        ".jpeg",
        ".gif",
        ".tif",
        ".tiff",
        ".tga",
        ".pcx",
    };

    // ReSharper disable once RedundantExplicitArraySize
    public static readonly Func<string>[] FMTabTextLocalizedStrings = GetEnumeratedArray(new (int, Func<string>)[FMTabCount]
    {
        ((int)FMTab.Statistics,  static () => LText.StatisticsTab.TabText),
        ((int)FMTab.EditFM,      static () => LText.EditFMTab.TabText),
        ((int)FMTab.Comment,     static () => LText.CommentTab.TabText),
        ((int)FMTab.Tags,        static () => LText.TagsTab.TabText),
        ((int)FMTab.Patch,       static () => LText.PatchTab.TabText),
        ((int)FMTab.Mods,        static () => LText.ModsTab.TabText),
        ((int)FMTab.Screenshots, static () => LText.ScreenshotsTab.TabText),
    });

    // ReSharper disable once RedundantExplicitArraySize
    public static readonly Func<string>[] ColumnLocalizedStrings = GetEnumeratedArray(new (int, Func<string>)[ColumnCount]
    {
#if DateAccTest
        ((int)Column.DateAccuracy, static () => "Date accuracy"),
#endif
        ((int)Column.Game,         static () => LText.FMsList.GameColumn),
        ((int)Column.Installed,    static () => LText.FMsList.InstalledColumn),
        ((int)Column.MissionCount, static () => LText.FMsList.MissionCountColumn),
        ((int)Column.Title,        static () => LText.FMsList.TitleColumn),
        ((int)Column.Archive,      static () => LText.FMsList.ArchiveColumn),
        ((int)Column.Author,       static () => LText.FMsList.AuthorColumn),
        ((int)Column.Size,         static () => LText.FMsList.SizeColumn),
        ((int)Column.Rating,       static () => LText.FMsList.RatingColumn),
        ((int)Column.Finished,     static () => LText.FMsList.FinishedColumn),
        ((int)Column.ReleaseDate,  static () => LText.FMsList.ReleaseDateColumn),
        ((int)Column.LastPlayed,   static () => LText.FMsList.LastPlayedColumn),
        ((int)Column.DateAdded,    static () => LText.FMsList.DateAddedColumn),
        ((int)Column.PlayTime,     static () => LText.FMsList.PlayTimeColumn),
        ((int)Column.DisabledMods, static () => LText.FMsList.DisabledModsColumn),
        ((int)Column.Comment,      static () => LText.FMsList.CommentColumn),
    });

    // CustomResources is flags, so we can't do an enumerated array here. But we don't really need to, as these
    // should never change order for reasons anyway, so meh.
    // ReSharper disable once RedundantExplicitArraySize
    public static readonly Func<string>[] CustomResourceLocalizedStrings = new Func<string>[CustomResourcesCount - 1]
    {
        static () => LText.StatisticsTab.Map,
        static () => LText.StatisticsTab.Automap,
        static () => LText.StatisticsTab.Scripts,
        static () => LText.StatisticsTab.Textures,
        static () => LText.StatisticsTab.Sounds,
        static () => LText.StatisticsTab.Objects,
        static () => LText.StatisticsTab.Creatures,
        static () => LText.StatisticsTab.Motions,
        static () => LText.StatisticsTab.Movies,
        static () => LText.StatisticsTab.Subtitles,
    };

    [StructLayout(LayoutKind.Auto)]
    public readonly struct PerGameGoFlags
    {
        private readonly bool[] _array;

        /// <summary>
        /// The internal array starts out all <see langword="false"/>.
        /// </summary>
        public PerGameGoFlags() => _array = new bool[SupportedGameCount];

        public bool this[int index]
        {
            get => _array[index];
            set => _array[index] = value;
        }

        public static PerGameGoFlags AllTrue()
        {
            PerGameGoFlags ret = new();
            for (int i = 0; i < SupportedGameCount; i++)
            {
                ret[i] = true;
            }
            return ret;
        }

        public static PerGameGoFlags SingleGame(GameIndex gameIndex)
        {
            PerGameGoFlags goFlags = new();
            goFlags[(int)gameIndex] = true;
            return goFlags;
        }
    }

    [StructLayout(LayoutKind.Auto)]
    public readonly struct NonEmptyList<T> : IEnumerable<T>
    {
        private readonly List<T> _list;

        private NonEmptyList(List<T> list)
        {
            _list = list;
            Count = _list.Count;
            Single = Count == 1;
        }

        public readonly int Count;

        public readonly bool Single;

        /// <summary>
        /// The internal list will be a reference copy of what you pass in. Use this method if you know the source
        /// list won't change, and you want to avoid the extra allocation.
        /// </summary>
        /// <param name="list"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        [MustUseReturnValue]
        public static bool TryCreateFrom_Ref(List<T>? list, out NonEmptyList<T> result)
        {
            if (list?.Count > 0)
            {
                result = new NonEmptyList<T>(list);
                return true;
            }
            else
            {
                result = default;
                return false;
            }
        }

#if false
        /// <summary>
        /// The internal list will be an element-wise copy of what you pass in. Use this method if the source
        /// might change and you want to guarantee the internal list won't, at the expense of the extra allocation.
        /// </summary>
        /// <param name="list"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        [MustUseReturnValue]
        public static bool TryCreateFrom_Copy(List<T>? list, out NonEmptyList<T> result)
        {
            if (list?.Count > 0)
            {
                List<T> copy = new(list.Count);
                copy.AddRange(list);
                result = new NonEmptyList<T>(copy);
                return true;
            }
            else
            {
                result = default;
                return false;
            }
        }

        /// <summary>
        /// The internal list will be an element-wise copy of what you pass in. Use this method if the source
        /// might change and you want to guarantee the internal list won't, at the expense of the extra allocation.
        /// </summary>
        /// <param name="array"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        [MustUseReturnValue]
        public static bool TryCreateFrom_Copy(T[]? array, out NonEmptyList<T> result)
        {
            if (array?.Length > 0)
            {
                result = new NonEmptyList<T>(array.ToList());
                return true;
            }
            else
            {
                result = default;
                return false;
            }
        }
#endif

        [MustUseReturnValue]
        public static NonEmptyList<T> CreateFrom(T item) => new(new List<T>(1) { item });

        public T this[int index]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => _list[index];
        }

        public IEnumerator<T> GetEnumerator() => _list.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    [StructLayout(LayoutKind.Auto)]
    public readonly struct NonEmptyListFast<T> : IEnumerable<T>
    {
        private readonly ListFast<T> _list;

        private NonEmptyListFast(ListFast<T> list)
        {
            _list = list;
            Count = _list.Count;
            Single = Count == 1;
        }

        public readonly int Count;

        public readonly bool Single;

        /// <summary>
        /// The internal list will be a reference copy of what you pass in. Use this method if you know the source
        /// list won't change, and you want to avoid the extra allocation.
        /// </summary>
        /// <param name="list"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        [MustUseReturnValue]
        public static bool TryCreateFrom_Ref(ListFast<T>? list, out NonEmptyListFast<T> result)
        {
            if (list?.Count > 0)
            {
                result = new NonEmptyListFast<T>(list);
                return true;
            }
            else
            {
                result = default;
                return false;
            }
        }

        [MustUseReturnValue]
        public static NonEmptyListFast<T> CreateFrom(T item) => new(new ListFast<T>(1) { item });

        public T this[int index]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => _list[index];
        }

        public IEnumerator<T> GetEnumerator() => _list.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    internal sealed class ThreadingData
    {
        internal readonly int Threads;
        internal readonly IOThreadingLevel Level;

        public ThreadingData(int threads, IOThreadingLevel level)
        {
            Threads = threads.ClampToMin(1);
            Level = level;
        }

        public override string ToString() =>
            "{ " + nameof(Threads) + ": " + Threads.ToStrInv() + ", " + nameof(Level) + ": " + Level + " }";
    }

    public enum IOPathType
    {
        File,
        Directory,
    }

    public sealed class SettingsDriveData
    {
        public readonly string OriginalPath;
        public string Root = "";
        public DriveMultithreadingLevel MultithreadingLevel = DriveMultithreadingLevel.Single;
        public string ModelName = "";

        public SettingsDriveData(string originalPath)
        {
            OriginalPath = originalPath;
        }

        public override string ToString()
        {
            return "----" + $"{NL}" +
                   nameof(OriginalPath) + ": " + OriginalPath + $"{NL}" +
                   nameof(Root) + ": " + Root + $"{NL}" +
                   nameof(MultithreadingLevel) + ": " + MultithreadingLevel + $"{NL}";
        }
    }

    public sealed class ThreadablePath
    {
        public readonly string OriginalPath;
        public string Root = "";
        public readonly IOPathType IOPathType;
        public DriveMultithreadingLevel DriveMultithreadingLevel = DriveMultithreadingLevel.Single;
        public readonly ThreadablePathType ThreadablePathType;
        /// <summary>
        /// Only used if <see cref="T:ThreadablePathType"/> is <see cref="ThreadablePathType.FMInstallPath"/>.
        /// Otherwise its value should be ignored.
        /// </summary>
        public readonly GameIndex GameIndex;

        public ThreadablePath(string originalPath, IOPathType ioPathType, ThreadablePathType threadablePathType)
        {
            OriginalPath = originalPath;
            IOPathType = ioPathType;
            ThreadablePathType = threadablePathType;
            GameIndex = default;
        }

        public ThreadablePath(string originalPath, IOPathType ioPathType, ThreadablePathType threadablePathType, GameIndex gameIndex)
        {
            OriginalPath = originalPath;
            IOPathType = ioPathType;
            ThreadablePathType = threadablePathType;
            GameIndex = gameIndex;
        }

        public override string ToString()
        {
            return "----" + $"{NL}" +
                   nameof(OriginalPath) + ": " + OriginalPath + $"{NL}" +
                   nameof(Root) + ": " + Root + $"{NL}" +
                   nameof(IOPathType) + ": " + IOPathType + $"{NL}" +
                   nameof(DriveMultithreadingLevel) + ": " + DriveMultithreadingLevel + $"{NL}" +
                   nameof(ThreadablePathType) + ": " + ThreadablePathType + $"{NL}" +
                   nameof(GameIndex) + ": " + GameIndex + $"{NL}";
        }
    }

    [PublicAPI]
    public sealed class DriveLetterDictionary
    {
        private readonly Dictionary<char, DriveMultithreadingLevel> _dict;

        public DriveLetterDictionary() => _dict = new Dictionary<char, DriveMultithreadingLevel>();

        public DriveLetterDictionary(int capacity) => _dict = new Dictionary<char, DriveMultithreadingLevel>(capacity);

        public int Count => _dict.Count;

        public DriveMultithreadingLevel this[char key]
        {
            get => _dict[key.ToAsciiUpper()];
            set
            {
                if (char.IsAsciiLetter(key))
                {
                    _dict[key.ToAsciiUpper()] = value;
                }
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public DriveMultithreadingLevel AddAndReturn(char key, DriveMultithreadingLevel value)
        {
            return _dict.AddAndReturn(key.ToAsciiUpper(), value);
        }

        public void Add(char key, DriveMultithreadingLevel value)
        {
            if (char.IsAsciiLetter(key))
            {
                _dict.Add(key.ToAsciiUpper(), value);
            }
        }

        public bool ContainsKey(char key) => _dict.ContainsKey(key.ToAsciiUpper());

        public bool Remove(char key) => _dict.Remove(key.ToAsciiUpper());

        public bool TryGetValue(char key, out DriveMultithreadingLevel value) => _dict.TryGetValue(key.ToAsciiUpper(), out value);

        public void CopyTo_NoClearDest(DriveLetterDictionary dest)
        {
            foreach (var item in _dict)
            {
                dest[item.Key.ToAsciiUpper()] = item.Value;
            }
        }

        public KeyValuePair<char, DriveMultithreadingLevel>[] ToArray_SortedByKey()
        {
            return _dict.OrderBy(static x => x.Key).ToArray();
        }
    }
}
