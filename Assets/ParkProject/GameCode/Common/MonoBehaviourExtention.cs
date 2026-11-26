// Stage37.1 game code recovery (RECOVERED helper from libil2cpp.so + metadata, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/MonoBehaviourExtention.txt. "VA" = virtual address in libil2cpp.so.
using System;
using System.Collections;
using UnityEngine;

public static class MonoBehaviourExtention
{
    // VA 0xE47B30
    public static Coroutine Invoke(this MonoBehaviour monoBehaviour, Action action, float time = 0f)
    {
        return monoBehaviour.StartCoroutine(InvokeImpl(action, time));
    }

    // VA 0xE47B5C (iterator <InvokeImpl>d__1, MoveNext VA 0xE47BF8)
    private static IEnumerator InvokeImpl(Action action, float time)
    {
        yield return new WaitForSeconds(time);
        action();
    }
}
