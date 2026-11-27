// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/InventoryButton.txt.
using System;
using Events.EventsParams.Game;
using MoreMountains.NiceVibrations;
using UnityEngine;
using UnityEngine.EventSystems;

public class InventoryButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
{
    public Action onSwipe;

    // VA 0xE4D7E4
    public void OnPointerDown(PointerEventData eventData)
    {
        onSwipe?.Invoke();
        EventManager.Instance.SendEvent(EventsNames.Game.VIBRATION, new HapticVibration(HapticTypes.LightImpact, 0f));
    }
}
