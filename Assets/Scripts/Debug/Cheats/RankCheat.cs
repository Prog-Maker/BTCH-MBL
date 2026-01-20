using MobileConsole;
using StandaloneHumster;

namespace TopCore
{
    [ExecutableCommand(name = "Cheats/Rank Cheat")]
    public class RankCheat : Command
    {
        public int rank;
        public bool debugRankUp;

        public override void Execute()
        {
            Settings.Get<PlayerData>().SetRank(rank);
            GameSettings.debugRankUp = debugRankUp;
        }
    }
}