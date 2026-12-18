// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/Jack.txt.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Analytics;

public class Jack : MonoBehaviour, IInteractable
{
    public ItemData item;

    // VA 0xE2E040
    private void Start()
    {
        if (GeneralProgressManager.Instance.HasJack(gameObject.name))
        {
            gameObject.SetActive(false);
        }
    }

    // VA 0xE2E124
    public void OnPickup()
    {
        GeneralProgressManager.Instance.AddJack(gameObject.name);
        gameObject.SetActive(false);
        HiddenObject hiddenObject = new HiddenObject(item);
        hiddenObject.messageOnPickup = string.Format(MessageManager.Instance.GetMessageByPhraseName(hiddenObject.messageOnPickup), GeneralProgressManager.Instance.CountJacks());
        EventManager.Instance.SendEvent(EventsNames.Player.TAKE_HIDDEN_ITEM, hiddenObject);
        Analytics.CustomEvent("TakeJack", new Dictionary<string, object> { { "name", gameObject.name } });
    }
}
