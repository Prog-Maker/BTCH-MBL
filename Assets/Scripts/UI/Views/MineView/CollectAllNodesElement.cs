using System;
using System.Linq;
using I2.Loc;
using TMPro;
using TopCore;
using TopCore.UI;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class CollectAllNodesElement : MonoBehaviour
    {
        public Button button;
        public TMP_Text text;
        public LocalizedString collectAllNodesTerm;

        private MineController _mineController;
        private IndustryLibrary _industryLibrary;
        private string _industryId;
        private GeneratorElement[] _generators;
        private RectTransform _rectTransform;
        private float _height;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            _height = _rectTransform.sizeDelta.y;
        }

        private void OnEnable()
        {
            button.onClick.AddListener(ButtonClick);
        }

        private void OnDisable()
        {
            button.onClick.RemoveListener(ButtonClick);
        }

        public void Init()
        {
            _mineController = Menu.Get<MineController>();
            _industryLibrary = Settings.Get<IndustryLibrary>();

            _generators = _mineController.GetGenerators();
            AddListeners();
            UpdateUI();
        }

        public void UpdateUI()
        {
            EBigInteger nodesCount = 0;
            var allGenerators = _industryLibrary.GetAllGenerators();
            foreach (var generatorData in allGenerators)
            {
                nodesCount += generatorData.collectedNodes;
            }

            int nodesIconIndex = GameWallet.GetCurrencyIconIndex(CurrencyNameEnum.Node);
            text.text = $"{collectAllNodesTerm} <sprite={nodesIconIndex}> {nodesCount}";
            if (nodesCount > 0)
            {
                _rectTransform.SetHeight(_height);
                button.gameObject.SetActive(true);
            }
            else
            {
                _rectTransform.SetHeight(0f);
                button.gameObject.SetActive(false); 
            }
            transform.parent.GetComponent<RectTransform>().RefreshCanvas();
        }

        private void AddListeners()
        {
            foreach (var generator in _generators)
            {
                generator.EventBuyClick += OnGeneratorBuyClickHandler;
            }
        }

        private async void OnGeneratorBuyClickHandler(GeneratorData arg1, EBigInteger arg2)
        {
            if (await UniTaskEx.DelayFrame(1, this))
            {
                return;
            }

            UpdateUI();
        }



        private void ButtonClick()
        {
            var allGenerators = _industryLibrary.GetAllGenerators();
            foreach (var generatorData in allGenerators)
            {
                if (generatorData.collectedNodes <= 0)
                {
                    continue;
                }

                generatorData.CollectNodes();
                var generator = _generators.FirstOrDefault(g => g.generatorId == generatorData.id);
                if (generator != null)
                {
                    generator.collectNodeElement.SetNodeAmount(0);
                }
            }

            UpdateUI();
        }
    }
}