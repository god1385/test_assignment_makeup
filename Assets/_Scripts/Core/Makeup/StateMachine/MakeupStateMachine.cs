using System.Collections.Generic;
using Core.Makeup.Enums;
using Core.Makeup.Models;

namespace Core.Makeup.StateMachine
{
    public class MakeupStateMachine : IMakeupStateMachine
    {
        private readonly MakeupRuntimeContext _context;
        private readonly Dictionary<MakeupStateType, IMakeupStateController> _states;
        private IMakeupStateController _currentState;

        public MakeupStateMachine(
            MakeupRuntimeContext context,
            IdleStateController idleStateController,
            PickToolStateController pickToolStateController,
            DragToFaceStateController dragToFaceStateController,
            ApplyToolStateController applyToolStateController,
            ReturnHandStateController returnHandStateController,
            ResetMakeupStateController resetMakeupStateController)
        {
            _context = context;
            _states = new Dictionary<MakeupStateType, IMakeupStateController>
            {
                { MakeupStateType.Idle, idleStateController },
                { MakeupStateType.PickTool, pickToolStateController },
                { MakeupStateType.DragToFace, dragToFaceStateController },
                { MakeupStateType.ApplyTool, applyToolStateController },
                { MakeupStateType.ReturnHand, returnHandStateController },
                { MakeupStateType.ResetMakeup, resetMakeupStateController }
            };

            _currentState = idleStateController;
            _context.CurrentState = MakeupStateType.Idle;
        }

        public MakeupStateType CurrentState => _context.CurrentState;

        public void EnterState(MakeupStateType stateType)
        {
            if (_currentState.StateType == stateType)
            {
                return;
            }

            _currentState.Exit();
            _currentState = _states[stateType];
            _context.CurrentState = stateType;
            _currentState.Enter();
        }
    }
}
