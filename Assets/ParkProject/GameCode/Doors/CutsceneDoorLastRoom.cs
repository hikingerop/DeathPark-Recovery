// Stage37.1 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/CutsceneDoorLastRoom.txt. "VA" = virtual address in libil2cpp.so.
using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

public class CutsceneDoorLastRoom : MonoBehaviour, IInteractiveItem, IInteractable, IDoorActions
{
    private PlayableDirector _director;

    public bool Locked;

    public GameObject timeline;

    public Camera cutCamera;

    private GameObject _roomLast;

    private GameObject _lastDoor;

    public GameObject lastScene;

    // VA 0xE2FC68
    private void Start()
    {
        _director = timeline.GetComponent<PlayableDirector>();
        _director.stopped += CutsceneStopped;
        Transform lastRoom = GameObject.FindGameObjectWithTag("LastRoom").transform;
        _roomLast = lastRoom.GetChild(0).gameObject;
        _lastDoor = lastRoom.GetChild(1).gameObject;
        _lastDoor.SetActive(false);
    }

    // VA 0xE2FDA8 (Locked is not checked in the binary)
    public void Operate()
    {
        GameManager.Instance.Player.SetActive(false);
        EventManager.Instance.SendEvent<bool>(EventsNames.Game.PARK_REALTIME_LIGHT, false);
        _director.Play();
        StartCoroutine(ShowRoom());
        RenderSettings.skybox.SetFloat("_Rotation", -90f);
    }

    // VA 0xE2FF98
    private void CutsceneStopped(PlayableDirector obj)
    {
        _lastDoor.SetActive(true);
        GameManager.Instance.Player.MoveToObject(cutCamera.gameObject);
        GameManager.Instance.Player.SetActive(true);
        cutCamera.enabled = false;
        lastScene.SetActive(false);
    }

    // VA 0xE3006C
    public void Unlock()
    {
        Locked = false;
    }

    // VA 0xE2FF38 (iterator <ShowRoom>d__11, MoveNext VA 0xE300A8)
    private IEnumerator ShowRoom()
    {
        yield return new WaitForSeconds(1f);
        _roomLast.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        cutCamera.clearFlags = CameraClearFlags.Skybox; // value 1 in the binary
    }
}
