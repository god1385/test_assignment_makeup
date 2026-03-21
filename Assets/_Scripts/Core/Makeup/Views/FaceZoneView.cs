using UnityEngine;

namespace Core.Makeup.Views
{
    public class FaceZoneView : MonoBehaviour
    {
        [SerializeField] private RectTransform _faceZoneRect;

        public bool ContainsScreenPoint(Vector2 screenPoint, Camera uiCamera)
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(_faceZoneRect, screenPoint, uiCamera))
            {
                return true;
            }

            return RectTransformUtility.RectangleContainsScreenPoint(_faceZoneRect, screenPoint, null);
        }
    }
}
