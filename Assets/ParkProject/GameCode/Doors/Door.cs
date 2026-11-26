// Stage37.1 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Method bodies are translations of the Ghidra decompilation in Reports/Stage371_GameCode/Door.txt.
// "VA" = virtual address in libil2cpp.so (file offset = VA - 0x4000).
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Door : MonoBehaviour, IInteractiveItem, IInteractable, IDoorActions
{
    private Vector3 _startRotation;

    private NavMeshObstacle _meshObstacle;

    public bool Locked;

    public DoorMaterial Material;

    public float RotationAngle
    {
        // VA 0xE301FC
        get;
        // VA 0xE30204
        set;
    }

    public bool CanUse
    {
        // VA 0xE3020C
        get;
        // VA 0xE30214
        set;
    }

    public bool IsOpen
    {
        // VA 0xE3021C: castclass of the current state to DoorBase, then virtual get_IsOpen.
        get { return ((DoorBase)StateMachine.CurrentState).IsOpen; }
    }

    public GameObject DoorUser
    {
        // VA 0xE302D0
        get;
        // VA 0xE302D8
        set;
    }

    public StateMachine<Door> StateMachine
    {
        // VA 0xE302E0
        get;
        // VA 0xE302E8
        set;
    }

    // VA 0xE302F0
    private void Start()
    {
        StateMachine = new StateMachine<Door>(this);
        StateMachine.ChangeState(DoorClosed.Instanse);
        CanUse = true;
        _startRotation = transform.eulerAngles;
        _meshObstacle = GetComponent<NavMeshObstacle>();
    }

    // VA 0xE30450
    public void Operate()
    {
        if (!Locked)
        {
            if (!CanUse)
            {
                return;
            }
            // PlayerManager.GetPlayer() (VA 0xE6DC50, "return _player;") is inlined in the native code.
            DoorUser = GameManager.Instance.Player.GetPlayer().gameObject;
            StateMachine.Update();
            StartCoroutine(SetCarve());
        }
        else
        {
            MessageManager.Instance.ShowMessageWithDuration("Game/DoorLock");
            GameManager.Instance.Audio.Play("DoorLocked", gameObject, false);
        }
    }

    // VA 0xE3065C
    public void Operate(Enemy enemy)
    {
        if (CanUse)
        {
            DoorUser = enemy.gameObject;
            StateMachine.Update();
            StartCoroutine(SetCarve());
        }
    }

    // VA 0xE306F4
    public void Unlock()
    {
        Locked = false;
    }

    // VA 0xE306FC
    public void PlayOpenSound()
    {
        switch (Material)
        {
            case DoorMaterial.Wood:
                GameManager.Instance.Audio.Play("DoorWoodOpen", gameObject, false);
                break;
            case DoorMaterial.Metal:
                GameManager.Instance.Audio.Play("DoorMetalOpen", gameObject, false);
                break;
        }
    }

    // VA 0xE307E8
    public void PlayCloseSound()
    {
        switch (Material)
        {
            case DoorMaterial.Wood:
                GameManager.Instance.Audio.Play("DoorWoodClose", gameObject, false);
                break;
            case DoorMaterial.Metal:
                GameManager.Instance.Audio.Play("DoorMetalClose", gameObject, false);
                break;
        }
    }

    // VA 0xE308D4
    public void ResetState()
    {
        transform.eulerAngles = _startRotation;
        StateMachine.ChangeState(DoorClosed.Instanse);
        CanUse = true;
    }

    // VA 0xE305FC (iterator <SetCarve>d__29, MoveNext VA 0xE30990)
    private IEnumerator SetCarve()
    {
        if (IsOpen)
        {
            yield return new WaitForSeconds(0.5f);
            _meshObstacle.carving = true;
        }
        else
        {
            _meshObstacle.carving = false;
        }
    }
}
