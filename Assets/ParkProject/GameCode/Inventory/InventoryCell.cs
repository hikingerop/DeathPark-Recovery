// Stage37.1 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/InventoryCell.txt. "VA" = virtual address in libil2cpp.so.
using System;
using System.Linq;
using UnityEngine;

[Serializable]
public class InventoryCell
{
    private float _distanceToApply = 1.5f;

    public string name;

    public Sprite image;

    public bool notDropped;

    public bool notShowInInventory;

    public bool reusable;

    public string messageOnDrop;

    public string messageOnPickup;

    public string hintIdPickup;

    public string hintIdDrop;

    // VA 0xE53E60
    public InventoryCell(ItemData item)
    {
        name = item.name;
        image = item.image;
        notDropped = item.notDropped;
        notShowInInventory = item.notShowInInventory;
        reusable = item.reusable;
        messageOnPickup = item.messageOnPickup;
        messageOnDrop = item.messageOnDrop;
        hintIdPickup = item.hintIdPickup;
        hintIdDrop = item.hintIdDrop;
    }

    // VA 0xE53EC0 (lambda <>c.<OnApply>b__11_0 VA 0xE54410: x => !x)
    public bool OnApply()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        Physics.Raycast(ray, out hit, _distanceToApply);
        if (hit.collider == null)
        {
            return false;
        }
        InteractWithInventoryItem target = hit.collider.GetComponent<InteractWithInventoryItem>();
        if (target == null)
        {
            return false;
        }
        if (!target.usedList.Any(x => !x))
        {
            return false;
        }
        foreach (ItemData itemData in target.itemsToInteract)
        {
            if (itemData.name == name)
            {
                Debug.Log("Предметы подошли");
                if (target.Operate(this))
                {
                    // MessageManager.ShowMessageWithDuration(string) is inlined here as (phraseName, _defaultDuration).
                    MessageManager.Instance.ShowMessageWithDuration(messageOnDrop);
                    ProgressManager.Instance.AddInteractableObject(target.name, new ProgressInfo { UsedList = target.usedList });
                    EventManager.Instance.SendEvent(EventsNames.UI.HIDE_INVENTORY_PANEL);
                    return true;
                }
                MessageManager.Instance.ShowMessageWithDuration("Game/CantUse");
                return false;
            }
        }
        MessageManager.Instance.ShowMessageWithDuration("Game/CantUse");
        return false;
    }
}
