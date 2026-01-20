using System;
using UnityEngine;

namespace StandaloneHumster
{
    public class UISizeRestrict : MonoBehaviour
    {
        public Vector2 maxSize = new Vector2(980, 0);
         
        private RectTransform _rectTransform;

        private void Awake()
        {
            _rectTransform = (RectTransform)transform;
        }

        private void OnEnable()
        {
            RestrictSize();
        }

        private void RestrictSize()
        {
            var rect = _rectTransform.rect;
            if (maxSize.x > 0 && rect.width > maxSize.x)
            { 
                _rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, maxSize.x);
            }

            if (maxSize.y > 0 && rect.height > maxSize.y)
            {
                _rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, maxSize.y);
            }
        }
    }
}