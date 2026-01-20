using System;
using NaughtyAttributes;
using UnityEngine;

namespace TopCore.UI
{
    public class AdvancedGrid : MonoBehaviour
    {
        public RectOffset padding;
        public Vector2 cellSize;
        public Vector2 spacing;

        [Tooltip("После заполнения всех 3 коолонок далее айтемы будут выравниваться по стандарту (верх, низ)")]
        public int columnCount = 3;
        public int rowCount = 2;
        public RectTransform rectTransform => _rectTransform;
        private RectTransform _rectTransform;


        private void Awake()
        {
            _rectTransform = (RectTransform)transform;
        }

        public void UpdateContent()
        {
            if (_rectTransform == null)
            {
                _rectTransform =  (RectTransform)transform;
            }
            int itemCount = transform.childCount;
            //Debug.Log($"AdvancedGrid: UpdateContent itemCount = {itemCount}");
            for (int i = 0; i < itemCount; i++)
            {
                var position = GetNextPosition(i, itemCount);
                ((RectTransform)transform.GetChild(i)).anchoredPosition = position;
            }
            float itemWidth = cellSize.x + spacing.x;
            int realColumnsCount = itemCount / rowCount < columnCount ? columnCount : (int)Math.Ceiling((double)itemCount / rowCount);
            //Debug.Log($"UpdateContent: realColumnsCount = {realColumnsCount} itemCount = {itemCount} rowCount = {rowCount}");
            float containerWidth = padding.left + padding.right + itemWidth * realColumnsCount - spacing.x;
            rectTransform.SetWidth(containerWidth);
        }

        #region Private Methods

        private Vector2 GetNextPosition(int index, int itemCount)
        {
            float itemWidth = cellSize.x + spacing.x;
            float itemHeight = cellSize.y + spacing.y;
            float containerWidth = itemWidth * columnCount - spacing.x;
            int currentRowCount = itemCount <= columnCount ? itemCount / (columnCount + 1) + 1 : rowCount;

            int maxArrangedIndex = columnCount * rowCount;
            float x;
            float y;
            if (index < maxArrangedIndex)
            {
                int realIndexX = index < columnCount ? index : index - columnCount;
                x = GetPositionX(realIndexX);

                int realIndexY = index / columnCount;
                y = GetPositionY(realIndexY);
            }
            else
            {
                x = padding.left + index / 2 * itemWidth;
                int realIndexY = index % rowCount;
                y = GetPositionY(realIndexY);
            }

            return new Vector2(x, y);

            float GetPositionX(int indexX)
            {
                int columnsInRow = GetColumnsInRow();
                int realColumnCount = itemCount >= columnsInRow ? columnsInRow : itemCount;
                float fullWidth = itemWidth * realColumnCount - spacing.x;
                float leftPosition = padding.left + (containerWidth - fullWidth) / 2f;
                return leftPosition + indexX * itemWidth;
            }

            float GetPositionY(int indexY)
            {
                float fullheight = itemHeight * currentRowCount;// - spacing.y;
                float topPosition = fullheight / 2f - itemHeight / 2f; //   (containerHeight - fullheight) / 2f;
                return topPosition - indexY * itemHeight;
            }

            int GetColumnsInRow()
            {
                int rowIndex = index / columnCount;
                int maxIndexInRow = (rowIndex + 1) * columnCount;
                if (maxIndexInRow < itemCount)
                {
                    return columnCount;
                }

                return columnCount - (maxIndexInRow - itemCount);
            }
        }

        #endregion Private Methods

        #region Debug

#if UNITY_EDITOR

        [Button]
        public void Refresh()
        {
            UpdateContent();
        }

#endif

        #endregion Debug
    }
}