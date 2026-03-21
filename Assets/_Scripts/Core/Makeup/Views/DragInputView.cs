using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Core.Makeup.Views
{
    public class DragInputView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private Camera _uiCamera;

        public event Action<Vector2> DragStarted = delegate { };
        public event Action<Vector2> Dragged = delegate { };
        public event Action<Vector2> DragEnded = delegate { };

        public Camera UiCamera => _uiCamera;

        public void OnBeginDrag(PointerEventData eventData) => DragStarted.Invoke(eventData.position);

        public void OnDrag(PointerEventData eventData) => Dragged.Invoke(eventData.position);

        public void OnEndDrag(PointerEventData eventData) => DragEnded.Invoke(eventData.position);
    }
}
