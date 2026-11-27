// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/LabyrinthChase.txt.
using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

public class LabyrinthChase : MonoBehaviour
{
    private Enemy _enemy;

    public PlayableDirector director;

    public CameraShake cameraShake;

    // VA 0xE1E358
    private void Start()
    {
        director.stopped += CutsceneStopped;
    }

    // VA 0xE1E3E8
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag != "Player")
        {
            return;
        }
        if (SettingsManager.Instance.Difficulty == DifficultyType.Ghost)
        {
            return;
        }
        GameManager.Instance.Player.SetActiveOnlyCamera(false);
        _enemy = GameManager.Instance.Enemy.CreateForCutscene(EnemyStartPoint.Labyrinth, LocationType.Default);
        director.Play();
        StartCoroutine(ClownScream());
        GameManager.Instance.HitSound.Play("ScreamerHitStress");
    }

    // VA 0xE1E580 (iterator <ClownScream>d__6, MoveNext VA 0xE1E6EC)
    private IEnumerator ClownScream()
    {
        yield return new WaitForSeconds(2.1f);
        GameManager.Instance.Enemy.Scream();
        yield return new WaitForSeconds(1f);
        cameraShake.ShakeCamera(0.07f, 1.4f);
        yield return new WaitForSeconds(1.8f);
        _enemy.StateMachine.ChangeState(LabyrinthEnemyState.Instanse);
        if (GameManager.Instance.Enemy.Off())
        {
            EventManager.Instance.SendEvent(EventsNames.Game.CHANGE_ACTIVE_ENEMY, false);
        }
    }

    // VA 0xE1E5E0
    private void CutsceneStopped(PlayableDirector obj)
    {
        GameManager.Instance.Player.RotateOnClown(_enemy, 0f);
        GameManager.Instance.Player.SetActiveOnlyCamera(true);
        GameManager.Instance.Music.Play("Chase", false);
        gameObject.SetActive(false);
    }
}
