// Stage37.1 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/TriggerDoor.txt. "VA" = virtual address in libil2cpp.so.
using UnityEngine;

public class TriggerDoor : MonoBehaviour
{
    public Door door;

    // VA 0xE31488 (closure class <>c__DisplayClass1_0 captures this + enemy)
    private void OnTriggerStay(Collider other)
    {
        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null)
        {
            Vector3 forward = enemy.transform.forward;
            Vector3 direction = transform.position - enemy.Position;
            // UNCERTAIN: the binary normalises (dx, 0, dz); the exact source form of zeroing y is not recoverable.
            direction.y = 0f;
            // The comparison is done in double precision in the binary (float promoted, constant 0.9 double).
            if (Vector3.Dot(direction.normalized, forward.normalized) >= 0.9 && !door.IsOpen)
            {
                enemy.IsStopped = true;
                if (door.Locked)
                {
                    GameManager.Instance.Audio.Play("UseKey", enemy.gameObject, false);
                }
                door.Operate(enemy);
                // lambda <OnTriggerStay>b__0 (VA 0xE319C8): SetActiveEnemy(enemy, true) inlined as enemy.IsStopped = false
                this.Invoke(() => SetActiveEnemy(enemy, true), 0.5f);
            }
        }
    }

    // VA 0xE3186C
    private void SetActiveEnemy(Enemy enemy, bool isActive)
    {
        enemy.IsStopped = !isActive;
    }

    // VA 0xE3188C
    private void OnTriggerExit(Collider other)
    {
        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null && door.IsOpen)
        {
            if (door.Locked)
            {
                GameManager.Instance.Audio.Play("UseKey", enemy.gameObject, false);
            }
            door.Operate(enemy);
        }
    }
}
