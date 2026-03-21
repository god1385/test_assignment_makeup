using System.Collections.Generic;
using Core.Makeup.Enums;
using Core.Makeup.Models;
using Core.Makeup.Views;
using Zenject;

namespace Core.Makeup.StateMachine
{
    public class MakeupFlowController : IInitializable, System.IDisposable
    {
        private readonly List<ToolView> _staticToolViews;
        private readonly DragInputView _dragInputView;
        private readonly FaceZoneView _faceZoneView;
        private readonly HandView _handView;
        private readonly CharacterFaceView _characterFaceView;
        private readonly MakeupBookController _bookController;
        private readonly PickToolStateController _pickToolStateController;
        private readonly ApplyToolStateController _applyToolStateController;
        private readonly ReturnHandStateController _returnHandStateController;
        private readonly MakeupRuntimeContext _context;
        private readonly IMakeupStateMachine _stateMachine;

        public MakeupFlowController(
            List<ToolView> staticToolViews,
            DragInputView dragInputView,
            FaceZoneView faceZoneView,
            HandView handView,
            CharacterFaceView characterFaceView,
            MakeupBookController bookController,
            PickToolStateController pickToolStateController,
            ApplyToolStateController applyToolStateController,
            ReturnHandStateController returnHandStateController,
            MakeupRuntimeContext context,
            IMakeupStateMachine stateMachine)
        {
            _staticToolViews = staticToolViews;
            _dragInputView = dragInputView;
            _faceZoneView = faceZoneView;
            _handView = handView;
            _characterFaceView = characterFaceView;
            _bookController = bookController;
            _pickToolStateController = pickToolStateController;
            _applyToolStateController = applyToolStateController;
            _returnHandStateController = returnHandStateController;
            _context = context;
            _stateMachine = stateMachine;
        }

        public void Initialize()
        {
            SubscribeToolEvents();
            _bookController.ToolPrepared += OnBookToolPrepared;
            _pickToolStateController.Completed += OnPickCompleted;
            _applyToolStateController.Completed += OnApplyCompleted;
            _returnHandStateController.Completed += OnReturnCompleted;
            _dragInputView.Dragged += OnDragged;
            _dragInputView.DragEnded += OnDragEnded;
            _stateMachine.EnterState(MakeupStateType.Idle);
        }

        public void Dispose()
        {
            UnsubscribeToolEvents();
            _bookController.ToolPrepared -= OnBookToolPrepared;
            _pickToolStateController.Completed -= OnPickCompleted;
            _applyToolStateController.Completed -= OnApplyCompleted;
            _returnHandStateController.Completed -= OnReturnCompleted;
            _dragInputView.Dragged -= OnDragged;
            _dragInputView.DragEnded -= OnDragEnded;
        }

        private void SubscribeToolEvents()
        {
            foreach (ToolView toolView in _staticToolViews)
            {
                toolView.Clicked += OnToolClicked;
            }
        }

        private void UnsubscribeToolEvents()
        {
            foreach (ToolView toolView in _staticToolViews)
            {
                toolView.Clicked -= OnToolClicked;
            }
        }

        private void OnBookToolPrepared(MakeupToolType toolType, UnityEngine.Sprite heldToolSprite)
        {
            _context.CurrentTool = toolType;
            _context.CurrentHeldToolSprite = heldToolSprite;
            _handView.SetHeldToolSprite(_context.CurrentTool, _context.CurrentHeldToolSprite);
            StartPickFlow();
        }

        private void OnToolClicked(ToolView toolView)
        {
            MakeupToolType toolType = toolView.ToolType;

            if (toolType == MakeupToolType.Sponge)
            {
                _stateMachine.EnterState(MakeupStateType.ResetMakeup);
                _context.Reset();
                _handView.SetHeldToolSprite(_context.CurrentTool, null);
                _characterFaceView.ResetMakeupLayers();
                _stateMachine.EnterState(MakeupStateType.ReturnHand);
                return;
            }

            _context.CurrentTool = toolType;
            _context.CurrentHeldToolSprite = toolView.HeldToolSprite;
            _handView.SetHeldToolSprite(_context.CurrentTool, _context.CurrentHeldToolSprite);
            StartPickFlow();
        }

        private void OnDragged(UnityEngine.Vector2 screenPoint)
        {
            if (_stateMachine.CurrentState != MakeupStateType.DragToFace)
            {
                return;
            }

            _handView.SetDragPosition(screenPoint);
        }

        private void OnDragEnded(UnityEngine.Vector2 screenPoint)
        {
            if (_stateMachine.CurrentState != MakeupStateType.DragToFace)
            {
                return;
            }

            if (_faceZoneView.ContainsScreenPoint(screenPoint, _dragInputView.UiCamera))
            {
                _stateMachine.EnterState(MakeupStateType.ApplyTool);
                return;
            }

            _stateMachine.EnterState(MakeupStateType.DragToFace);
        }

        private void OnPickCompleted() => _stateMachine.EnterState(MakeupStateType.DragToFace);

        private void OnApplyCompleted()
        {
            ApplyCurrentTool();
            _stateMachine.EnterState(MakeupStateType.ReturnHand);
        }

        private void OnReturnCompleted()
        {
            _handView.SetHeldToolSprite(_context.CurrentTool, null);
            _stateMachine.EnterState(MakeupStateType.Idle);
        }

        private void StartPickFlow() => _stateMachine.EnterState(MakeupStateType.PickTool);

        private void ApplyCurrentTool()
        {
            switch (_context.CurrentTool)
            {
                case MakeupToolType.Cream:
                    _context.IsAcneRemoved = true;
                    _characterFaceView.ApplyCream();
                    break;
                case MakeupToolType.Eyeshadow:
                    _characterFaceView.ApplyEyeshadowEffect(_context.CurrentEyeshadowEffect);
                    break;
                case MakeupToolType.Lipstick:
                    _characterFaceView.ApplyLipstickEffect(_context.CurrentLipstickEffect);
                    break;
                case MakeupToolType.Blush:
                    _characterFaceView.ApplyBlushEffect(_context.CurrentBlushEffect);
                    break;
            }
        }
    }
}
