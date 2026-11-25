// Stage37.1 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/InventoryItem.txt. "VA" = virtual address in libil2cpp.so.
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InventoryItem : MonoBehaviour, IInteractable
{
    private Renderer _renderer;

    private Shader _standardShader;

    private Color32 _realColor;

    private bool _isQuitting;

    private Coroutine _flashCoroutine;

    private bool _isFlashing;

    public ItemData item;

    public bool flashingIn = true;

    public int redCol;

    public int greenCol;

    public int blueCol;

    // VA 0xE372A4 (.cctor): 0x3E19999A = 0.15f
    public static float flashSpeed = 0.15f;

    public List<DifficultyType> difficultyTypes;

    // VA 0xE36808
    private void Start()
    {
        if (difficultyTypes.Any() && !difficultyTypes.Contains(SettingsManager.Instance.Difficulty))
        {
            Destroy(gameObject);
            return;
        }
        ProgressInfo info = ProgressManager.Instance.GetInventoryObject(gameObject.name);
        if (info != null)
        {
            if (info.Taken)
            {
                gameObject.SetActive(false);
                return;
            }
            MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
            BoxCollider boxCollider = GetComponent<BoxCollider>();
            if (meshRenderer != null && !meshRenderer.enabled)
            {
                meshRenderer.enabled = true;
            }
            if (boxCollider != null && !boxCollider.enabled)
            {
                boxCollider.enabled = true;
            }
        }
        _renderer = GetComponent<Renderer>();
        if (_renderer != null)
        {
            _realColor = _renderer.material.color;
        }
    }

    // VA 0xE36B68
    public void OnPickup()
    {
        ProgressManager.Instance.AddInventoryObject(gameObject.name, new ProgressInfo { Taken = true });
        gameObject.SetActive(false);
    }

    // VA 0xE36C84
    private void OnApplicationQuit()
    {
        _isQuitting = true;
    }

    // VA 0xE36C90
    private void OnEnable()
    {
        EventManager.Instance.StartListening<IInteractable>(EventsNames.Game.ON_HIGHLIGHT_INVENTORY_ITEM, OnHighlightItem);
        EventManager.Instance.StartListening(EventsNames.Game.OFF_HIGHLIGHT_INVENTORY_ITEM, OffHighlightItem);
    }

    // VA 0xE36E80
    private void OnDisable()
    {
        if (_isQuitting)
        {
            return;
        }
        EventManager.Instance.StopListening<IInteractable>(EventsNames.Game.ON_HIGHLIGHT_INVENTORY_ITEM, OnHighlightItem);
        EventManager.Instance.StopListening(EventsNames.Game.OFF_HIGHLIGHT_INVENTORY_ITEM, OffHighlightItem);
    }

    // VA 0xE3708C (reference comparison in the binary)
    private void OnHighlightItem(IInteractable item)
    {
        if ((object)this == item && _renderer != null && !_isFlashing)
        {
            _flashCoroutine = StartCoroutine(FlashObject());
        }
    }

    // VA 0xE37184
    private void OffHighlightItem()
    {
        if (_renderer != null)
        {
            if (_isFlashing)
            {
                StopCoroutine(_flashCoroutine);
                _isFlashing = false;
            }
            _renderer.material.color = _realColor;
        }
    }

    // VA 0xE37124 (iterator <FlashObject>d__20, MoveNext VA 0xE372F8)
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
}
