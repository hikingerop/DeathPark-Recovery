// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/MarkerSecondRoom.txt. Coroutine loops rebuilt from the iterator state machines.
using System.Collections;
using UnityEngine;

public class MarkerSecondRoom : MonoBehaviour
{
    public GameObject graffity;

    public GameObject graffityPlace;

    public GameObject wallOnExit;

    public GameObject doorOnExit;

    public TriggerOnEnter nextRoomTrigger;

    public TriggerOnEnter thisRoomTrigger;

    public GameObject wallOnEnter;

    public GameObject doorOnEnter;

    private Player player;

    public bool playerInMarker;

    public bool wallOnExitOff;

    public bool doorOnExitIsVisible;

    // .ctor VA 0xE3D590: true
    private bool scriptIsWorking = true;

    // VA 0xE3D224
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Player"))
        {
            Debug.Log("Зашел в метку");
            playerInMarker = true;
            StartCoroutine(ShowGraffity());
        }
    }

    // VA 0xE3D2F0 (iterator <ShowGraffity>d__15, MoveNext VA 0xE3D9A8; PlayerManager.GetPlayer() inlined)
    private IEnumerator ShowGraffity()
    {
        player = GameManager.Instance.Player.GetPlayer();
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
                if (graffity.activeSelf && СheckVisible(graffity) && player.IsSitting)
                {
                    wallOnExit.SetActive(false);
                    wallOnExitOff = true;
                    StartCoroutine(CheckDoorVisible());
                }
                else if (!GameManager.Instance.Player.GetPlayer().IsSitting || !wallOnExitOff)
                {
                    wallOnExit.SetActive(true);
                    wallOnExitOff = false;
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

    // VA 0xE3D350
    private void OnTriggerExit(Collider collider)
    {
        if (collider.CompareTag("Player"))
        {
            Debug.Log("Вышел с метки");
            playerInMarker = false;
        }
    }

    // VA 0xE3D420 (iterator <CheckDoorVisible>d__16, MoveNext VA 0xE3D5A4)
    private IEnumerator CheckDoorVisible()
    {
        while (scriptIsWorking && playerInMarker && player.IsSitting)
        {
            if (СheckVisible(doorOnExit))
            {
                doorOnExitIsVisible = true;
                doorOnExit.GetComponent<Door>().Locked = false;
                graffity.SetActive(false);
                Debug.Log("Завершил куратину проверки видимости двери");
                StartCoroutine(RoomReset());
                scriptIsWorking = false;
                GameManager.Instance.Hint.Done("SecondRoom");
                yield break;
            }
            yield return null;
        }
    }

    // VA 0xE3D4A8 (iterator <RoomReset>d__17, MoveNext VA 0xE3D774)
    private IEnumerator RoomReset()
    {
        while (!nextRoomTrigger.roomIsActive || !nextRoomTrigger.PlayerInTheRoom)
        {
            yield return null;
        }
        doorOnEnter.SetActive(true);
        doorOnEnter.GetComponent<Door>().ResetState();
        wallOnEnter.gameObject.SetActive(false);
        graffity.gameObject.SetActive(false);
        wallOnExit.gameObject.SetActive(true);
        doorOnExit.SetActive(true);
        doorOnExit.GetComponent<Door>().Locked = true;
        doorOnExit.GetComponent<Door>().ResetState();
        playerInMarker = false;
        wallOnExitOff = false;
        doorOnExitIsVisible = false;
        scriptIsWorking = true;
        Debug.Log("Комната 2 завершила резет");
        gameObject.SetActive(false);
    }

    // VA 0xE3D530
    private bool СheckVisible(GameObject target)
    {
        return GameManager.Instance.Player.СheckVisible(target);
    }
}
