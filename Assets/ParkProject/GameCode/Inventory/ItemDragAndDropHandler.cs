// Stage37.1 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/ItemDragAndDropHandler.txt. "VA" = virtual address in libil2cpp.so.
using Events.EventsParams.Game;
using MoreMountains.NiceVibrations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemDragAndDropHandler : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
    private Transform _HUD;

    private Transform _inventoryPanel;

    private Vector3 _startPosition;

    public bool IsDragable
    {
        // VA 0xE546D8
        get { return InventoryItem != null; }
    }

    public InventoryCell InventoryItem
    {
        // VA 0xE546E8
        get;
        // VA 0xE546F0
        private set;
    }

    // VA 0xE546F8
    private void Start()
    {
        _HUD = GameObject.Find("HUD").transform;
    }

    // VA 0xE54758
    public void SetInventoryItem(InventoryCell inventoryItem)
    {
        InventoryItem = inventoryItem;
        Image image = transform.GetComponent<Image>();
        image.sprite = inventoryItem?.image;
        // UNCERTAIN: "InventoryItem != null" and "IsDragable" compile identically here.
        image.SetOpacity(InventoryItem != null ? 0.8f : 0f);
    }

    // VA 0xE54810
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (InventoryItem != null)
        {
            _startPosition = transform.localPosition;
            _inventoryPanel = transform.parent;
            EventManager.Instance.SendEvent<HapticVibration>(EventsNames.Game.VIBRATION, new HapticVibration(HapticTypes.LightImpact));
        }
    }

    // VA 0xE54988
    public void OnDrag(PointerEventData eventData)
    {
        if (InventoryItem != null)
        {
            transform.position = eventData.position;
            transform.SetParent(_HUD);
        }
    }

    // VA 0xE549F8
    public void OnEndDrag(PointerEventData eventData)
    {
        if (InventoryItem == null)
        {
            return;
        }
        transform.SetParent(_inventoryPanel);
        transform.localPosition = _startPosition;
        if (!InventoryItem.OnApply() || InventoryItem.notDropped)
        {
            return;
        }
        if (!string.IsNullOrEmpty(InventoryItem.hintIdDrop))
        {
            GameManager.Instance.Hint.Done(InventoryItem.hintIdDrop);
        }
        GameManager.Instance.Inventory.RemoveItem(InventoryItem);
        EventManager.Instance.SendEvent<HapticVibration>(EventsNames.Game.VIBRATION, new HapticVibration(HapticTypes.Success));
    }
}
