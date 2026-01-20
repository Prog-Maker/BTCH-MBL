// ReSharper disable UnusedMember.Global

using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TopCore
{
    /// <summary>
    ///     UIHelper v.1.0.0 | 01.06.2024
    /// </summary>
    public static class UIHelper
    {
        public static bool IsCursorOverUILayer(LayerMask uiLayer)
        {
            var eventData = new PointerEventData(null)
            {
                position = Input.mousePosition
            };
            var results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);
            return results.Any(r => uiLayer.value == (uiLayer | (1 << r.gameObject.layer)));
        }
    }
}