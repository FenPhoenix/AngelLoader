#define FenGen_EnumDataDest

using AngelLoader.DataClasses;
using static AL_Common.FenGenAttributes;
using static AngelLoader.GameSupport;

namespace AngelLoader;

[FenGenEnumDataDestClass]
public static partial class Misc
{
    public const int ColumnCount = 15;
    public static readonly string[] CustomResourcesNames =
    {
        "None",
        "Map",
        "Automap",
        "Scripts",
        "Textures",
        "Sounds",
        "Objects",
        "Creatures",
        "Motions",
        "Movies",
        "Subtitles",
    };
    public const int CustomResourcesCount = 11;
    public const int DifficultyCount = 4;
    public const int FMTabCount = 7;
    public const int HideableFilterControlsCount = 10;
    public const int NewDarkArgumentCount = 5;
    public const int SettingsTabCount = 7;
}
