using Core.Makeup.Enums;

namespace Core.Makeup.StateMachine
{
    public class ResetMakeupStateController : IMakeupStateController
    {
        public MakeupStateType StateType => MakeupStateType.ResetMakeup;

        public void Enter() { }

        public void Exit() { }
    }
}
