using MobileConsole;
using StandaloneHumster;

namespace TopCore
{
    [ExecutableCommand(name = "Cheats/Energy Cheat")]
    public class EnergyCheat : Command
    {
       public bool logEnergyGeneration;

        public override void Execute()
        {
            GameSettings.logEnergyGeneration = logEnergyGeneration;
        }
    }
}