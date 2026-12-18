// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/AudioManager.txt. "VA" = virtual address in libil2cpp.so.
// Delegate targets of OnEnable/OnDisable read from the method references in the disassembly.
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "AudioManager", menuName = "Managers/Audio manager")]
public class AudioManager : ScriptableObject
{
    private bool _isQuitting;

    public Sound[] sounds;

    private GameObject Player
    {
        // VA 0xE5D9DC (PlayerManager.GetPlayer() inlined: _player; "?." = raw null check)
        get { return GameManager.Instance.Player.GetPlayer()?.gameObject; }
    }

    // VA 0xE5A524 (closure <>c__DisplayClass4_0, lambda b__0 VA 0xE5EFD8: x => x.name == name)
    public void Play(string name, GameObject sourceObject, bool ignoreListenerPause = false)
    {
        if (sourceObject == null)
        {
            Debug.Log("Отсутствует объект для применения звука");
            return;
        }
        Sound sound = sounds.FirstOrDefault(x => x.name == name);
        if (sound == null)
        {
            Debug.Log("Sound: " + name + " не найден!");
            return;
        }
        AudioSource source = sourceObject.GetComponent<AudioSource>();
        if (source == null)
        {
            source = sourceObject.AddComponent<AudioSource>();
        }
        source.clip = sound.clip;
        source.volume = sound.volume;
        source.pitch = sound.pitch;
        source.loop = sound.loop;
        source.spatialBlend = sound.spatialBlend;
        source.reverbZoneMix = sound.reverb;
        source.maxDistance = sound.maxDistance;
        source.playOnAwake = false;
        source.ignoreListenerPause = ignoreListenerPause;
        if (sound.VolumeRolloff.length > 0)
        {
            source.rolloffMode = AudioRolloffMode.Custom;
            source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, sound.VolumeRolloff);
        }
        if (sound.output != null)
        {
            source.outputAudioMixerGroup = sound.output;
        }
        source.PlayDelayed(sound.preDelayTime);
    }

    // VA 0xE5DA50
    public void StopPlaying(GameObject sourceObject)
    {
        if (sourceObject == null)
        {
            Debug.Log("Отсутствует объект для применения звука");
            return;
        }
        sourceObject.GetComponent<AudioSource>().Stop();
    }

    // VA 0xE5DB48
    private void OnApplicationQuit()
    {
        _isQuitting = true;
    }

    // VA 0xE5DB54
    private void OnEnable()
    {
        Debug.Log("AudioManager подписка на события");
        EventManager.Instance.StartListening(EventsNames.Player.TENT_ATTACK, OnTentAttack);
        EventManager.Instance.StartListening(EventsNames.Player.SIT_DOWN, OnPlayerSitDown);
        EventManager.Instance.StartListening(EventsNames.Player.STAND_UP, OnPlayerStandUp);
        EventManager.Instance.StartListening(EventsNames.Player.HIDING, OnPlayerHiding);
        EventManager.Instance.StartListening(EventsNames.Player.UNHIDING, OnPlayerUnhiding);
        EventManager.Instance.StartListening(EventsNames.Player.FLASHLIGHT_ON, ChangeFlashlight);
        EventManager.Instance.StartListening(EventsNames.Player.FLASHLIGHT_OFF, ChangeFlashlight);
        EventManager.Instance.StartListening<InventoryCell>(EventsNames.Player.TAKE_ITEM, OnPlayerTakeItem);
        EventManager.Instance.StartListening<HiddenObject>(EventsNames.Player.TAKE_HIDDEN_ITEM, OnPlayerTakeHiddenItem);
        EventManager.Instance.StartListening<int>(EventsNames.Player.TAKE_GOLD, OnPlayerTakeGold);
        EventManager.Instance.StartListening(EventsNames.Player.TAKE_FIREWORK, OnPlayerTakeFirework);
        EventManager.Instance.StartListening<string>(EventsNames.Game.HIT, OnHit);
    }

    // VA 0xE5E39C
    private void OnDisable()
    {
        if (_isQuitting)
        {
            return;
        }
        Debug.Log("AudioManager отписка от событий");
        EventManager.Instance.StopListening(EventsNames.Player.TENT_ATTACK, OnTentAttack);
        EventManager.Instance.StopListening(EventsNames.Player.SIT_DOWN, OnPlayerSitDown);
        EventManager.Instance.StopListening(EventsNames.Player.STAND_UP, OnPlayerStandUp);
        EventManager.Instance.StopListening(EventsNames.Player.HIDING, OnPlayerHiding);
        EventManager.Instance.StopListening(EventsNames.Player.UNHIDING, OnPlayerUnhiding);
        EventManager.Instance.StopListening(EventsNames.Player.FLASHLIGHT_ON, ChangeFlashlight);
        EventManager.Instance.StopListening(EventsNames.Player.FLASHLIGHT_OFF, ChangeFlashlight);
        EventManager.Instance.StopListening<InventoryCell>(EventsNames.Player.TAKE_ITEM, OnPlayerTakeItem);
        EventManager.Instance.StopListening<HiddenObject>(EventsNames.Player.TAKE_HIDDEN_ITEM, OnPlayerTakeHiddenItem);
        EventManager.Instance.StopListening<int>(EventsNames.Player.TAKE_GOLD, OnPlayerTakeGold);
        EventManager.Instance.StopListening(EventsNames.Player.TAKE_FIREWORK, OnPlayerTakeFirework);
        EventManager.Instance.StopListening<string>(EventsNames.Game.HIT, OnHit);
    }

    // VA 0xE5EC04
    private void OnTentAttack()
    {
        Play("Pain", Player, false);
    }

    // VA 0xE5EC58
    private void OnHit(string soundName)
    {
        Play(soundName, Player.transform.Find("Hits").gameObject, false);
    }

    // VA 0xE5ECDC
    private void OnPlayerSitDown()
    {
        Play("Sit", Player, false);
    }

    // VA 0xE5ED30
    private void OnPlayerStandUp()
    {
        Play("Stand", Player, false);
    }

    // VA 0xE5ED84
    private void OnPlayerHiding()
    {
        Play("Hide", Player, false);
    }

    // VA 0xE5EDD8
    private void OnPlayerUnhiding()
    {
        Play("Unhide", Player, false);
    }

    // VA 0xE5EE2C
    private void ChangeFlashlight()
    {
        Play("Flashlight", Player, false);
    }

    // VA 0xE5EE80
    private void OnPlayerTakeItem(InventoryCell item)
    {
        Play("Take", Player, true);
    }

    // VA 0xE5EED4
    private void OnPlayerTakeHiddenItem(HiddenObject item)
    {
        Play("Take", Player, true);
    }

    // VA 0xE5EF28
    private void OnPlayerTakeGold(int coins)
    {
        Play("Gold", Player, true);
    }

    // VA 0xE5EF7C
    private void OnPlayerTakeFirework()
    {
        Play("Firework", Player, true);
    }
}
