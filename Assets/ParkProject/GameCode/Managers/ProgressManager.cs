// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/ProgressManager.txt. "VA" = virtual address in libil2cpp.so.
using System;
using System.Collections.Generic;

[Serializable]
public class ProgressManager
{
    public static ProgressManager Instance
    {
        // VA 0xE70200
        get;
        // VA 0xE70258
        private set;
    } = new ProgressManager(); // .cctor VA 0xE70760: new ProgressManager() (its .ctor calls Init)

    private Dictionary<string, ProgressInfo> _inventoryObjects;

    private Dictionary<string, ProgressInfo> _interactableObjects;

    private Dictionary<string, ProgressInfo> _screamers;

    private Dictionary<string, ProgressInfo> _gold;

    public PlayerProgress PlayerInfo
    {
        // VA 0xE702B4
        get;
        // VA 0xE702BC
        private set;
    }

    public Dictionary<string, int> ActivatedGolds
    {
        // VA 0xE702C4
        get;
        // VA 0xE702CC
        private set;
    }

    public List<LevelInfo> GoldFilledLevels
    {
        // VA 0xE702D4
        get;
        // VA 0xE702DC
        private set;
    }

    // VA 0xE702E4
    private ProgressManager()
    {
        Init();
    }

    // VA 0xE70300
    private void Init()
    {
        _inventoryObjects = new Dictionary<string, ProgressInfo>();
        _interactableObjects = new Dictionary<string, ProgressInfo>();
        _screamers = new Dictionary<string, ProgressInfo>();
        _gold = new Dictionary<string, ProgressInfo>();
        ActivatedGolds = new Dictionary<string, int>();
        GoldFilledLevels = new List<LevelInfo>();
        PlayerInfo = new PlayerProgress();
    }

    // VA 0xE70478
    public static void LoadProgress(ProgressManager progress)
    {
        Instance = progress;
    }

    // VA 0xE70504
    public void RestartGame()
    {
        Init();
    }

    // VA 0xE70508
    public ProgressInfo GetInventoryObject(string name)
    {
        return GetProgressInfo(_inventoryObjects, name);
    }

    // VA 0xE70518
    private ProgressInfo GetProgressInfo(Dictionary<string, ProgressInfo> list, string name)
    {
        if (list.ContainsKey(name))
        {
            return list[name];
        }
        return null;
    }

    // VA 0xE705B4
    public void AddInventoryObject(string name, ProgressInfo info)
    {
        AddProgressInfo(_inventoryObjects, name, info);
    }

    // VA 0xE705C8
    private void AddProgressInfo(Dictionary<string, ProgressInfo> list, string name, ProgressInfo info)
    {
        if (list.ContainsKey(name))
        {
            list[name] = info;
            return;
        }
        list.Add(name, info);
    }

    // VA 0xE7068C
    public ProgressInfo GetInteractableObject(string name)
    {
        return GetProgressInfo(_interactableObjects, name);
    }

    // VA 0xE7069C
    public void AddInteractableObject(string name, ProgressInfo info)
    {
        AddProgressInfo(_interactableObjects, name, info);
    }

    // VA 0xE706B0
    public void RemoveInteractableObject(string name)
    {
        RemoveItem(_interactableObjects, name);
    }

    // VA 0xE706C0
    private void RemoveItem(Dictionary<string, ProgressInfo> list, string name)
    {
        list.Remove(name);
    }

    // VA 0xE70718
    public ProgressInfo GetScreamerObject(string name)
    {
        return GetProgressInfo(_screamers, name);
    }

    // VA 0xE70728
    public void AddScreamerObject(string name, ProgressInfo info)
    {
        AddProgressInfo(_screamers, name, info);
    }

    // VA 0xE7073C
    public ProgressInfo GetGoldObject(string name)
    {
        return GetProgressInfo(_gold, name);
    }

    // VA 0xE7074C
    public void AddGoldObject(string name, ProgressInfo info)
    {
        AddProgressInfo(_gold, name, info);
    }
}
