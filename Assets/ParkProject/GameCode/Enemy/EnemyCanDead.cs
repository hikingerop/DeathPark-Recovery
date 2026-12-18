// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/EnemyCanDead.txt (OnTriggerStay branch structure checked in the disassembly).
using System.Collections;
using UnityEngine;

public class EnemyCanDead : MonoBehaviour
{
    private bool _stopClown;

    private bool _screamClown;

    public ArenaLeverArm door1;

    public ArenaLeverArm door2;

    // .ctor VA 0xE42514: 1.5f
    public float stopTime = 1.5f;

    // VA 0xE421D4 (EnemyManager.GetEnemy() inlined: _enemy)
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Enemy")
        {
            GameManager.Instance.Enemy.GetEnemy().canDead = true;
            _stopClown = false;
            _screamClown = false;
        }
    }

    // VA 0xE42278
    private void OnTriggerStay(Collider other)
    {
        if (other.tag != "Enemy")
        {
            return;
        }
        if (door1.TurnedOn && door2.TurnedOn)
        {
            if (!_screamClown)
            {
                _screamClown = true;
                StartCoroutine(ScreamClown());
            }
        }
        else
        {
            _screamClown = false;
        }
        if (door1.TurnedOn && !_stopClown)
        {
            _stopClown = true;
            StartCoroutine(StopClown());
        }
    }

    // VA 0xE4236C (iterator <ScreamClown>d__9, MoveNext VA 0xE42528)
    private IEnumerator ScreamClown()
    {
        Enemy enemy = GameManager.Instance.Enemy.GetEnemy();
        yield return new WaitForSeconds(2f);
        while (_screamClown && !ProgressManager.Instance.PlayerInfo.KilledClown)
        {
            enemy.SetAgentActive(false);
            GameManager.Instance.Enemy.Scream();
            yield return new WaitForSeconds(3f);
            enemy.SetAgentActive(true);
            yield return new WaitForSeconds(8f);
        }
    }

    // VA 0xE423CC (iterator <StopClown>d__8, MoveNext VA 0xE42780)
    private IEnumerator StopClown()
    {
        Enemy enemy = GameManager.Instance.Enemy.GetEnemy();
        enemy.SetAgentActive(false);
        yield return new WaitForSeconds(stopTime);
        enemy.SetAgentActive(true);
    }

    // VA 0xE4242C
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Enemy")
        {
            GameManager.Instance.Enemy.GetEnemy().canDead = false;
        }
    }
}
