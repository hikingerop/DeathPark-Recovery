// Stage37.1 game code recovery (RECOVERED from libil2cpp.so + metadata, Assembly-CSharp).
// Translated from the fully shared generic instance StateMachine<__Il2CppFullySharedGenericType>.
// Virtual calls in the native code: vtable slot 4 = EnterState, 5 = UpdateState, 6 = ExitState.
public class StateMachine<T>
{
    public State<T> CurrentState
    {
        // VA 0x1060D78
        get;
        // VA 0x1060D9C
        private set;
    }

    public T Owner;

    // VA 0x1060DE4
    public StateMachine(T owner)
    {
        Owner = owner;
        CurrentState = null;
    }

    // VA 0x1060EF4
    public void ChangeState(State<T> newState)
    {
        if (CurrentState != null)
        {
            CurrentState.ExitState(Owner);
        }
        CurrentState = newState;
        CurrentState.EnterState(Owner);
    }

    // VA 0x1061108
    public void Update()
    {
        if (CurrentState != null)
        {
            CurrentState.UpdateState(Owner);
        }
    }
}
