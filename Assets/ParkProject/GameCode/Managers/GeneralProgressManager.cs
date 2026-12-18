// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/GeneralProgressManager.txt. "VA" = virtual address in libil2cpp.so.
using System;
using System.Collections.Generic;
using System.Linq;

[Serializable]
public class GeneralProgressManager
{
    public static GeneralProgressManager Instance
    {
        // VA 0xE6240C
        get;
        // VA 0xE62464
        private set;
    } = new GeneralProgressManager(); // .cctor VA 0xE630E4

    private int _coins;

    // .ctor VA 0xE62F50: field initialisers below
    private readonly List<string> _jacks = new List<string>();

    private readonly Dictionary<DifficultyType, bool> _completedGames = new Dictionary<DifficultyType, bool>();

    private readonly Dictionary<LevelInfo, bool> _openedEndings = new Dictionary<LevelInfo, bool>();

    private readonly Dictionary<PerkType, int> _perks = new Dictionary<PerkType, int>();

    private readonly List<WeaponInfo> _weapons = new List<WeaponInfo>();

    private int _stunClownCount;

    public bool AllJacks
    {
        // VA 0xE53450
        get { return _jacks.Count == 13; }
    }

    // VA 0xE624C0
    public static void LoadProgress(GeneralProgressManager progress)
    {
        Instance = progress;
        EventManager.Instance.SendEvent(EventsNames.Game.UPDATE_COINS);
    }

    // VA 0xE625F4
    public void AddCoins(int count)
    {
        if (count > 0)
        {
            _coins += count;
            SaveChanges();
        }
    }

    // VA 0xE62610
    private void SaveChanges()
    {
        SaveLoadManager.Instance.SaveGeneral();
    }

    // VA 0xE626A4
    public void RemoveCoins(int count)
    {
        if (count > 0)
        {
            _coins -= count;
            SaveChanges();
        }
    }

    // VA 0xE626C0
    public int GetCoins()
    {
        return _coins;
    }

    // VA 0xE626C8 (closure <>c__DisplayClass17_0, lambda b__0 VA 0xE631B4: x => x == name)
    public bool HasJack(string name)
    {
        return _jacks.Any(x => x == name);
    }

    // VA 0xE627A4
    public void AddJack(string name)
    {
        _jacks.Add(name);
        SaveChanges();
    }

    // VA 0xE62800
    public int CountJacks()
    {
        return _jacks.Count;
    }

    // VA 0xE62848
    public void AddCompletedGame(DifficultyType type)
    {
        if (_completedGames.ContainsKey(type))
        {
            _completedGames[type] = true;
        }
        else
        {
            _completedGames.Add(type, true);
        }
        SaveChanges();
    }

    // VA 0xE6292C
    public bool IsCompletedGame(DifficultyType type)
    {
        if (_completedGames.ContainsKey(type))
        {
            return _completedGames[type];
        }
        return false;
    }

    // VA 0xE629DC
    public void AddOpenedEnding(LevelInfo ending)
    {
        if (_openedEndings.ContainsKey(ending))
        {
            _openedEndings[ending] = true;
        }
        else
        {
            _openedEndings.Add(ending, true);
        }
        SaveChanges();
    }

    // VA 0xE62AC0
    public bool IsCompletedEnding(LevelInfo ending)
    {
        if (_openedEndings.ContainsKey(ending))
        {
            return _openedEndings[ending];
        }
        return false;
    }

    // VA 0xE62B70
    public void AddPerk(PerkType type, int level)
    {
        if (_perks.ContainsKey(type))
        {
            _perks[type] = level;
        }
        else
        {
            _perks.Add(type, level);
        }
    }

    // VA 0xE62C44
    public Dictionary<PerkType, int> GetPerks()
    {
        return _perks;
    }

    // VA 0xE62C4C (closure <>c__DisplayClass26_0, lambda b__0 VA 0xE631C8: x => x.WeaponType == weapon.WeaponType)
    public void AddWeapon(WeaponInfo weapon)
    {
        WeaponInfo existing = _weapons.FirstOrDefault(x => x.WeaponType == weapon.WeaponType);
        if (existing != null && existing.ParametersIsEqual(weapon.Parameters))
        {
            existing.ShellsCount += weapon.ShellsCount;
            return;
        }
        _weapons.Add(weapon);
    }

    // VA 0xE62DA0 (closure <>c__DisplayClass27_0, lambdas b__0 VA 0xE631F4, b__1 VA 0xE6323C)
    public void RemoveWeapon(WeaponInfo weapon)
    {
        WeaponInfo existing = _weapons.FirstOrDefault(x => x.WeaponType == weapon.WeaponType && x.ParametersIsEqual(weapon.Parameters));
        if (existing == null)
        {
            existing = _weapons.FirstOrDefault(x => x.WeaponType == weapon.WeaponType && !x.Parameters.Any());
            if (existing == null)
            {
                return;
            }
        }
        existing.ShellsCount -= weapon.ShellsCount;
        if (existing.ShellsCount == 0)
        {
            _weapons.Remove(existing);
        }
        SaveChanges();
    }

    // VA 0xE62F28
    public List<WeaponInfo> GetWeapons()
    {
        return _weapons;
    }

    // VA 0xE5C4F4 (closure <>c__DisplayClass29_0, lambda b__0 VA 0xE632BC; <>c.<GetShellsCount>b__29_1 VA 0xE631A0)
    public int GetShellsCount(WeaponType type)
    {
        return _weapons.Where(x => x.WeaponType == type).Sum(x => x.ShellsCount);
    }

    // VA 0xE62F38
    public void AddStunClown()
    {
        _stunClownCount++;
        SaveChanges();
    }

    // VA 0xE62F48
    public int GetStunClown()
    {
        return _stunClownCount;
    }
}
