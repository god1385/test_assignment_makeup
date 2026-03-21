using Core.Makeup.Enums;

namespace Core.Makeup.StateMachine
{
    public interface IMakeupStateMachine
    {
        MakeupStateType CurrentState { get; }
        void EnterState(MakeupStateType stateType);
    }
}
