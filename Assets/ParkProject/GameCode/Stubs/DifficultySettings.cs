// STUB (partially recovered; DifficultySettings is not assigned). Exact metadata declaration. Translated from
// il2cpp_dump/readable/DifficultySettings.txt: GetPlayerLives, GetPlayerSaves, UseHints, GetCoinsCoeff.
// NOT recovered: the two GetSettings overloads (they wrap the settings in Easy/Normal/Hard/Extreme*Settings,
// classes that are not recovered yet); the stub returns the argument unchanged.
public static class DifficultySettings
{
    // VA 0xE87A68
    public static EnemySettings GetSettings(EnemySettings settings)
    {
        // STUB (not recovered yet)
        return settings;
    }

    // VA 0xE87CB8
    public static PlayerSettings GetSettings(PlayerSettings settings)
    {
        // STUB (not recovered yet)
        return settings;
    }

    // VA 0xE87F08: switch table at 0x6630F8 = {1, 6, 5, 4, 3}, default 5
    public static int GetPlayerLives()
    {
        switch (SettingsManager.Instance.Difficulty)
        {
            case DifficultyType.Ghost: return 1;
            case DifficultyType.Easy: return 6;
            case DifficultyType.Normal: return 5;
            case DifficultyType.Hard: return 4;
            case DifficultyType.Extreme: return 3;
            default: return 5;
        }
    }

    // VA 0xE87FB8: switch table at 0x66310C = {1, 3, 2, 1, 1}, default 2
    public static int GetPlayerSaves()
    {
        switch (SettingsManager.Instance.Difficulty)
        {
            case DifficultyType.Ghost: return 1;
            case DifficultyType.Easy: return 3;
            case DifficultyType.Normal: return 2;
            case DifficultyType.Hard: return 1;
            case DifficultyType.Extreme: return 1;
            default: return 2;
        }
    }

    // VA 0xE88068: (uint)(difficulty - 5) < 0xFFFFFFFE, i.e. not Hard and not Extreme
    public static bool UseHints()
    {
        // UNCERTAIN: compiled as a range check; written as the equivalent comparison.
        DifficultyType difficulty = SettingsManager.Instance.Difficulty;
        return difficulty != DifficultyType.Hard && difficulty != DifficultyType.Extreme;
    }

    // VA 0xE88108: table at 0x62C5E0 = {1.5, 1.75, 2.0, 2.5} for Easy..Extreme, default 1.0
    public static float GetCoinsCoeff()
    {
        switch (SettingsManager.Instance.Difficulty)
        {
            case DifficultyType.Easy: return 1.5f;
            case DifficultyType.Normal: return 1.75f;
            case DifficultyType.Hard: return 2f;
            case DifficultyType.Extreme: return 2.5f;
            default: return 1f;
        }
    }
}
