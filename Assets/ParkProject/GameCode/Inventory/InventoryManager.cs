// Stage37.1 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/InventoryManager.txt. "VA" = virtual address in libil2cpp.so.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Analytics;

[CreateAssetMenu(fileName = "InventoryManager", menuName = "Managers/Inventory manager")]
public class InventoryManager : ScriptableObject
{
    public ItemData[] allInventory;

    public List<InventoryCell> Items
    {
        // VA 0xE68B08
        get;
        // VA 0xE68B10
        private set;
    } = new List<InventoryCell>();

    // add VA 0xE68B18 / remove VA 0xE68BC8
    public event EventHandler<InventoryEventArgs> ItemAdded;

    // add VA 0xE68C78 / remove VA 0xE68D28
    public event EventHandler<InventoryEventArgs> ItemRemoved;

    // VA 0xE56588 (note: the item, not the manager, is passed as the event sender)
    public void AddItem(InventoryCell inventoryItem)
    {
        Items.Add(inventoryItem);
        ItemAdded?.Invoke(inventoryItem, new InventoryEventArgs(inventoryItem));
        Analytics.CustomEvent("TakeItem", new Dictionary<string, object> { { "name", inventoryItem.name } });
    }

    // VA 0xE54BF8
    public void RemoveItem(InventoryCell inventoryItem)
    {
        Items.Remove(inventoryItem);
        ItemRemoved?.Invoke(inventoryItem, new InventoryEventArgs(inventoryItem));
    }

    // VA 0xE60040
    public void Clear()
    {
        Items = new List<InventoryCell>();
        EventManager.Instance.SendEvent(EventsNames.UI.UPDATE_INVENTORY);
    }

    // VA 0xE68DD8 (closure <>c__DisplayClass14_0, lambda b__0 VA 0xE69238: x => x.name == item)
    public void LoadProgress(List<string> items)
    {
        Items = new List<InventoryCell>();
        foreach (string item in items)
        {
            ItemData itemData = allInventory.Single(x => x.name == item);
            Items.Add(new InventoryCell(itemData));
        }
        EventManager.Instance.SendEvent(EventsNames.UI.UPDATE_INVENTORY);
    }
}
