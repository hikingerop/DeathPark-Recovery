// Stage37.1 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/DoorOpened.txt. "VA" = virtual address in libil2cpp.so.
public class DoorOpened : DoorBase
{
    private static DoorOpened _instanse;

    public static DoorOpened Instanse
    {
        // VA 0xE3130C
        get
        {
            if (_instanse == null)
            {
                new DoorOpened();
            }
            return _instanse;
        }
    }

    public override bool IsOpen
    {
        // VA 0xE313CC
        get { return true; }
    }

    // VA 0xE31370
    private DoorOpened()
    {
        if (_instanse == null)
        {
            _instanse = this;
        }
    }

    // VA 0xE313D4 (empty)
    public override void EnterState(Door door)
    {
    }

    // VA 0xE313D8 (empty)
    public override void ExitState(Door door)
    {
    }

    // VA 0xE313DC
    public override void UpdateState(Door door)
    {
        door.RotationAngle = -door.RotationAngle;
        door.PlayCloseSound();
        door.StartCoroutine(Rotate(door));
        door.StateMachine.ChangeState(DoorClosed.Instanse);
        door.StartCoroutine(CloseDoorOcclusion(door));
    }
}
