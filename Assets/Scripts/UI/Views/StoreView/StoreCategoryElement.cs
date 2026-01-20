using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TopCore.UI
{
    public class StoreCategoryElement : MonoBehaviour
    {
        public TMP_Text nameText;
        public Transform itemsContainer;
        public GridLayoutGroup gridLayout;
        public string categoryId {get;private set;}
        public string tabId {get;private set;}

        public void Init(string aCategoryId, string aTabId)
        {
            categoryId = aCategoryId;
            tabId = aTabId;
        }
    }
}