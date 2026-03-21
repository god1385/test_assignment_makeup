using Core.Makeup.Enums;
using Core.Makeup.Models;
using Core.Makeup.Views;

namespace Core.Makeup.StateMachine
{
    public class PickToolStateController : IMakeupStateController
    {
        private readonly HandView _handView;
        private readonly MakeupRuntimeContext _context;

        public PickToolStateController(HandView handView, MakeupRuntimeContext context)
        {
            _handView = handView;
            _context = context;
        }

        public MakeupStateType StateType => MakeupStateType.PickTool;
        public event System.Action Completed = delegate { };

        public void Enter() => _handView.MoveToPickPosition(_context.CurrentTool, () => Completed.Invoke());

        public void Exit() => _handView.KillActiveTween();
    }
}
