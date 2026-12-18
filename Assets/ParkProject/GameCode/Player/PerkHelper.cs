// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/PerkHelper.txt. Method names contain the Cyrillic letter U+0421 ("С") as in
// the metadata. Float tables read from .rodata: 0x62DCF4 {1.15, 1.25, 1.5}, 0x62DD00 {0.8, 0.5, 0.2},
// 0x62DD0C {0.8, 0.5, 0.1}; GetMagnetRadius is compiled as (level - 1) * 2 + 3 for levels 1..3.
public static class PerkHelper
{
    // VA 0xE484EC
    public static float GetSpeedСoeff()
    {
        if (ProgressManager.Instance.PlayerInfo.CurrentPerks != null && ProgressManager.Instance.PlayerInfo.CurrentPerks.ContainsKey(PerkType.Speed))
        {
            switch (ProgressManager.Instance.PlayerInfo.CurrentPerks[PerkType.Speed])
            {
                case 1: return 1.15f;
                case 2: return 1.25f;
                case 3: return 1.5f;
            }
        }
        return 1f;
    }

    // VA 0xE486CC
    public static int GetMagnetRadius()
    {
        if (ProgressManager.Instance.PlayerInfo.CurrentPerks != null && ProgressManager.Instance.PlayerInfo.CurrentPerks.ContainsKey(PerkType.Magnet))
        {
            switch (ProgressManager.Instance.PlayerInfo.CurrentPerks[PerkType.Magnet])
            {
                case 1: return 3;
                case 2: return 5;
                case 3: return 7;
            }
        }
        return 0;
    }

    // VA 0xE488A0
    public static float GetGlassesСoeff()
    {
        if (ProgressManager.Instance.PlayerInfo.CurrentPerks != null && ProgressManager.Instance.PlayerInfo.CurrentPerks.ContainsKey(PerkType.Glasses))
        {
            switch (ProgressManager.Instance.PlayerInfo.CurrentPerks[PerkType.Glasses])
            {
                case 1: return 0.8f;
                case 2: return 0.5f;
                case 3: return 0.2f;
            }
        }
        return 1f;
    }

    // VA 0xE48A80
    public static float GetHeadphonesСoeff()
    {
        if (ProgressManager.Instance.PlayerInfo.CurrentPerks != null && ProgressManager.Instance.PlayerInfo.CurrentPerks.ContainsKey(PerkType.Headphones))
        {
            switch (ProgressManager.Instance.PlayerInfo.CurrentPerks[PerkType.Headphones])
            {
                case 1: return 0.8f;
                case 2: return 0.5f;
                case 3: return 0.1f;
            }
        }
        return 1f;
    }
}
