using Core.Makeup.Enums;
using Core.Makeup.Views;

namespace Core.Makeup.StateMachine
{
    public class ReturnHandStateController : IMakeupStateController
    {
        private readonly HandView _handView;

        public ReturnHandStateController(HandView handView) => _handView = handView;

        public MakeupStateType StateType => MakeupStateType.ReturnHand;
        public event System.Action Completed = delegate { };

        public void Enter() => _handView.MoveToDefault(() => Completed.Invoke());

        public void Exit() => _handView.KillActiveTween();
    }
}
