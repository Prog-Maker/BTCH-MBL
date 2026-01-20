using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class PageElement : MonoBehaviour
    {
        public Image image;
        public Color activeColor;
        public Color inactiveColor;
        public void Activate(bool value)
        {
            image.color = value ? activeColor : inactiveColor;
        }
    }
}
