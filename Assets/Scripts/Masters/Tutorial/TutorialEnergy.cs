using Anthill.Inject;
using TopCore.UI;
using UnityEngine;

namespace StandaloneHumster
{
    public class TutorialEnergy : MonoBehaviour
    {
        protected string tutorialTerm { get; } = "Tutorials/Energy";

        public int targetEnergy = 10;
        public Vector3 pointPos;

        [Inject] private GameManagerMaster _gameManagerMaster;

        private InGameController _inGameController;

        private int _energy;

        protected void Awake()
        {
            this.InjectMono();

            _inGameController = Menu.Get<InGameController>();
        }

        protected void StartTutorial() { }
    }
}