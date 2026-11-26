// Stage37.1 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/RotateBox.txt. "VA" = virtual address in libil2cpp.so.
using System.Collections;
using UnityEngine;

public class RotateBox : MonoBehaviour, IInteractiveItem, IInteractable
{
    public float speed = 5f;

    private bool _opended;

    private bool _CanUse = true;

    // VA 0xE343DC
    public void Operate()
    {
        if (_CanUse && !_opended)
        {
            GameManager.Instance.Audio.Play("RotateBoxOpen", gameObject, false);
            StartCoroutine(Rotate(Vector3.up, -90f));
            _CanUse = false;
            _opended = true;
        }
        else if (_CanUse)
        {
            GameManager.Instance.Audio.Play("RotateBoxClose", gameObject, false);
            StartCoroutine(Rotate(Vector3.up, 90f));
            _CanUse = false;
            _opended = false;
        }
    }

    // VA 0xE34554 (iterator <Rotate>d__4, MoveNext VA 0xE34620)
    private IEnumerator Rotate(Vector3 axis, float angle)
    {
        Quaternion from = transform.rotation;
        Quaternion to = transform.rotation;
        // Operand order verified by emulating the inlined quaternion product (tools/il2cpp_scripts/emu_quatmul.py).
        to *= Quaternion.Euler(axis * angle);
        float elapsed = 0f;
        while (elapsed < speed)
        {
            transform.rotation = Quaternion.Slerp(from, to, elapsed / speed);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.rotation = to;
        _CanUse = true;
    }
}
