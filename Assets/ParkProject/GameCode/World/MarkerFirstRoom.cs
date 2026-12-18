// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/MarkerFirstRoom.txt. Coroutine loops rebuilt from the iterator state machines.
using System.Collections;
using UnityEngine;

public class MarkerFirstRoom : MonoBehaviour
{
    public GameObject graffity;

    public GameObject graffityPlace;

    public GameObject wallOnExit;

    public GameObject doorOnExit;

    public TriggerOnEnter nextRoomTrigger;

    public TriggerOnEnter thisRoomTrigger;

    public GameObject wallOnEnter;

    public GameObject doorOnEnter;

    // .ctor VA 0xE3C244: true
    private bool scriptIsWorking = true;

    private bool firstRoomAgain;

    public bool playerInMarker;

    public bool wallOnExitOff;

    public bool doorOnExitIsVisible;

    // VA 0xE3BEE8
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Player"))
        {
            Debug.Log("Зашел в метку");
            playerInMarker = true;
            StartCoroutine(!firstRoomAgain ? ShowGraffity() : CheckDoorVisible());
        }
    }

    // VA 0xE3BFC4 (iterator <ShowGraffity>d__15, MoveNext VA 0xE3C8CC)
    private IEnumerator ShowGraffity()
    {
        while (!doorOnExitIsVisible)
        {
            if (!playerInMarker)
            {
                wallOnExit.SetActive(true);
                wallOnExitOff = false;
                if (graffity.activeSelf && !СheckVisible(graffityPlace))
                {
                    graffity.gameObject.SetActive(false);
                }
            }
            else if (СheckVisible(graffityPlace))
            {
                if (graffity.activeSelf && СheckVisible(graffity))
                {
                    wallOnExit.SetActive(false);
                    wallOnExitOff = true;
                    StartCoroutine(CheckDoorVisible());
                }
            }
            else
            {
                graffity.gameObject.SetActive(true);
            }
            yield return null;
        }
        Debug.Log("Завершил куратину показа графити");
    }

    // VA 0xE3C02C (iterator <CheckDoorVisible>d__16, MoveNext VA 0xE3C258)
    private IEnumerator CheckDoorVisible()
    {
        while (scriptIsWorking && playerInMarker)
        {
            if (СheckVisible(doorOnExit))
            {
                doorOnExitIsVisible = true;
                graffity.SetActive(false);
                scriptIsWorking = false;
                Debug.Log("Завершил куратину проверки видимости двери");
                StartCoroutine(RoomReset());
                GameManager.Instance.Hint.Done("FirstRoom");
                yield break;
            }
            yield return null;
        }
    }

    // VA 0xE3C08C
    private void OnTriggerExit(Collider collider)
    {
        if (collider.CompareTag("Player"))
        {
            Debug.Log("Вышел с метки");
            playerInMarker = false;
        }
    }

    // VA 0xE3C15C (iterator <RoomReset>d__17, MoveNext VA 0xE3C3E4)
    private IEnumerator RoomReset()
    {
        while (!nextRoomTrigger.roomIsActive)
        {
            yield return null;
        }
        graffity.gameObject.SetActive(false);
        wallOnExit.gameObject.SetActive(false);
        doorOnExit.SetActive(true);
        doorOnExit.GetComponent<Door>().ResetState();
        playerInMarker = false;
        wallOnExitOff = false;
        doorOnExitIsVisible = false;
        scriptIsWorking = true;
        thisRoomTrigger.roomEnabled = false;
        Debug.Log("Комната 1 завершила резет");
        gameObject.SetActive(true);
        firstRoomAgain = true;
    }

    // VA 0xE3C1E4
    private bool СheckVisible(GameObject target)
    {
        return GameManager.Instance.Player.СheckVisible(target);
    }
}
