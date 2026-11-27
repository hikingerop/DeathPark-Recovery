// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/TransformExtention.txt.
using UnityEngine;

public static class TransformExtention
{
    // VA 0xE47CF8
    public static void SetEulerAngles(this Transform transform, float x, float y, float z)
    {
        transform.eulerAngles = new Vector3(x, y, z);
    }

    // VA 0xE47D0C
    public static void SetY(this Transform transform, float y)
    {
        transform.position = new Vector3(transform.position.x, y, transform.position.z);
    }
}
