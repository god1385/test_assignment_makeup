using Core.Makeup.Enums;

namespace Core.Makeup.StateMachine
{
    public class IdleStateController : IMakeupStateController
    {
        public MakeupStateType StateType => MakeupStateType.Idle;

        public void Enter() { }

        public void Exit() { }
    }
}
