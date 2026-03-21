using System;
using Core.Makeup.Enums;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Core.Makeup.Views
{
    public class ToolView : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private MakeupToolType _toolType;
        [SerializeField] private Sprite _heldToolSprite;

        public MakeupToolType ToolType => _toolType;
        public Sprite HeldToolSprite => _heldToolSprite;

        public event Action<ToolView> Clicked = delegate { };

        public void OnPointerClick(PointerEventData eventData) => Clicked.Invoke(this);
    }
}
