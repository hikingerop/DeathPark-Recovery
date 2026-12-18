// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/CompletedFiveRooms.txt.
using System.Linq;
using UnityEngine;

public class CompletedFiveRooms : MonoBehaviour
{
    // VA 0xE3BC78 (lambda <>c.<Start>b__0_0 VA 0xE3BE94: x => x.name == "Screwdriver")
    private void Start()
    {
        BoxCollider boxCollider = GetComponent<BoxCollider>();
        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
        bool value = GameManager.Instance.Inventory.Items.Any(x => x.name == "Screwdriver");
        boxCollider.enabled = value;
        meshRenderer.enabled = value;
    }
}
