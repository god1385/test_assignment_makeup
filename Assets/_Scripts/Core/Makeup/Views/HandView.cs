using DG.Tweening;
using System;
using System.Collections.Generic;
using Core.Makeup.Data;
using Core.Makeup.Enums;
using UnityEngine;
using UnityEngine.UI;

namespace Core.Makeup.Views
{
    public class HandView : MonoBehaviour
    {
        [SerializeField] private RectTransform _handRect;
        [SerializeField] private Image _heldToolImage;
        [SerializeField] private RectTransform _heldToolRect;
        [SerializeField] private Image _heldEyeshadowToolImage;
        [SerializeField] private RectTransform _heldEyeshadowToolRect;
        [SerializeField] private Vector2 _heldToolAnchoredPosition;
        [SerializeField] private Vector2 _heldEyeshadowToolAnchoredPosition;
        [SerializeField] private Vector2 _defaultAnchoredPosition;
        [SerializeField] private List<HandToolPose> _toolPoses;
        [SerializeField] private float _pickDuration = 0.22f;
        [SerializeField] private float _applyDuration = 0.18f;
        [SerializeField] private float _applySweepDuration = 0.09f;
        [SerializeField] private float _returnDuration = 0.22f;
        [SerializeField] private Ease _pickEase = Ease.OutQuad;
        [SerializeField] private Ease _applyEase = Ease.OutSine;
        [SerializeField] private Ease _returnEase = Ease.InOutSine;

        private Tween _activeTween;

        private void Awake() => _activeTween = DOTween.Sequence().Pause();

        public void SetDragPosition(Vector2 screenPoint) => _handRect.position = screenPoint;

        public void SetHeldToolSprite(MakeupToolType toolType, Sprite heldToolSprite)
        {
            bool isEyeshadow = toolType == MakeupToolType.Eyeshadow;
            _heldToolImage.enabled = !isEyeshadow && heldToolSprite;
            _heldEyeshadowToolImage.enabled = isEyeshadow && heldToolSprite;
            _heldToolRect.anchoredPosition = _heldToolAnchoredPosition;
            _heldEyeshadowToolRect.anchoredPosition = _heldEyeshadowToolAnchoredPosition;
            _heldToolImage.sprite = heldToolSprite;
            _heldEyeshadowToolImage.sprite = heldToolSprite;
        }

        public Tween MoveToPickPosition(MakeupToolType toolType, Action onComplete) => PlayTween(_handRect.DOAnchorPos(GetPose(toolType).PickAnchoredPosition, _pickDuration).SetEase(_pickEase).OnComplete(() => onComplete.Invoke()));

        public Tween MoveToApplyPosition(MakeupToolType toolType, Action onComplete)
        {
            HandToolPose pose = GetPose(toolType);
            if (toolType == MakeupToolType.Cream)
            {
                return PlayTween(_handRect.DOAnchorPos(pose.ApplyAnchoredPosition, _applyDuration).SetEase(_applyEase).OnComplete(() => onComplete.Invoke()));
            }

            Sequence sequence = DOTween.Sequence();
            sequence.Append(_handRect.DOAnchorPos(pose.ApplyAnchoredPosition, _applyDuration).SetEase(_applyEase));
            sequence.Append(_handRect.DOAnchorPos(pose.ApplySweepFrom, _applySweepDuration).SetEase(_applyEase));

            for (int passIndex = 0; passIndex < pose.SweepPasses; passIndex++)
            {
                Vector2 target = passIndex % 2 == 0 ? pose.ApplySweepTo : pose.ApplySweepFrom;
                sequence.Append(_handRect.DOAnchorPos(target, _applySweepDuration).SetEase(_applyEase));
            }

            sequence.OnComplete(() => onComplete.Invoke());
            return PlayTween(sequence);
        }

        public Tween MoveToDefault(Action onComplete) => PlayTween(_handRect.DOAnchorPos(_defaultAnchoredPosition, _returnDuration).SetEase(_returnEase).OnComplete(() => onComplete.Invoke()));

        public void KillActiveTween() => _activeTween.Kill();

        private Tween PlayTween(Tween tween)
        {
            KillActiveTween();
            _activeTween = tween;
            return _activeTween;
        }

        private HandToolPose GetPose(MakeupToolType toolType)
        {
            for (int index = 0; index < _toolPoses.Count; index++)
            {
                if (_toolPoses[index].ToolType == toolType)
                {
                    return _toolPoses[index];
                }
            }

            return _toolPoses[0];
        }
    }
}
