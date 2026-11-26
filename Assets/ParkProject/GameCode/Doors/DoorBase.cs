// Stage37.1 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/DoorBase.txt. "VA" = virtual address in libil2cpp.so.
using System.Collections;
using UnityEngine;

public abstract class DoorBase : State<Door>
{
    private float _duration = 0.5f;

    public abstract bool IsOpen { get; }

    // VA 0xE30AA4 (iterator <Rotate>d__3, MoveNext VA 0xE30DA0)
    protected IEnumerator Rotate(Door door)
    {
        door.CanUse = false;
        Quaternion from = door.transform.rotation;
        // Operand order (rotation * euler) checked by emulating the inlined quaternion product (tools/il2cpp_scripts/emu_quatmul.py).
        Quaternion to = door.transform.rotation * Quaternion.Euler(Vector3.up * door.RotationAngle);
        float counter = 0f;
        while (counter < _duration)
        {
            counter += Time.deltaTime;
            door.transform.rotation = Quaternion.Slerp(from, to, counter / _duration);
            yield return null;
        }
        door.CanUse = true;
    }

    // VA 0xE30B38 (iterator <CloseDoorOcclusion>d__4, MoveNext VA 0xE30C14)
    protected IEnumerator CloseDoorOcclusion(Door door)
    {
        yield return new WaitForSecondsRealtime(0.5f);
        if (door.gameObject.GetComponent<OcclusionPortal>() != null)
        {
            door.gameObject.GetComponent<OcclusionPortal>().open = false;
        }
    }

    // VA 0xE30BC0: field initialiser _duration = 0.5f, then State<Door>..ctor
    protected DoorBase()
    {
    }
}
