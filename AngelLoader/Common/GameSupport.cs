#define FenGen_GameSupportSource

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AngelLoader.DataClasses;
using static AL_Common.FenGenAttributes;
using static AngelLoader.Global;
using static AngelLoader.Utils;

namespace AngelLoader;

// @GENGAMES (GameSupport): Begin
public static partial class GameSupport
{
    // As much as possible, put all the game stuff in here, so when I add a new game I minimize the places in
    // the code that need updating.

    #region Game enums

    // This is flags so we can combine its values for filtering by multiple games.
    [Flags, FenGenGameEnum(gameIndexEnumName: "GameIndex")]
    public enum Game : byte
    {
        [FenGenIgnore]
        Null = 0,

        // Known/supported games
        // IMPORTANT: Prefixes are used in Config.ini, so they must remain the same for compatibility.
        // Don't change the existing values, only add new ones!
        // Obviously the Steam ids must remain the same as well.

        [FenGenGame(
            prefix: "T1",
            steamId: "211600",
            editorName: "DromEd",
            isDarkEngine: true,
            isDarkThief: true,
            supportsMods: true,
            supportsImport: true,
            supportsLanguages: true,
            supportsResourceDetection: true,
            requiresBackupPath: true,
            versionPrefix: "",
            requiresInstalledDir30CharTruncation: true,
            versionFileOverride: "")]
        Thief1 = 1 << 0,

        [FenGenGame(
            prefix: "T2",
            steamId: "211740",
            editorName: "DromEd",
            isDarkEngine: true,
            isDarkThief: true,
            supportsMods: true,
            supportsImport: true,
            supportsLanguages: true,
            supportsResourceDetection: true,
            requiresBackupPath: true,
            versionPrefix: "",
            requiresInstalledDir30CharTruncation: true,
            versionFileOverride: "")]
        Thief2 = 1 << 1,

        [FenGenGame(
            prefix: "T3",
            steamId: "6980",
            editorName: "",
            isDarkEngine: false,
            isDarkThief: false,
            supportsMods: false,
            supportsImport: true,
            supportsLanguages: false,
            supportsResourceDetection: false,
            requiresBackupPath: true,
            versionPrefix: "Sneaky Upgrade",
            requiresInstalledDir30CharTruncation: false,
            versionFileOverride: "Sneaky.dll")]
        Thief3 = 1 << 2,

        [FenGenGame(
            prefix: "SS2",
            steamId: "238210",
            editorName: "ShockEd",
            isDarkEngine: true,
            isDarkThief: false,
            supportsMods: true,
            supportsImport: true,
            supportsLanguages: true,
            supportsResourceDetection: true,
            requiresBackupPath: true,
            versionPrefix: "",
            requiresInstalledDir30CharTruncation: true,
            versionFileOverride: "")]
        SS2 = 1 << 3,

        [FenGenGame(
            prefix: "TDM",
            steamId: "",
            editorName: "",
            isDarkEngine: false,
            isDarkThief: false,
            supportsMods: false,
            supportsImport: false,
            supportsLanguages: false,
            supportsResourceDetection: false,
            requiresBackupPath: false,
            versionPrefix: "",
            requiresInstalledDir30CharTruncation: false,
            versionFileOverride: "")]
        TDM = 1 << 4,

#if ENABLE_T1R_GAME_SOURCE
        // @T1R: Change as needed before release.
        [FenGenGame(
            // @T1R: "R_T1" to avoid conflicting with "T1", like if we were to make it "T1R"
            prefix: "R_T1",
            steamId: "4200960",
            editorName: "",
            isDarkEngine: false,
            isDarkThief: false,
            supportsMods: false,
            supportsImport: false,
            supportsLanguages: false,
            supportsResourceDetection: false,
            requiresBackupPath: false,
            versionPrefix: "",
            requiresInstalledDir30CharTruncation: false,
            versionFileOverride: "")]
        T1R = 1 << 5,
#endif

        [FenGenIgnore]
        Unsupported = 1 << 6,
    }

    #endregion

    #region Conversion

    // Do a hard convert at the API boundary, even though these now match the ordering
    // NOTE: One is flags and the other isn't, so remember that if you ever want to array-ize this!
    internal static Game ScannerGameToGame(FMScanner.Game scannerGame) => scannerGame switch
    {
        FMScanner.Game.Unsupported => Game.Unsupported,
        FMScanner.Game.Thief1 => Game.Thief1,
        FMScanner.Game.Thief2 => Game.Thief2,
        FMScanner.Game.Thief3 => Game.Thief3,
        FMScanner.Game.SS2 => Game.SS2,
        FMScanner.Game.TDM => Game.TDM,
#if ENABLE_T1R
        FMScanner.Game.Thief1Remastered => Game.T1R,
#endif
        _ => Game.Null,
    };

    #endregion

    #region Get game-related localized strings

    internal static string GetLocalizedDifficultyName(Game game, Difficulty difficulty)
    {
        AssertR(difficulty != 0, nameof(difficulty) + " was out of range: " + difficulty);

        // More verbose but also more clear
        return game switch
        {
            Game.Thief3 => difficulty switch
            {
                Difficulty.Normal => LText.Difficulties.Easy,
                Difficulty.Hard => LText.Difficulties.Normal,
                Difficulty.Expert => LText.Difficulties.Hard,
                _ => LText.Difficulties.Expert,
            },
            Game.SS2 => difficulty switch
            {
                Difficulty.Normal => LText.Difficulties.Easy,
                Difficulty.Hard => LText.Difficulties.Normal,
                Difficulty.Expert => LText.Difficulties.Hard,
                _ => LText.Difficulties.Impossible,
            },
            _ => difficulty switch
            {
                Difficulty.Normal => LText.Difficulties.Normal,
                Difficulty.Hard => LText.Difficulties.Hard,
                Difficulty.Expert => LText.Difficulties.Expert,
                _ => LText.Difficulties.Extreme,
            },
            // @T1R: Difficulty names
        };
    }

    #endregion

    // Screenshots dir name is the same for all currently supported games. Make it per-game if we need to in the
    // future.
    internal const string ScreenshotsDirName = "screenshots";

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static List<FanMission> GetFMDataIniList(GameIndex gameIndex)
    {
        return gameIndex == GameIndex.TDM ? FMDataIniListTDM : FMDataIniList;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static List<FanMission> GetFMDataIniList(Game game)
    {
        return game == Game.TDM ? FMDataIniListTDM : FMDataIniList;
    }

    // @T1R: Does T1R need game dir write access?
    internal static bool GameDirNeedsWriteAccess(GameIndex gameIndex, bool? suIsPortable = null)
    {
        if (GameIsDark(gameIndex))
        {
            return true;
        }

        if (gameIndex == GameIndex.Thief3)
        {
            return suIsPortable ?? Paths.SneakyUpgradeIsPortable();
        }

        return false;
    }

    internal static string GetLocalizedOpenInEditorMessage(GameIndex gameIndex) => gameIndex switch
    {
        GameIndex.Thief1 => LText.FMsList.FMMenu_OpenInDromEd,
        GameIndex.Thief2 => LText.FMsList.FMMenu_OpenInDromEd,
        GameIndex.SS2 => LText.FMsList.FMMenu_OpenInShockEd,
        // @T1R: Handle the presumably existent editor here
        _ => "",
    };

    internal static string GetLocalized_FileThatContainsGameVersionNotFound(GameIndex gameIndex) => gameIndex switch
    {
        GameIndex.Thief3 => LText.GameVersionsWindow.Error_SneakyDllNotFound,
        _ => LText.GameVersionsWindow.Error_GameExeNotFound,
    };

    private static readonly Version _newDark128_Thief = new(1, 2, 8, 0);
    private static readonly Version _newDark128_SS2 = new(2, 4, 9, 0);

    /// <summary>
    /// Gets the version from the config object, not from disk. Use when you need to avoid a disk-hit delay.
    /// </summary>
    /// <param name="gameIndex"></param>
    /// <returns></returns>
    internal static bool ConfigStoredGameIsNewDark128OrAbove(GameIndex gameIndex)
    {
        switch (gameIndex)
        {
            case GameIndex.Thief1 or GameIndex.Thief2:
            {
                Version? version = Config.GetDarkGameVersion(gameIndex);
                return version != null && version >= _newDark128_Thief;
            }
            case GameIndex.SS2:
            {
                Version? version = Config.GetDarkGameVersion(gameIndex);
                return version != null && version >= _newDark128_SS2;
            }
            default:
                return false;
        }
    }
}
// @GENGAMES (GameSupport): End
