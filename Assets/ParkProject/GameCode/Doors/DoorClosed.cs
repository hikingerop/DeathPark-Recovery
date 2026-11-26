// Stage37.1 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/DoorClosed.txt. "VA" = virtual address in libil2cpp.so.
using UnityEngine;

public class DoorClosed : DoorBase
{
    private float _rotationAngle = 90f;

    private static DoorClosed _instanse;

    public static DoorClosed Instanse
    {
        // VA 0xE303EC
        get
        {
            if (_instanse == null)
            {
                new DoorClosed();
            }
            return _instanse;
        }
    }

    public override bool IsOpen
    {
        // VA 0xE310A4
        get { return false; }
    }

    // VA 0xE31040
    private DoorClosed()
    {
        if (_instanse == null)
        {
            _instanse = this;
        }
    }

    // VA 0xE310AC (empty)
    public override void EnterState(Door door)
    {
    }

    // VA 0xE310B0 (empty)
    public override void ExitState(Door door)
    {
    }

    // VA 0xE310B4
    public override void UpdateState(Door door)
    {
        DefineRotationAngle(door);
        door.PlayOpenSound();
        door.StartCoroutine(Rotate(door));
        door.StateMachine.ChangeState(DoorOpened.Instanse);
        if (door.gameObject.GetComponent<OcclusionPortal>() != null)
        {
            door.gameObject.GetComponent<OcclusionPortal>().open = true;
        }
    }

    // VA 0xE311F0
    private void DefineRotationAngle(Door door)
    {
        Vector3 forward = door.transform.TransformDirection(Vector3.forward);
        Vector3 toDoor = door.transform.position - door.DoorUser.transform.position;
        // UNCERTAIN: only the comparison is in the binary ("0 <= dot" selects the negative angle);
        // whether the source used Vector3.Dot or an equivalent expression cannot be distinguished.
        door.RotationAngle = Vector3.Dot(forward, toDoor) >= 0f ? -_rotationAngle : _rotationAngle;
    }
}
