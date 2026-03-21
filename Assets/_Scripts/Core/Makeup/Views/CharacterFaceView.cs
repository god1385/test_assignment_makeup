using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Core.Makeup.Views
{
    public class CharacterFaceView : MonoBehaviour
    {
        [SerializeField] private List<GameObject> _acneObjects;
        [SerializeField] private Image _blushLayerImage;
        [SerializeField] private Image _lipstickLayerImage;
        [SerializeField] private Image _eyeshadowLayerImage;

        public void SetInitialFace()
        {
            SetAcneVisible(true);
            HideAllEffectLayers();
        }

        public void ApplyCream() => SetAcneVisible(false);

        public void ApplyBlushEffect(Sprite effectSprite)
        {
            _blushLayerImage.sprite = effectSprite;
            _blushLayerImage.enabled = true;
        }

        public void ApplyLipstickEffect(Sprite effectSprite)
        {
            _lipstickLayerImage.sprite = effectSprite;
            _lipstickLayerImage.enabled = true;
        }

        public void ApplyEyeshadowEffect(Sprite effectSprite)
        {
            _eyeshadowLayerImage.sprite = effectSprite;
            _eyeshadowLayerImage.enabled = true;
        }

        public void ResetMakeupLayers()
        {
            SetAcneVisible(true);
            _blushLayerImage.sprite = null;
            _lipstickLayerImage.sprite = null;
            _eyeshadowLayerImage.sprite = null;
            HideAllEffectLayers();
        }

        private void SetAcneVisible(bool visible)
        {
            foreach (GameObject acneObject in _acneObjects)
            {
                acneObject.SetActive(visible);
            }
        }

        private void HideAllEffectLayers()
        {
            _blushLayerImage.enabled = false;
            _lipstickLayerImage.enabled = false;
            _eyeshadowLayerImage.enabled = false;
        }
    }
}
