// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/GoldManager.txt. Dictionary<int, int> entries are (percent, gold count),
// order of the key/value registers checked in the disassembly of Start.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class GoldManager : MonoBehaviour
{
    private bool _isQuitting;

    private List<GoldInfo> _levelGoldInfo;

    public Action OnActivatedGoldsChanged;

    // VA 0xE632DC
    private void Start()
    {
        GoldInfo bedroom = new GoldInfo(LevelInfo.Bedroom, 8, new Dictionary<int, int> { { 100, 1 } });
        GoldInfo park = new GoldInfo(LevelInfo.Park, 120, new Dictionary<int, int> { { 15, 1 }, { 10, 2 }, { 5, 12 }, { 1, 5 } });
        GoldInfo building = new GoldInfo(LevelInfo.Building, 100, new Dictionary<int, int> { { 25, 1 }, { 15, 2 }, { 10, 2 }, { 5, 5 } });
        GoldInfo labyrinth = new GoldInfo(LevelInfo.Labyrinth, 60, new Dictionary<int, int> { { 25, 1 }, { 15, 2 }, { 10, 2 }, { 5, 5 } });
        GoldInfo tent = new GoldInfo(LevelInfo.Tent, 40, new Dictionary<int, int> { { 25, 2 }, { 20, 2 }, { 10, 1 } });
        _levelGoldInfo = new List<GoldInfo> { bedroom, park, building, labyrinth, tent };
    }

    // VA 0xE6372C (lambda <>c.<GetFullBalance>b__4_0 VA 0xE6427C: x => x.Balance)
    public int GetFullBalance()
    {
        return _levelGoldInfo.Sum(x => x.Balance);
    }

    // VA 0xE63820
    private void OnApplicationQuit()
    {
        _isQuitting = true;
    }

    // VA 0xE6382C
    private void OnEnable()
    {
        Debug.Log("GoldManager подписка на события");
        EventManager.Instance.StartListening(EventsNames.Game.ACTIVATE_GOLD, ActivateGold);
    }

    // VA 0xE63998
    private void OnDisable()
    {
        if (_isQuitting)
        {
            return;
        }
        Debug.Log("GoldManager отписка от событий");
        EventManager.Instance.StopListening(EventsNames.Game.ACTIVATE_GOLD, ActivateGold);
    }

    // VA 0xE63B1C (closure <>c__DisplayClass8_0, lambdas <>c.<ActivateGold>b__8_0 VA 0xE64294: s => s.GetComponent<Gold>(),
    // b__1 VA 0xE642F0: x => x.Level == curLevel). The rounding is Math.Round(double) (to even), inlined.
    private void ActivateGold()
    {
        LevelInfo curLevel = GameManager.Instance.Level.CurrentLevel.Level;
        if (curLevel == LevelInfo.Park && ProgressManager.Instance.PlayerInfo.TrainingMode)
        {
            return;
        }
        if (ProgressManager.Instance.GoldFilledLevels.Contains(curLevel))
        {
            OnActivatedGoldsChanged?.Invoke();
            return;
        }
        Gold[] golds = GameObject.FindGameObjectsWithTag("Gold").Select(s => s.GetComponent<Gold>()).ToArray();
        GoldInfo goldInfo = _levelGoldInfo.Single(x => x.Level == curLevel);
        for (int i = 0; i < goldInfo.GoldCount; i++)
        {
            Gold gold = golds[Random.Range(0, golds.Length)];
            if (ProgressManager.Instance.ActivatedGolds.ContainsKey(gold.name))
            {
                i--;
            }
            else
            {
                gold.gameObject.SetActive(true);
                gold.amount = (int)Math.Round(goldInfo.Balance * goldInfo.GetPercentSpreading(i) / 100f);
                Debug.Log(gold.amount);
                ProgressManager.Instance.ActivatedGolds.Add(gold.gameObject.name, gold.amount);
            }
        }
        ProgressManager.Instance.GoldFilledLevels.Add(curLevel);
        OnActivatedGoldsChanged?.Invoke();
    }
}
