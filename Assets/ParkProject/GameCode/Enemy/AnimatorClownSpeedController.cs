// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/AnimatorClownSpeedController.txt.
using UnityEngine;

public class AnimatorClownSpeedController : MonoBehaviour
{
    private Enemy _enemy;

    private Animator _animator;

    public float horizontalSpeed;

    public float animatorSpeed;

    public float deltaAnimatorMax;

    public float deltaSpeedMax;

    public float animatorSpeedMin;

    // VA 0xE11ED4
    private void Start()
    {
        _enemy = GetComponent<Enemy>();
        _animator = GetComponent<Animator>();
    }

    // VA 0xE11F60
    private void Update()
    {
        horizontalSpeed = _enemy.horizontalSpeed;
        _animator.speed = 1f;
        if (horizontalSpeed < 0.3f || horizontalSpeed > 2f)
        {
            return;
        }
        _animator.speed = animatorSpeedMin + deltaAnimatorMax * (horizontalSpeed - animatorSpeedMin) / deltaSpeedMax;
        animatorSpeed = _animator.speed;
    }
}
