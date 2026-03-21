using System;
using System.Collections.Generic;
using Core.Makeup.Enums;
using UnityEngine;

namespace Core.Makeup.Data
{
    [Serializable]
    public struct MakeupTabConfig
    {
        public MakeupToolType ToolType;
        public Sprite DefaultTabSprite;
        public Sprite SelectedTabSprite;
        public float SelectedYOffset;
        public Sprite ToolBaseSprite;
        public List<MakeupColorOption> Colors;
    }
}
