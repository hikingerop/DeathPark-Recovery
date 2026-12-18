// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/Freezing.txt.
using UnityEngine;

public class Freezing : MonoBehaviour
{
    public GameObject fogConditioner;

    public GameObject fogRoom;

    public GameObject pushPanel;

    public AudioClip lastTicking;

    // VA 0xE377A8
    private void Start()
    {
        fogConditioner.SetActive(true);
        fogRoom.SetActive(true);
    }

    // VA 0xE377E0
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.tag != "Player")
        {
            return;
        }
        Debug.Log("Начал замерзать");
        GameManager.Instance.Music.Play("Freeze", false);
        EventManager.Instance.SendEvent(EventsNames.Player.FREEZING, true);
        pushPanel.GetComponent<BoxCollider>().enabled = true;
    }

    // VA 0xE379E8
    private void OnTriggerExit(Collider collider)
    {
        if (collider.tag != "Player")
        {
            return;
        }
        Debug.Log("Перестал замерзать");
        GameManager.Instance.Music.Play("Building", false);
        EventManager.Instance.SendEvent(EventsNames.Player.FREEZING, false);
        GetComponent<BoxCollider>().enabled = false;
        fogConditioner.SetActive(false);
        fogRoom.SetActive(false);
    }
}
