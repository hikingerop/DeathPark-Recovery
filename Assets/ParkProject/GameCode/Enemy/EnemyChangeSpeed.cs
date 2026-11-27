// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/EnemyChangeSpeed.txt.
using UnityEngine;

public class EnemyChangeSpeed : MonoBehaviour
{
    public float newSpeed;

    // VA 0xE1F6CC (EnemyManager.GetEnemy() inlined: _enemy)
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Enemy")
        {
            GameManager.Instance.Enemy.GetEnemy().SetSpeed(newSpeed);
        }
    }
}
