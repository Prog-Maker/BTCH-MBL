using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

namespace TopCore
{
    /// <summary>
    ///     AsyncPooler v.1.0.0 | 19.01.2024
    ///     Базовый класс для хранения параметров UI анимаций, а также непосредственно анимаций
    /// </summary>
    public abstract class RectAnimator : ScriptableObject
    {
        #region Inner Classes

        public class AnimatorData
        {
            public RectTransform rectTransform;
            public Action onShow;
            public Action onHide;

            public Vector3 originPosition;
            public Vector3 originScale;
            public Vector3 originRotation;
            public CanvasGroup canvasGroup;
            public Sequence sequence;
            public AnimatorData(RectTransform aRectTransform)
            {
                rectTransform = aRectTransform;
            }
        }

        #endregion Inner Classes

        protected bool isVisible;
        protected List<AnimatorData> animatorData = new();

        public virtual void Prepare(RectTransform aRectTransform)
        {
            animatorData.RemoveAll(d => d.rectTransform == null);
            animatorData.Add(new AnimatorData(aRectTransform));

            GetData(aRectTransform).originPosition = aRectTransform.localPosition;
            GetData(aRectTransform).originScale = aRectTransform.localScale;
            GetData(aRectTransform).originRotation = aRectTransform.localEulerAngles;
            GetData(aRectTransform).canvasGroup = aRectTransform.GetComponent<CanvasGroup>();
        }

        public RectAnimator SetOnShow(RectTransform aRectTransform, Action callback)
        {
            var c = GetData(aRectTransform);
            c.onShow = callback;
            return this;
        }

        public RectAnimator SetOnHide(RectTransform aRectTransform, Action callback)
        {
            var c = GetData(aRectTransform);
            c.onHide = callback;
            return this;
        }

        public abstract void Show(RectTransform aRectTransform, float delay = 0f, bool instant = false);

        public abstract void Hide(RectTransform aRectTransform,  float delay = 0f, bool instant = false);
        public abstract void Kill(RectTransform aRectTransform);

        protected void CallOnShowComplete(RectTransform aRectTransform)
        {
            var data = GetData(aRectTransform);
            data.onShow?.Invoke();
            data.onShow = null;
        }

        protected void CallOnHideComplete(RectTransform aRectTransform)
        {
            var data = GetData(aRectTransform);
            data.onHide?.Invoke();
            data.onHide = null;
        }

        protected AnimatorData GetData(RectTransform aRectTransform)
        {
            var c = animatorData.FirstOrDefault(c => c.rectTransform == aRectTransform);
            return c ?? throw new NullReferenceException($"animatorData is null for {aRectTransform.gameObject.name}");
        }
    }
}