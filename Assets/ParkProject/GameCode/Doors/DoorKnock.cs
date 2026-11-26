// Stage37.1 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/DoorKnock.txt. "VA" = virtual address in libil2cpp.so.
using System.Collections;
using UnityEngine;

public class DoorKnock : MonoBehaviour
{
    private AudioSource _audio;

    public AudioClip[] knocks;

    public float minPauseKnock;

    public float maxPauseKnock;

    public float minPauseSession;

    public float maxPauseSession;

    public int minKnockCount;

    public int maxKnockCount;

    public int knockCount;

    private int knockNumberPrevious;

    private int knockNumber;

    private float pauseKnock;

    private float pauseSession;

    // VA 0xE15688
    private void Start()
    {
        if (!ProgressManager.Instance.PlayerInfo.SawClownInBedroom)
        {
            _audio = GetComponent<AudioSource>();
            StartCoroutine(SettingsKnocksSession());
        }
    }

    // VA 0xE15778 (iterator <SettingsKnocksSession>d__14, MoveNext VA 0xE15B44)
    private IEnumerator SettingsKnocksSession()
    {
        _audio.pitch = Random.Range(0.85f, 1f);
        knockCount = Random.Range(minKnockCount, maxKnockCount);
        pauseKnock = Random.Range(minPauseKnock, maxPauseKnock);
        pauseSession = Random.Range(minPauseSession, maxPauseSession);
        StartCoroutine(KnockSession(knockCount, pauseSession, pauseKnock));
        yield return null;
    }

    // VA 0xE15800 (iterator <KnockSession>d__15, MoveNext VA 0xE158BC)
    private IEnumerator KnockSession(int knockCount, float pauseSession, float pauseKnock)
    {
        if (!_audio.enabled)
        {
            yield break;
        }
        yield return new WaitForSeconds(1.5f);
        RenderSettings.skybox.SetFloat("_Rotation", 0f);
        int count = 0;
        while (count <= knockCount)
        {
            knockNumber = Random.Range(0, knocks.Length);
            _audio.volume = Random.Range(0.9f, 1f);
            _audio.PlayOneShot(knocks[knockNumber]);
            count++;
            yield return new WaitForSeconds(pauseKnock);
        }
        yield return new WaitForSeconds(pauseSession);
        StartCoroutine(SettingsKnocksSession());
    }
}
