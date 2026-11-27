// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/EnemyEars.txt.
using System.Collections;
using UnityEngine;

public class EnemyEars : MonoBehaviour
{
    private Enemy _enemy;

    private Coroutine _coroutine;

    private bool _isHearing;

    // VA 0xE1F77C
    private void Start()
    {
        _enemy = GetComponent<Enemy>();
    }

    // VA 0xE1F7DC (raw null check of _coroutine)
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.tag == "PlayerSound")
        {
            if (_coroutine != null)
            {
                StopCoroutine(_coroutine);
            }
            _coroutine = StartCoroutine(HearsTime());
        }
    }

    // VA 0xE1F874 (iterator <HearsTime>d__5, MoveNext VA 0xE1F910)
    private IEnumerator HearsTime()
    {
        _isHearing = true;
        yield return new WaitForSeconds(1f);
        _isHearing = false;
    }

    // VA 0xE1F8FC
    public bool HearsPlayer()
    {
        return _isHearing;
    }
}
