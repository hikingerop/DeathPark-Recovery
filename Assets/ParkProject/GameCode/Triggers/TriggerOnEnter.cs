// Stage37.1 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/TriggerOnEnter.txt. "VA" = virtual address in libil2cpp.so.
// Note: "СheckVisible" starts with the Cyrillic letter U+0421, exactly as in the metadata.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Analytics;

public class TriggerOnEnter : MonoBehaviour
{
    public GameObject doorOnEnter;

    public GameObject enterPlace;

    public GameObject wallOnEnter;

    public GameObject marker;

    public GameObject markerPlace;

    public GameObject labrinth;

    public bool PlayerInTheRoom;

    public bool roomIsActive;

    public bool roomEnabled = true;

    public bool roomThreeAgain;

    // VA 0xE3CABC
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Player") && roomEnabled)
        {
            PlayerInTheRoom = true;
            StartCoroutine(roomStartWorks());
        }
    }

    // VA 0xE3CBAC
    private void OnTriggerExit(Collider collider)
    {
        if (collider.CompareTag("Player"))
        {
            PlayerInTheRoom = false;
        }
    }

    // VA 0xE3CB4C (iterator <roomStartWorks>d__12, MoveNext VA 0xE3CF1C)
    private IEnumerator roomStartWorks()
    {
        while (doorOnEnter.activeSelf && PlayerInTheRoom)
        {
            if (!СheckVisible(doorOnEnter) && !СheckVisible(enterPlace))
            {
                wallOnEnter.SetActive(true);
                doorOnEnter.SetActive(false);
                roomIsActive = true;
                if (labrinth != null)
                {
                    labrinth.SetActive(false);
                    GameManager.Instance.Enemy.Remove();
                    GameManager.Instance.Music.Play("FiveRooms", false);
                    GameManager.Instance.HitSound.Play("HitPiano");
                }
                StartCoroutine(ShowMarker());
                Analytics.CustomEvent("Checkpoint", new Dictionary<string, object> { { "name", "FirstRoom" } });
                Debug.Log("Завершил начальную куратину");
                yield break;
            }
            yield return null;
        }
    }

    // VA 0xE3CC38 (iterator <ShowMarker>d__13, MoveNext VA 0xE3CD34)
    private IEnumerator ShowMarker()
    {
        yield return new WaitForSeconds(0.01f);
        if (roomThreeAgain)
        {
            marker.GetComponent<MarkerThirdRoom>().StartCoroutine("RoomReset");
            yield break;
        }
        while (!marker.activeSelf)
        {
            if (!СheckVisible(markerPlace))
            {
                marker.SetActive(true);
            }
            yield return null;
        }
        roomIsActive = false;
        Debug.Log("Завершил куратину показа маркера");
    }

    // VA 0xE3CCC0
    private bool СheckVisible(GameObject target)
    {
        return GameManager.Instance.Player.СheckVisible(target);
    }
}
