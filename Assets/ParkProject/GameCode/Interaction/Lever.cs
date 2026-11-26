// Stage37.1 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/Lever.txt. "VA" = virtual address in libil2cpp.so.
using System;
using System.Collections;
using UnityEngine;

public class Lever : MonoBehaviour, IInteractiveItem, IInteractable
{
    private Quaternion _offPosition;

    private Quaternion _onPosition;

    private float _duration = 0.25f;

    private float _angle = 45f;

    private bool _canUse = true;

    public LeverType leverType;

    // add VA 0xE32D60 / remove VA 0xE32E10
    public event EventHandler<LeverEventArgs> TurnedOn;

    // add VA 0xE32EC0 / remove VA 0xE32F70
    public event EventHandler<LeverEventArgs> TurnedOff;

    // VA 0xE33020
    private void Awake()
    {
        _offPosition = transform.rotation;
        // Operand order verified by emulating the inlined quaternion product (tools/il2cpp_scripts/emu_quatmul.py).
        _onPosition = transform.rotation * Quaternion.Euler(Vector3.left * _angle);
    }

    // VA 0xE33188
    public void Operate()
    {
        if (_canUse)
        {
            Debug.Log("Нажал рычаг");
            TurnOn();
        }
    }

    // VA 0xE33210
    public void TurnOn()
    {
        StartCoroutine(TurnOnCoroutine());
        GameManager.Instance.Audio.Play("LeverDown", gameObject, false);
    }

    // VA 0xE332B4 (iterator <TurnOnCoroutine>d__15, MoveNext VA 0xE33728)
    private IEnumerator TurnOnCoroutine()
    {
        _canUse = false;
        float elapsed = 0f;
        while (elapsed < _duration)
        {
            transform.rotation = Quaternion.Slerp(_offPosition, _onPosition, elapsed / _duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.rotation = _onPosition;
        TurnedOn?.Invoke(this, new LeverEventArgs(leverType));
    }

    // VA 0xE3333C
    public void TurnOff()
    {
        StartCoroutine(TurnOffCoroutine());
        GameManager.Instance.Audio.Play("LeverUp", gameObject, false);
    }

    // VA 0xE33440
    public void SetOnPosition()
    {
        transform.rotation = _onPosition;
        GetComponent<BoxCollider>().enabled = false;
    }

    // VA 0xE333E0 (iterator <TurnOffCoroutine>d__18, MoveNext VA 0xE33510)
    private IEnumerator TurnOffCoroutine()
    {
        float elapsed = 0f;
        while (elapsed < _duration)
        {
            transform.rotation = Quaternion.Slerp(_onPosition, _offPosition, elapsed / _duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.rotation = _offPosition;
        _canUse = true;
        TurnedOff?.Invoke(this, new LeverEventArgs(leverType));
    }
}
