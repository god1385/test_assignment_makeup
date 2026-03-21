using System.Collections.Generic;
using Core.Makeup.Enums;
using UnityEngine;
using UnityEngine.UI;

namespace Core.Makeup.Views
{
    public class MakeupBookView : MonoBehaviour
    {
        [SerializeField] private List<MakeupTabButtonView> _tabButtons;
        [SerializeField] private List<MakeupColorItemView> _colorItems;
        [SerializeField] private GameObject _blushToolObject;
        [SerializeField] private Image _blushToolImage;
        [SerializeField] private GameObject _eyeshadowToolObject;
        [SerializeField] private Image _eyeshadowToolImage;
        [SerializeField] private GameObject _lipstickToolObject;
        [SerializeField] private Image _lipstickToolImage;

        public List<MakeupTabButtonView> TabButtons => _tabButtons;
        public List<MakeupColorItemView> ColorItems => _colorItems;

        public void SetRightToolVisual(MakeupToolType toolType, Sprite sprite)
        {
            _blushToolObject.SetActive(toolType == MakeupToolType.Blush);
            _eyeshadowToolObject.SetActive(toolType == MakeupToolType.Eyeshadow);
            _lipstickToolObject.SetActive(toolType == MakeupToolType.Lipstick);

            switch (toolType)
            {
                case MakeupToolType.Blush:
                    _blushToolImage.sprite = sprite;
                    break;
                case MakeupToolType.Eyeshadow:
                    _eyeshadowToolImage.sprite = sprite;
                    break;
                case MakeupToolType.Lipstick:
                    _lipstickToolImage.sprite = sprite;
                    break;
            }
        }
    }
}
