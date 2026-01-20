using System.Collections.Generic;
using UnityEngine;

namespace StandaloneHumster
{
    public class PaginationElement : MonoBehaviour
    {
        public PageElement pageElement;
        private readonly List<PageElement> _pages = new();

        public void Init(int pageCount)
        {
            transform.DestroyChildren();
            _pages.Clear();
            for (int i = 0; i < pageCount; i++)
            {
                var page = Instantiate(pageElement, transform);
                _pages.Add(page);
            }
        }

        public void SetPage(int index)
        {
            for (int i = 0; i < _pages.Count; i++)
            {
                _pages[i].Activate(i == index);
            }
        }
    }
}