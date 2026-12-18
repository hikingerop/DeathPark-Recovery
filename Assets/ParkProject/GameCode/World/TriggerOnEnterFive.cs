// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/TriggerOnEnterFive.txt. The coroutine loops were rebuilt from the iterator
// state machines (loop exits checked in the disassembly of SnowNextGraffity).
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Analytics;

public class TriggerOnEnterFive : MonoBehaviour
{
    public GameObject doorOnEnter;

    public GameObject enterPlace;

    public GameObject wallOnEnter;

    public GameObject graffityPlace;

    public GameObject graffity1;

    public GameObject graffity2;

    public GameObject graffity3;

    public GameObject graffity4;

    public GameObject currentGraffity;

    public Door coridorDoor1;

    public Door coridorDoor2;

    public Door coridorDoor3;

    public Door coridorDoor4;

    public Door coridorDoor5;

    public Door coridorDoor6;

    public GameObject doorOnRightExit;

    public GameObject doorHoleOnRightExit;

    private bool _isQuitting;

    private int _countItem;

    // .ctor VA 0xE40BC4: "Death"
    public string currentCoridor = "Death";

    public GameObject DeathCoridorTrigger;

    public GameObject DefeatCoridorTrigger;

    public GameObject RebirthCoridorTrigger;

    public GameObject MurderCoridorTrigger;

    public GameObject AttemptCoridorTrigger;

    public GameObject SalvationCoridorTrigger;

    public GameObject roomOne;

    public GameObject coridorToSecondRoom;

    public bool PlayerInTheRoom;

    public bool roomIsActive;

    // .ctor VA 0xE40BC4: true
    public bool roomEnabled = true;

    // VA 0xE401A4
    private void OnApplicationQuit()
    {
        _isQuitting = true;
    }

    // VA 0xE401B0
    private void OnEnable()
    {
        EventManager.Instance.StartListening<InventoryCell>(EventsNames.Game.AFTER_TAKE_ITEM, OnAfterTakeItem);
    }

    // VA 0xE402F0
    private void OnDisable()
    {
        if (_isQuitting)
        {
            return;
        }
        EventManager.Instance.StopListening<InventoryCell>(EventsNames.Game.AFTER_TAKE_ITEM, OnAfterTakeItem);
    }

    // VA 0xE40448
    private void OnAfterTakeItem(InventoryCell item)
    {
        if ((item.name == "Screwdriver" || item.name == "SlidePlate") && _countItem++ == 0)
        {
            Analytics.CustomEvent("Checkpoint", new Dictionary<string, object> { { "name", "FiveRoom" } });
        }
    }

    // VA 0xE4059C
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Player") && roomEnabled)
        {
            PlayerInTheRoom = true;
            StartCoroutine(roomStartWorks());
        }
    }

    // VA 0xE4062C (iterator <roomStartWorks>d__37, MoveNext VA 0xE41778)
    private IEnumerator roomStartWorks()
    {
        while (doorOnEnter.activeSelf && PlayerInTheRoom)
        {
            if (!СheckVisible(doorOnEnter) && !СheckVisible(enterPlace))
            {
                wallOnEnter.SetActive(true);
                doorOnEnter.SetActive(false);
                roomIsActive = true;
                roomOne.SetActive(false);
                coridorToSecondRoom.SetActive(true);
                StartCoroutine(ShowGraffityOne());
                Debug.Log("Завершил начальную куратину");
                yield break;
            }
            yield return null;
        }
    }

    // VA 0xE4068C
    private void OnTriggerExit(Collider collider)
    {
        if (collider.CompareTag("Player"))
        {
            PlayerInTheRoom = false;
        }
    }

    // VA 0xE40718 (iterator <StartShowCurrentGraffity>d__38, MoveNext VA 0xE41620)
    public IEnumerator StartShowCurrentGraffity()
    {
        Debug.Log("Начал показывать текущую граффити");
        while (!currentGraffity.activeSelf)
        {
            if (!СheckVisible(graffityPlace))
            {
                currentGraffity.gameObject.SetActive(true);
                StartCoroutine(CheckGraffityVisible());
                yield break;
            }
            yield return null;
        }
    }

    // VA 0xE407A0 (iterator <CheckGraffityVisible>d__39, MoveNext VA 0xE40C20)
    public IEnumerator CheckGraffityVisible()
    {
        while (currentGraffity.activeSelf)
        {
            if (СheckVisible(currentGraffity) && PlayerInTheRoom)
            {
                coridorDoor1.Unlock();
                coridorDoor2.Unlock();
                coridorDoor3.Unlock();
                coridorDoor4.Unlock();
                coridorDoor5.Unlock();
                coridorDoor6.Unlock();
                StartCoroutine(EnableTriggers());
                yield break;
            }
            yield return null;
        }
    }

    // VA 0xE40828 (iterator <ShowGraffityOne>d__40, MoveNext VA 0xE413B0)
    private IEnumerator ShowGraffityOne()
    {
        while (_countItem < 2)
        {
            yield return null;
        }
        currentGraffity = graffity1;
        StartCoroutine(StartShowCurrentGraffity());
    }

    // VA 0xE408B0 (iterator <DisableTriggers>d__41, MoveNext VA 0xE40D58)
    public IEnumerator DisableTriggers()
    {
        DeathCoridorTrigger.SetActive(false);
        DefeatCoridorTrigger.SetActive(false);
        RebirthCoridorTrigger.SetActive(false);
        MurderCoridorTrigger.SetActive(false);
        AttemptCoridorTrigger.SetActive(false);
        SalvationCoridorTrigger.SetActive(false);
        Debug.Log("Выключил триггеры");
        yield return null;
    }

    // VA 0xE40938 (iterator <EnableTriggers>d__42, MoveNext VA 0xE40ECC)
    public IEnumerator EnableTriggers()
    {
        DeathCoridorTrigger.SetActive(true);
        DefeatCoridorTrigger.SetActive(true);
        RebirthCoridorTrigger.SetActive(true);
        MurderCoridorTrigger.SetActive(true);
        AttemptCoridorTrigger.SetActive(true);
        SalvationCoridorTrigger.SetActive(true);
        Debug.Log("Включил триггеры");
        yield return null;
    }

    // VA 0xE409C0 (iterator <SnowNextGraffity>d__43, MoveNext VA 0xE4146C)
    public IEnumerator SnowNextGraffity(GameObject nextGraffity)
    {
        Debug.Log("Запустил показ следующей граффити");
        currentGraffity.gameObject.SetActive(false);
        while (СheckVisible(doorOnRightExit) || СheckVisible(doorHoleOnRightExit) || !PlayerInTheRoom)
        {
            yield return null;
        }
        Debug.Log("Запустил следующую картинку");
        currentGraffity = nextGraffity;
        StartCoroutine(ResetDoors());
        StartCoroutine(StartShowCurrentGraffity());
    }

    // VA 0xE40A54 (iterator <ResetRoomFive>d__44, MoveNext VA 0xE4119C; Coridor field 0x28 = enterPlace)
    public IEnumerator ResetRoomFive()
    {
        currentGraffity.gameObject.SetActive(false);
        currentGraffity = graffity1;
        doorOnEnter.GetComponent<Door>().ResetState();
        doorOnEnter.SetActive(true);
        wallOnEnter.SetActive(false);
        roomIsActive = false;
        doorOnRightExit = coridorDoor3.gameObject;
        doorHoleOnRightExit = RebirthCoridorTrigger.GetComponent<Coridor>().enterPlace;
        currentCoridor = "Death";
        StartCoroutine(ResetDoors());
        Debug.Log("Пятая комната завершила резет");
        yield return null;
    }

    // VA 0xE40ADC (iterator <ResetDoors>d__45, MoveNext VA 0xE41040)
    public IEnumerator ResetDoors()
    {
        coridorDoor1.ResetState();
        coridorDoor2.ResetState();
        coridorDoor3.ResetState();
        coridorDoor4.ResetState();
        coridorDoor5.ResetState();
        coridorDoor6.ResetState();
        Debug.Log("Сделал резет дверей");
        yield return null;
    }

    // VA 0xE40B64
    private bool СheckVisible(GameObject target)
    {
        return GameManager.Instance.Player.СheckVisible(target);
    }
}
