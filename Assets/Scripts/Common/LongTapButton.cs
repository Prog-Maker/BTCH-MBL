using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace StandaloneHumster
{
    public class LongTapButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public event Action EventClick;

        public float longTapTime = 2f;

        public void OnPointerDown(PointerEventData eventData)
        {
            StartCoroutine(SendClickEvent());
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            StopCoroutine(SendClickEvent());
            StopAllCoroutines();
        }

        private IEnumerator SendClickEvent()
        {
            yield return new WaitForSeconds(longTapTime);
            EventClick?.Invoke();
        }
    }
}