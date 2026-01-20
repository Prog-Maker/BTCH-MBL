using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TopCore.UI
{
    public class FlyingLabelView : MonoBehaviour
    {
        [Serializable]
        public class FlyingLabelData
        {
            public string labelKind;
            public FlyingLabel flyingLabelPrefab;
            public int initialPoolSize = 10;
        }

        #region Public Variables

        public FlyingLabelData[] labels;

        #endregion Public Variables

        #region Private Variables

        private readonly Dictionary<string, List<FlyingLabel>> _labelsPool = new Dictionary<string, List<FlyingLabel>>();

        #endregion Private Variables

        private void Awake()
        {
            CreateLabelsPool();
        }

        #region Public Methods

        public void ShowLabel(string labelKind, Vector3 position, string text)
        {
            ShowLabel(null, position, text, labelKind);
            //if (!_labelsPool.ContainsKey(labelKind))
            //{
            //    Debug.LogError($"Can't find labelKind = {labelKind} in pool");
            //    return;
            //}

            //var label = _labelsPool[labelKind].FirstOrDefault(l => !l.gameObject.activeSelf);
            //if (label == null)
            //{
            //    label = SpawnLabelInPool(labelKind);
            //    _labelsPool[labelKind].Add(label);
            //}

            //label.Show(position, text);
        }

        
        public void ShowLabel(string labelKind, Transform parent, Vector3 offset, string text)
        {
            ShowLabel(parent, offset, text, labelKind);
        }

        public void HideAllLabels()
        {
            foreach (var labelGroup in _labelsPool)
            {
                foreach (var label in labelGroup.Value)
                {
                    if (label.gameObject.activeSelf)
                    {
                        label.Hide();
                    }
                }
            }
        }
        #endregion Public Methods

        #region Private Methods

        private void ShowLabel(Transform container, Vector3 position, string text, string labelKind)
        {
            if (!_labelsPool.TryGetValue(labelKind, out var poolLabels))
            {
                Debug.LogError($"Can't find labelKind = {labelKind} in pool");
                return;
            }

            var label = poolLabels.FirstOrDefault(l => !l.gameObject.activeSelf);
            if (label == null)
            {
                label = SpawnLabelInPool(labelKind);
                _labelsPool[labelKind].Add(label);
            }

            label.Show(position, text, container);
        }
        private void CreateLabelsPool()
        {
            foreach (var label in labels)
            {
                for (int i = 0; i < label.initialPoolSize; i++)
                {
                    var l = SpawnLabelInPool(label.labelKind);
                    l.gameObject.SetActive(false);
                    if (!_labelsPool.ContainsKey(label.labelKind))
                    {
                        _labelsPool.Add(label.labelKind, new List<FlyingLabel>());
                    }

                    _labelsPool[label.labelKind].Add(l);
                }
            }
        }

        private FlyingLabel SpawnLabelInPool(string labelKind)
        {
            var labelPrefab = GetLabelPrefab(labelKind);
            var label = Instantiate(labelPrefab, transform);
            return label;
        }

        private FlyingLabel GetLabelPrefab(string labelKind)
        {
            var labelPrefab = labels.FirstOrDefault(l => l.labelKind == labelKind)?.flyingLabelPrefab;
            if (labelPrefab != null)
            {
                return labelPrefab;
            }

            Debug.LogError($"Can't find labelKind = {labelKind} in labels");
            return null;
        }

        #endregion Private Methods


    }
}