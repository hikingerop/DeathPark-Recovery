// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/Chain.txt.
using System;
using System.Linq;
using UnityEngine;

public class Chain : InteractWithInventoryItem
{
    public GameObject chain;

    public string targetName;

    // add VA 0xE28364 / remove VA 0xE28400
    public event EventHandler ChainOn;

    // VA 0xE2849C (lambda <>c.<Start>b__5_0 VA 0xE287DC: x => x)
    public override void Start()
    {
        base.Start();
        if (usedList.All(x => x))
        {
            ActivateChain();
        }
    }

    // VA 0xE285C0
    private void ActivateChain()
    {
        chain.gameObject.SetActive(true);
        ChainOn?.Invoke(this, null);
    }

    // VA 0xE28618
    public override bool Operate(InventoryCell item)
    {
        GameManager.Instance.Audio.Play("Chain", gameObject, false);
        ActivateChain();
        usedList[0] = true;
        GameManager.Instance.Hint.Done("UseChain" + targetName);
        return true;
    }
}
