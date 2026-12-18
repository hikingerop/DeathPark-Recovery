// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/DogFood.txt.
using System.Linq;
using UnityEngine;

public class DogFood : InteractWithInventoryItem
{
    public GameObject EnterTrigger;

    public GameObject dogHouse;

    // VA 0xE1C658 (lambda <>c.<Start>b__2_0 VA 0xE1CA08: x => x)
    public override void Start()
    {
        base.Start();
        if (usedList.All(x => x))
        {
            DeactivateDog();
        }
    }

    // VA 0xE1C79C
    public override bool Operate(InventoryCell item)
    {
        if (item.name == "MeatWithPills")
        {
            usedList[0] = true;
            DeactivateDog();
        }
        else
        {
            MessageManager.Instance.ShowMessageWithDuration("Game/MeatNotEnough");
        }
        dogHouse.GetComponent<AudioSource>().Stop();
        GameManager.Instance.Audio.Play("DogEat", gameObject, false);
        return true;
    }

    // VA 0xE1C780
    private void DeactivateDog()
    {
        EnterTrigger.SetActive(false);
    }
}
