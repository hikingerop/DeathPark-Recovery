// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/MarkerFourthRoom.txt. Coroutine loops rebuilt from the iterator state machines.
using System.Collections;
using UnityEngine;

public class MarkerFourthRoom : MonoBehaviour
{
    public GameObject fourthRoom;

    public GameObject firstRoom;

    public Door doorFirstRoom;

    public float rotation;

    public GameObject graffity;

    public GameObject graffityHint;

    public GameObject graffityPlace;

    public GameObject wallOnExit;

    public GameObject hallToExitBack;

    public GameObject triggerToExitBack;

    public TriggerOnEnter triggerOnEnterTwo;

    public TriggerOnEnterFive triggerOnEnterFive;

    public GameObject wallOnEnter;

    public GameObject doorOnEnter;

    // .ctor VA 0xE3EF20: true
    private bool scriptIsWorking = true;

    public GameObject roomOne;

    public GameObject coridorToSecondRoom;

    public bool playerInMarker;

    public bool wallOnExitOff;

    public bool doorOnExitIsVisible;

    private int _cycleCounter;

    // VA 0xE3EBB4
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Player"))
        {
            Debug.Log("Зашел в метку");
            playerInMarker = true;
            StartCoroutine(ShowGraffity());
        }
    }

    // VA 0xE3EC80 (iterator <ShowGraffity>d__23, MoveNext VA 0xE3F6BC)
    private IEnumerator ShowGraffity()
    {
        while (!doorOnExitIsVisible)
        {
            if (playerInMarker)
            {
                if (СheckVisible(graffityPlace))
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
                    if (_cycleCounter > 0)
                    {
                        graffityHint.gameObject.SetActive(true);
                    }
                }
            }
            yield return null;
        }
        Debug.Log("Завершил куратину показа графити");
    }

    // VA 0xE3ECE0
    private void OnTriggerExit(Collider collider)
    {
        if (collider.CompareTag("Player"))
        {
            Debug.Log("Вышел с метки");
            playerInMarker = false;
        }
    }

    // VA 0xE3EDB0 (iterator <CheckDoorVisible>d__24, MoveNext VA 0xE3EF34; PlayerManager.GetPlayer() inlined)
    private IEnumerator CheckDoorVisible()
    {
        while (scriptIsWorking)
        {
            if (СheckVisible(hallToExitBack))
            {
                hallToExitBack.gameObject.SetActive(false);
                doorOnExitIsVisible = true;
                roomOne.SetActive(true);
                coridorToSecondRoom.SetActive(false);
                Teleport.LocalMove(GameManager.Instance.Player.GetPlayer().gameObject, fourthRoom, firstRoom);
                Debug.Log("Телепорт из 4 комнаты в 1: увидел дверь");
                Transform playerTransform = GameManager.Instance.Player.GetPlayer().transform;
                // Quaternion components (not Euler angles) are passed to Transform.Rotate, as in the binary.
                playerTransform.Rotate(playerTransform.rotation.x, playerTransform.rotation.y + -90f, playerTransform.rotation.z);
                doorFirstRoom.ResetState();
                graffity.SetActive(false);
                graffityHint.SetActive(false);
                Debug.Log("Запустил куратину резета 4 комнаты потому что увидел дверь");
                _cycleCounter++;
                StartCoroutine(RoomReset());
                scriptIsWorking = false;
                yield break;
            }
            if (triggerToExitBack.GetComponent<HoleToExitBack>().playerInTheHole)
            {
                Debug.Log("Запустил куратину резета 4 комнаты потому что зашел в проход");
                StartCoroutine(RoomReset());
                scriptIsWorking = false;
                GameManager.Instance.Hint.Done("FourthRoom");
                yield break;
            }
            yield return null;
        }
    }

    // VA 0xE3EE38 (iterator <RoomReset>d__25, MoveNext VA 0xE3F488)
    private IEnumerator RoomReset()
    {
        while (!triggerOnEnterTwo.roomIsActive && !triggerOnEnterFive.roomIsActive)
        {
            yield return null;
        }
        doorOnEnter.gameObject.SetActive(true);
        doorOnEnter.GetComponent<Door>().ResetState();
        wallOnEnter.gameObject.SetActive(false);
        graffity.gameObject.SetActive(false);
        graffityHint.gameObject.SetActive(false);
        wallOnExit.gameObject.SetActive(true);
        hallToExitBack.gameObject.SetActive(true);
        playerInMarker = false;
        wallOnExitOff = false;
        doorOnExitIsVisible = false;
        scriptIsWorking = true;
        Debug.Log("Комната 4 завершила резет");
        gameObject.SetActive(false);
    }

    // VA 0xE3EEC0
    private bool СheckVisible(GameObject target)
    {
        return GameManager.Instance.Player.СheckVisible(target);
    }
}
