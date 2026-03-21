using System;
using Core.Makeup.Enums;
using UnityEngine;

namespace Core.Makeup.Data
{
    [Serializable]
    public struct HandToolPose
    {
        public MakeupToolType ToolType;
        public Vector2 PickAnchoredPosition;
        public Vector2 ApplyAnchoredPosition;
        public Vector2 ApplySweepFrom;
        public Vector2 ApplySweepTo;
        public int SweepPasses;
    }
}
