// Stage37.1 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/CutsceneDoor.txt. "VA" = virtual address in libil2cpp.so.
using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

public class CutsceneDoor : MonoBehaviour, IInteractiveItem, IInteractable, IDoorActions
{
    public bool Locked;

    public PlayableDirector director;

    public Camera cutCamera;

    public GameObject room;

    public GameObject barier;

    // VA 0xE2F1C0
    private void Awake()
    {
        director.stopped += CutsceneStopped;
        StartCoroutine(CheckLocked());
    }

    // VA 0xE2F268 (iterator <CheckLocked>d__6, MoveNext VA 0xE2FA2C)
    private IEnumerator CheckLocked()
    {
        yield return new WaitForSeconds(1f);
        if (!Locked)
        {
            room.SetActive(false);
            barier.SetActive(true);
        }
    }

    // VA 0xE2F2F0
    public void Operate()
    {
        if (!Locked)
        {
            GameManager.Instance.Level.StartLevelAsync();
            GameManager.Instance.Player.SetActive(false);
            EventManager.Instance.SendEvent<bool>(EventsNames.Game.PARK_REALTIME_LIGHT, true);
            EventManager.Instance.SendEvent(EventsNames.Game.TURN_ON_GOLD);
            EventManager.Instance.SendEvent(EventsNames.Game.ACTIVATE_GOLD);
            if (GetComponent<OcclusionPortal>() != null)
            {
                GetComponent<OcclusionPortal>().open = true;
            }
            director.Play();
            StartCoroutine(PlayExitSound());
        }
        else
        {
            MessageManager.Instance.ShowMessageWithDuration("Game/DoorLock");
            GameManager.Instance.Audio.Play("DoorLocked", gameObject, false);
        }
    }

    // VA 0xE2F6E0
    private void CutsceneStopped(PlayableDirector obj)
    {
        GameManager.Instance.Player.MoveToObject(cutCamera.gameObject);
        GameManager.Instance.Player.SetActive(true);
        cutCamera.enabled = false;
        room.SetActive(false);
        barier.SetActive(true);
        if (!SettingsManager.Instance.RateUsNever && ProgressManager.Instance.PlayerInfo.TrainingMode)
        {
            EventManager.Instance.SendEvent(EventsNames.UI.SHOW_RATE_US);
        }
        if (ProgressManager.Instance.PlayerInfo.TrainingMode)
        {
            GameManager.Instance.Target.Done("TargetEscapeRoom");
        }
    }

    // VA 0xE2F9F0
    public void Unlock()
    {
        Locked = false;
    }

    // VA 0xE2F688 (iterator <PlayExitSound>d__10, MoveNext VA 0xE2FB44; does not capture this)
    private IEnumerator PlayExitSound()
    {
        yield return new WaitForSeconds(1f);
        GameManager.Instance.HitSound.Play("ExitRoom");
    }
}
