using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Core.Makeup.Views
{
    public class MakeupColorItemView : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private Image _image;

        private int _index;

        public event Action<int> Clicked = delegate { };

        public void Configure(int index, Sprite colorSprite)
        {
            _index = index;
            _image.sprite = colorSprite;
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);

        public void OnPointerClick(PointerEventData eventData) => Clicked.Invoke(_index);
    }
}
