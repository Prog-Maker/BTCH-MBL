using MobileConsole;
using UnityEngine;

namespace TopCore
{
    [ExecutableCommand(name = "Cheats/Applovin Cheat")]
    public class ApplovinCheat : Command
    {
        public bool showMaxDebugger;
        public bool showGdpr;

        public override void Execute()
        {
            if (showMaxDebugger)
            {
                // ReSharper disable once AccessToStaticMemberViaDerivedType
                MaxSdk.ShowMediationDebugger();
            }

            if (showGdpr)
            {
                LoadAndShowCmpFlow();
            }
        }

        private void LoadAndShowCmpFlow()

        {
            Debug.Log("LoadAndShowCmpFlow: start");
            // ReSharper disable once AccessToStaticMemberViaDerivedType
            var cmpService = MaxSdk.CmpService;

            cmpService.ShowCmpForExistingUser(error =>
            {
                if (error == null)
                {
                    // The CMP alert was shown successfully.
                    Debug.Log("LoadAndShowCmpFlow: shown");
                }
                else
                {
                    Debug.Log($"LoadAndShowCmpFlow: error = {error.Code} error.CmpMessage = {error.CmpMessage} error.Message = {error.Message}");
                }
            });
        }
    }
}