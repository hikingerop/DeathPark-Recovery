// Stage37.1 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/InteractWithInventoryItem.txt. "VA" = virtual address in libil2cpp.so.
using System.Collections;
using UnityEngine;

public abstract class InteractWithInventoryItem : MonoBehaviour
{
    private Renderer _renderer;

    private Shader _mobileXShader;

    private Color32 _realColor;

    private Coroutine _flashCoroutine;

    private bool _isQuitting;

    private bool _isFlashing;

    public ItemData[] itemsToInteract;

    public bool[] usedList;

    public string messageHint;

    public bool flashingIn = true;

    public int redCol;

    public int greenCol;

    public int blueCol;

    // VA 0xE2A2A0 (.cctor): 0x3E19999A = 0.15f
    public static float flashSpeed = 0.15f;

    public bool notFlashing;

    public abstract bool Operate(InventoryCell item);

    // VA 0xE2754C
    public virtual void Start()
    {
        ProgressInfo info = ProgressManager.Instance.GetInteractableObject(gameObject.name);
        if (info != null && info.UsedList != null)
        {
            usedList = info.UsedList;
        }
        if (usedList == null || usedList.Length == 0)
        {
            usedList = new bool[1];
        }
        _renderer = GetComponent<Renderer>();
        if (_renderer != null && !notFlashing)
        {
            _realColor = _renderer.material.color;
        }
    }

    // VA 0xE29C58
    private void OnApplicationQuit()
    {
        _isQuitting = true;
    }

    // VA 0xE29C64
    private void OnEnable()
    {
        EventManager.Instance.StartListening<InteractWithInventoryItem>(EventsNames.Game.ON_HIGHLIGHT_ITEM, OnHighlightItem);
        EventManager.Instance.StartListening(EventsNames.Game.OFF_HIGHLIGHT_ITEM, OffHighlightItem);
    }

    // VA 0xE29E54
    private void OnDisable()
    {
        if (_isQuitting)
        {
            return;
        }
        EventManager.Instance.StopListening<InteractWithInventoryItem>(EventsNames.Game.ON_HIGHLIGHT_ITEM, OnHighlightItem);
        EventManager.Instance.StopListening(EventsNames.Game.OFF_HIGHLIGHT_ITEM, OffHighlightItem);
    }

    // VA 0xE2A060
    private void OnHighlightItem(InteractWithInventoryItem item)
    {
        if (this == item && _renderer != null && !_isFlashing && !notFlashing)
        {
            _flashCoroutine = StartCoroutine(FlashObject());
        }
    }

    // VA 0xE2A184
    private void OffHighlightItem()
    {
        if (_renderer != null)
        {
            if (_isFlashing && _flashCoroutine != null)
            {
                StopCoroutine(_flashCoroutine);
                _isFlashing = false;
            }
            if (!notFlashing)
            {
                _renderer.material.color = _realColor;
            }
        }
    }

    // VA 0xE2A124 (iterator <FlashObject>d__22, MoveNext VA 0xE2A2F4)
    private IEnumerator FlashObject()
    {
        _isFlashing = true;
        while (true)
        {
            yield return new WaitForSeconds(flashSpeed);
            if (flashingIn)
            {
                if (redCol > 100)
                {
                    redCol -= 25;
                }
                else
                {
                    flashingIn = false;
                    redCol += 25;
                }
            }
            else if (redCol < 250)
            {
                redCol += 25;
            }
            else
            {
                flashingIn = true;
            }
            _renderer.material.color = new Color32((byte)redCol, (byte)greenCol, (byte)blueCol, 255);
        }
    }

    // VA 0xE27A28: field initialiser flashingIn = true
    protected InteractWithInventoryItem()
    {
    }
}
