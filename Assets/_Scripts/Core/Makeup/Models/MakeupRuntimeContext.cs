using Core.Makeup.Enums;
using UnityEngine;

namespace Core.Makeup.Models
{
    public class MakeupRuntimeContext
    {
        public MakeupToolType CurrentTool { get; set; }
        public MakeupStateType CurrentState { get; set; }
        public bool IsAcneRemoved { get; set; }
        public Sprite CurrentHeldToolSprite { get; set; }
        public Sprite CurrentBlushEffect { get; set; }
        public Sprite CurrentLipstickEffect { get; set; }
        public Sprite CurrentEyeshadowEffect { get; set; }

        public void Reset()
        {
            CurrentTool = MakeupToolType.None;
            CurrentState = MakeupStateType.Idle;
            IsAcneRemoved = false;
            CurrentHeldToolSprite = null;
            CurrentBlushEffect = null;
            CurrentLipstickEffect = null;
            CurrentEyeshadowEffect = null;
        }
    }
}
