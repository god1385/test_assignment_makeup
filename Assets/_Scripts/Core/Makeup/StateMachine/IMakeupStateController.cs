using Core.Makeup.Enums;

namespace Core.Makeup.StateMachine
{
    public interface IMakeupStateController
    {
        MakeupStateType StateType { get; }
        void Enter();
        void Exit();
    }
}
