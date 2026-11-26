// Stage37.1 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/SlideBox.txt. "VA" = virtual address in libil2cpp.so.
using System.Collections;
using UnityEngine;

public class SlideBox : MonoBehaviour, IInteractiveItem, IInteractable
{
    public float speed = 1.5f;

    public float distance = 0.45f;

    private bool _opended;

    private bool _CanUse = true;

    public float invert = 1f;

    // VA 0xE357A0
    public void Operate()
    {
        if (_CanUse && !_opended)
        {
            GameManager.Instance.Audio.Play("SlideBoxOpen", gameObject, false);
            StartCoroutine(MoveFromTo(transform, transform.localPosition, new Vector3(transform.localPosition.x - distance * invert, transform.localPosition.y, transform.localPosition.z), speed));
            _CanUse = false;
            _opended = true;
        }
        else if (_CanUse)
        {
            GameManager.Instance.Audio.Play("SlideBoxClose", gameObject, false);
            StartCoroutine(MoveFromTo(transform, transform.localPosition, new Vector3(transform.localPosition.x + distance * invert, transform.localPosition.y, transform.localPosition.z), speed));
            _CanUse = false;
            _opended = false;
        }
    }

    // VA 0xE35A28 (iterator <MoveFromTo>d__6, MoveNext VA 0xE35B30)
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
