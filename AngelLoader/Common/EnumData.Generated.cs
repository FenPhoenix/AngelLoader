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

    // We want to be able to assign items to an enum-specified index in an array, while also still receiving a
    // compile-time error if the item count is not exactly as specified. This is the closest we can get short of
    // writing a custom analyzer. It incurs two array allocations instead of one (the one you pass in and the one
    // you get back), but the time cost is minimal (300µs first time, 0-to-a-rounding-error thereafter).

    // All enums are cast to int because that's the largest type that can be an array index, so no need to go
    // larger.

    internal static TValue[] GetEnumeratedArray<TValue>((GameIndex, TValue)[] inArray)
    {
        TValue[] retArray = new TValue[inArray.Length];
        for (int i = 0; i < inArray.Length; i++)
        {
            (GameIndex key, TValue value) = inArray[i];
            retArray[(int)key] = value;
        }
        return retArray;
    }

    internal static TValue[] GetEnumeratedArray<TValue>((Column, TValue)[] inArray)
    {
        TValue[] retArray = new TValue[inArray.Length];
        for (int i = 0; i < inArray.Length; i++)
        {
            (Column key, TValue value) = inArray[i];
            retArray[(int)key] = value;
        }
        return retArray;
    }

    internal static TValue[] GetEnumeratedArray<TValue>((FMTab, TValue)[] inArray)
    {
        TValue[] retArray = new TValue[inArray.Length];
        for (int i = 0; i < inArray.Length; i++)
        {
            (FMTab key, TValue value) = inArray[i];
            retArray[(int)key] = value;
        }
        return retArray;
    }

    internal static TValue[] GetEnumeratedArray<TValue>((NewDarkArgument, TValue)[] inArray)
    {
        TValue[] retArray = new TValue[inArray.Length];
        for (int i = 0; i < inArray.Length; i++)
        {
            (NewDarkArgument key, TValue value) = inArray[i];
            retArray[(int)key] = value;
        }
        return retArray;
    }

    internal static TValue[] GetEnumeratedArray<TValue>((SettingsTab, TValue)[] inArray)
    {
        TValue[] retArray = new TValue[inArray.Length];
        for (int i = 0; i < inArray.Length; i++)
        {
            (SettingsTab key, TValue value) = inArray[i];
            retArray[(int)key] = value;
        }
        return retArray;
    }
}
