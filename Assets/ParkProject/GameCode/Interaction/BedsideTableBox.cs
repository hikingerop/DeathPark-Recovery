// Stage37.1 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/BedsideTableBox.txt. "VA" = virtual address in libil2cpp.so.
using System.Collections;
using UnityEngine;

public class BedsideTableBox : MonoBehaviour, IInteractiveItem, IInteractable
{
    private float speed = 1f;

    private bool _opended;

    private bool _CanUse = true;

    // VA 0xE2E4AC
    public void Operate()
    {
        if (_CanUse && !_opended)
        {
            GameManager.Instance.Audio.Play("BoxTableOpen", gameObject, false);
            StartCoroutine(MoveFromTo(transform, transform.localPosition, new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z - 0.3f), speed));
            _CanUse = false;
            _opended = true;
        }
        else if (_CanUse)
        {
            GameManager.Instance.Audio.Play("BoxTableClose", gameObject, false);
            StartCoroutine(MoveFromTo(transform, transform.localPosition, new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z + 0.3f), speed));
            _CanUse = false;
            _opended = false;
        }
    }

    // VA 0xE2E714 (iterator <MoveFromTo>d__4, MoveNext VA 0xE2E810)
    private IEnumerator MoveFromTo(Transform objectToMove, Vector3 a, Vector3 b, float speed)
    {
        float step = speed / (a - b).magnitude * Time.fixedDeltaTime;
        float t = 0f;
        while (t <= 1f)
        {
            t += step;
            objectToMove.localPosition = Vector3.Lerp(a, b, t);
            yield return new WaitForFixedUpdate();
        }
        objectToMove.localPosition = b;
        _CanUse = true;
    }
}
