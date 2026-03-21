using System;
using UnityEngine;

namespace Core.Makeup.Data
{
    [Serializable]
    public struct MakeupColorOption
    {
        public Sprite ColorSprite;
        public Sprite ToolSprite;
        public bool UseToolSprite;
        public Sprite AppliedEffect;
    }
}
