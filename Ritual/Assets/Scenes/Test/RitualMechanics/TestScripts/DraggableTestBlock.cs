using UnityEngine;
using UnityEngine.EventSystems;

namespace Ritual.Tests
{
    public sealed class DraggableTestBlock : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private StackSearchTest owner;
        private RectTransform rect, board;
        private Vector2 offset;
        private bool dragging;
        public void Initialize(StackSearchTest search)
        {
            owner = search;
            rect = GetComponent<RectTransform>();
            board = rect.parent.GetComponent<RectTransform>();
        }
        public void OnBeginDrag(PointerEventData data)
        {
            if (owner.Blocked || data.button != PointerEventData.InputButton.Left)
            {
                return;
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(board, data.position, data.pressEventCamera, out var local);
            offset = rect.anchoredPosition - local;
            dragging = true;
            owner.BeginDrag(rect);
        }
        public void OnDrag(PointerEventData data)
        {
            if (!dragging || owner.Blocked || data.button != PointerEventData.InputButton.Left)
            {
                return;
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(board, data.position, data.pressEventCamera, out var local);
            var position = local + offset;
            Rect bounds = StackSearchTest.RotatedBounds(rect);
            position.x = Mathf.Clamp(position.x, -bounds.xMin, board.rect.width - bounds.xMax);
            position.y = Mathf.Clamp(position.y, -board.rect.height - bounds.yMin, -bounds.yMax);
            rect.anchoredPosition = position;
            owner.MoveDraggedPart(rect);
        }
        public void OnEndDrag(PointerEventData data)
        {
            if (!dragging)
            {
                return;
            }

            dragging = false;
            owner.EndDrag(rect);
        }

        private void OnDisable()
        {
            if (!dragging)
            {
                return;
            }

            dragging = false;
            owner.EndDrag(rect);
        }
    }
}
