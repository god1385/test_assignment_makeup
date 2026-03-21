using Core.Makeup.Enums;

namespace Core.Makeup.StateMachine
{
    public class DragToFaceStateController : IMakeupStateController
    {
        public MakeupStateType StateType => MakeupStateType.DragToFace;

        public void Enter() { }

        public void Exit() { }
    }
}
