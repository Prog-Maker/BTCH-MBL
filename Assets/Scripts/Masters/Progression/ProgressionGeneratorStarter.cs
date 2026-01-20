using System;
using System.Collections.Generic;
using System.Linq;
using Anthill.Inject;
using TopCore;
using TopCore.UI;
using UnityEngine;

namespace StandaloneHumster
{
    public class ProgressionGeneratorStarter : MonoBehaviour
    {
        public float checkInterval;
        [Inject] private GameManagerMaster _gameManager;
        [Inject] private MineGenerator _mineGenerator;

        private ProgressionMaster _progressionMaster;
        private HamsterController _hamsterController;
        private IndustryLibrary _industryLibrary;
        private PlayerData _playerData;

        private List<GeneratorData> _generators;
        private float _time;

        private void Awake()
        {
            this.InjectMono();
            _progressionMaster = GetComponent<ProgressionMaster>();
            _hamsterController = Menu.Get<HamsterController>();
            _playerData = Settings.Get<PlayerData>();
            _industryLibrary = Settings.Get<IndustryLibrary>();
            _time = checkInterval;
        }

        private void OnEnable()
        {
            _gameManager.EventPrepare += UpdateGeneratorsList;
            _hamsterController.EventRankUp += UpdateGeneratorsList;
        }

        private void OnDisable()
        {
            _gameManager.EventPrepare -= UpdateGeneratorsList;
            _hamsterController.EventRankUp -= UpdateGeneratorsList;
        }


        private void Update()
        {
            _time -= Time.deltaTime;
            if (_time > 0)
            {
                return;
            }
            TryStartGenerators();
            _time = checkInterval;
        }

        private void UpdateGeneratorsList()
        {
            int rank = _playerData.rank;
            _generators = _industryLibrary.GetAllGeneratorsByRank(rank).ToList();
        }

        private void TryStartGenerators()
        {
            for (int i = 0; i < _generators.Count; i++)
            {
                if (_generators[i].IsLocked() || !_generators[i].isAutoGenerate)
                {
                    continue;
                }

                _mineGenerator.StartGenerate(_generators[i].id);
                _generators[i] = null;
            }

            _generators.RemoveAll(g => !g);
        }

    }
}