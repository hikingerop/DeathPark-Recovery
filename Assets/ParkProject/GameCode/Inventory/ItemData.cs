// Stage37.1 game code recovery (RECOVERED from metadata, Assembly-CSharp). Fields and attribute exactly as in the metadata.
using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "Inventory/Item data")]
public class ItemData : ScriptableObject
{
    // The metadata declares a field "name" that hides UnityEngine.Object.name.
    public new string name;

    public Sprite image;

    public bool notDropped;

    public bool notShowInInventory;

    public bool reusable;

    public string messageOnPickup;

    public string messageOnDrop;

    public string hintIdPickup;

    public string hintIdDrop;
}
