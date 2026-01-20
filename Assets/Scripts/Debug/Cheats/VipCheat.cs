using MobileConsole;
using StandaloneHumster;
using System.Linq;
using Anthill.Inject;

namespace TopCore
{
    [ExecutableCommand(name = "Cheats/Vip Cheat")]
    public class VipCheat : Command
    {
        public bool isVip;
        [Inject] private GameIapManager _gameIapManager;
        public override void Execute()
        {
            AntInject.Inject(this);
            _gameIapManager.SetDebugSubscribed(isVip);
        }


    }
}