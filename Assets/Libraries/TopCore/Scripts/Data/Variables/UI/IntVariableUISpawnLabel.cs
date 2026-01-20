using Anthill.Inject;
using TopCore.UI;
using UnityEngine;

namespace TopCore
{
    public class IntVariableUISpawnLabel : IntVariableUI
    {
        public Transform spawnPosition;

        //public Vector3 labelOffset;
        private long _oldValue;

        [Inject] private Game _game;
        private FlyingLabelController _flyingLabelController;

        private void Awake()
        {
            this.InjectMono();
            _flyingLabelController = Menu.Get<FlyingLabelController>();
        }

        protected override void UpdateUI()
        {
            if (_oldValue > 0)
            {
                long value = intVariable.value - _oldValue;
                if (value > 0)
                {
                    _flyingLabelController.Show(spawnPosition.position, $"+{value.Round()}", "coin");
                }
            }

            _oldValue = intVariable.value;
        }
    }
}