// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/ClownFootsteps.txt. EnemySettings virtual call slot 6 = StepsDistance.
using UnityEngine;

public class ClownFootsteps : MonoBehaviour
{
    [SerializeField]
    private AudioClip[] clipsConcrete;

    [SerializeField]
    private AudioClip[] clipsMud;

    [SerializeField]
    private AudioClip[] clipsMetal;

    [SerializeField]
    private AudioClip[] clipsWood;

    [SerializeField]
    private AudioClip[] clipsTrash;

    private AudioSource audioSource;

    // Not written by any recovered method (Step keeps the chosen clip in a local).
    private AudioClip clip;

    private Animator animator;

    public GameObject footstepsSource;

    public float pitch;

    // VA 0xE1CBD8
    private void Awake()
    {
        audioSource = footstepsSource.GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
    }

    // VA 0xE1CC64 (EnemyManager.GetEnemy() inlined: _enemy)
    public void Step()
    {
        RaycastHit hit;
        Physics.Raycast(footstepsSource.transform.position, -Vector3.up, out hit);
        if (hit.collider != null)
        {
            audioSource.maxDistance = GameManager.Instance.Enemy.GetEnemy().Settings.StepsDistance;
            AudioClip stepClip;
            if (hit.collider.gameObject.CompareTag("Concrete"))
            {
                stepClip = GetRandomClip(clipsConcrete);
                audioSource.pitch = pitch;
            }
            else if (hit.collider.gameObject.CompareTag("Mud"))
            {
                stepClip = GetRandomClip(clipsMud);
            }
            else if (hit.collider.gameObject.CompareTag("Metal"))
            {
                stepClip = GetRandomClip(clipsMetal);
            }
            else if (hit.collider.gameObject.CompareTag("Wood"))
            {
                stepClip = GetRandomClip(clipsWood);
            }
            else if (hit.collider.gameObject.CompareTag("Trash"))
            {
                stepClip = GetRandomClip(clipsTrash);
            }
            else
            {
                stepClip = GetRandomClip(clipsConcrete);
            }
            audioSource.PlayOneShot(stepClip);
        }
    }

    // VA 0xE1CFCC
    private AudioClip GetRandomClip(AudioClip[] clips)
    {
        return clips[Random.Range(0, clips.Length)];
    }
}
