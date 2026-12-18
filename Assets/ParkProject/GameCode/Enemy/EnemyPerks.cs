// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/EnemyPerks.txt.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemyPerks : MonoBehaviour
{
    public PerkInfo[] perks;

    // VA 0xE20140 (closure <>c__DisplayClass1_0, lambda b__0 VA 0xE204A8: x => x.perkType == playerPerk.Key)
    private void Start()
    {
        foreach (KeyValuePair<PerkType, int> playerPerk in ProgressManager.Instance.PlayerInfo.CurrentPerks)
        {
            PerkInfo perk = perks.FirstOrDefault(x => x.perkType == playerPerk.Key);
            if (perk != null)
            {
                perk.gameObject.SetActive(true);
            }
        }
    }
}
