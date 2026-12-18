// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/GoldInfo.txt.
using System.Collections.Generic;
using System.Linq;

public class GoldInfo
{
    private int _balance;

    public LevelInfo Level
    {
        // VA 0xE47D58
        get;
        // VA 0xE47D60
        private set;
    }

    public Dictionary<int, int> BalanceSpreading
    {
        // VA 0xE47DA8
        get;
        // VA 0xE47DB0
        private set;
    }

    public int Balance
    {
        // VA 0xE47D68
        get { return (int)(_balance * DifficultySettings.GetCoinsCoeff()); }
    }

    public int GoldCount
    {
        // VA 0xE47DB8 (lambda <>c.<get_GoldCount>b__12_0 VA 0xE48230: x => x.Value)
        get { return BalanceSpreading.Sum(x => x.Value); }
    }

    // VA 0xE47EAC
    public GoldInfo(LevelInfo level, int balance, Dictionary<int, int> balanceSpreading)
    {
        _balance = balance;
        Level = level;
        BalanceSpreading = balanceSpreading;
    }

    // VA 0xE47EE8
    public int GetPercentSpreading(int goldIndex)
    {
        int count = 0;
        foreach (KeyValuePair<int, int> item in BalanceSpreading)
        {
            count += item.Value;
            if (count > goldIndex)
            {
                return item.Key;
            }
        }
        return 1;
    }
}
