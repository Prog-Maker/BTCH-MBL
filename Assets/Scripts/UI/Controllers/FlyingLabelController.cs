using Anthill.Inject;
using UnityEngine;

namespace TopCore.UI
{
    public class FlyingLabelController : IController
    {
        #region Prviate Variables

        private FlyingLabelView _view;

        #endregion Prviate Variables

        #region Getters / Setters

        [Inject] private Game _game;

        #endregion Getters / Setters

        #region IController Implementation

        public void Create()
        {
            AntInject.Inject(this);
            _view = ObjectFactory.Create<FlyingLabelView>("UI/FlyingLabelView/FlyingLabelView", _game.canvas.transform);
        }

        public void Init() { }

        public void Destroy()
        {
            Object.Destroy(_view.gameObject);
            _view = null;
        }

        public void Show(bool instant = false)
        {
            //
        }

        public FlyingLabelController Show(Vector3 position, string text, string labelKind = "default")
        {
            _view.ShowLabel(labelKind, position, text);
            return this;
        }

        public FlyingLabelController Show(Transform parent, Vector3 offset, string text, string labelKind = "default")
        {
            _view.ShowLabel(labelKind, parent, offset, text);
            return this;
        }

        public FlyingLabelController HideAllLabels()
        {
            _view.HideAllLabels();
            return this;
        }
        public void Hide(bool instant = false) { }

        #endregion IController Implementation
    }
}