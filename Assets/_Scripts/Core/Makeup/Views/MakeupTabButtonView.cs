using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Core.Makeup.Views
{
    public class MakeupTabButtonView : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private RectTransform _rectTransform;
        [SerializeField] private Image _image;
        [SerializeField] private float _selectedYOffset = 12f;

        private float _defaultY;
        private int _index;

        public event Action<int> Clicked = delegate { };

        public void Configure(int index, Sprite defaultSprite, Sprite selectedSprite, float selectedYOffset)
        {
            _index = index;
            _selectedYOffset = selectedYOffset;
            _defaultY = _rectTransform.anchoredPosition.y;
            SetVisual(false, defaultSprite, selectedSprite);
        }

        public void SetVisual(bool selected, Sprite defaultSprite, Sprite selectedSprite)
        {
            Vector2 anchoredPosition = _rectTransform.anchoredPosition;
            anchoredPosition.y = selected ? _defaultY + _selectedYOffset : _defaultY;
            _rectTransform.anchoredPosition = anchoredPosition;
            _image.sprite = selected ? selectedSprite : defaultSprite;
        }

        public void OnPointerClick(PointerEventData eventData) => Clicked.Invoke(_index);
    }
}
