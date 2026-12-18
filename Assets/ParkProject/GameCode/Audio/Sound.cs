// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Field initialisers from Sound..ctor (VA 0xE131F0); attributes from the metadata.
using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "Sound", menuName = "Audio/Sound")]
public class Sound : ScriptableObject
{
    public string soundName;

    public AudioClip clip;

    public AudioMixerGroup output;

    [Range(0f, 1f)]
    public float volume = 1f;

    [Range(0.1f, 3f)]
    public float pitch = 1f;

    public bool loop;

    [Range(0f, 1f)]
    public float spatialBlend = 1f;

    [Range(0f, 5f)]
    public float preDelayTime;

    [Range(0f, 1f)]
    public float reverb = 1f;

    [Range(0f, 500f)]
    public float maxDistance = 500f;

    public AnimationCurve VolumeRolloff;
}
