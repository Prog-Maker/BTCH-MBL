using MobileConsole;
using StandaloneHumster;
using TopCore.UI;

namespace TopCore
{
    [ExecutableCommand(name = "Cheats/Chest Cheat")]
    public class ChestCheat : Command
    {
        public int rank;
        public ChestType chestType;
        public int openCount = 1;
        private int _countsLeft;

        public override void Execute()
        {
            if (chestType == ChestType.None)
            {
                return;
            }

            _countsLeft = openCount;
            OpenNextChest();
        }

        private void OpenNextChest()
        {
            if (_countsLeft <= 0)
            {
                return;
            }

            var chest = Settings.Get<ChestLibrary>().GetChest(chestType);
            Menu.Get<ChestController>().SetOnClose(OpenNextChest).SetChest(chest, rank).Show();
            _countsLeft--;
        }
    }
}