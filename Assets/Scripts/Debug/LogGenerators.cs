using UnityEngine;
#if UNITY_EDITOR
using Anthill.Inject;
using TopCore;
#endif

namespace StandaloneHumster
{
    public class LogGenerators : MonoBehaviour
    {
#if UNITY_EDITOR
        [Inject] private MineGenerator _mineGenerator;
        private IndustryLibrary _industryLibrary;

        private void Awake()
        {
            this.InjectMono();
            _industryLibrary = Settings.Get<IndustryLibrary>();
        }

        private void OnApplicationQuit()
        {
            var generatorSaves = _mineGenerator.GetGeneratorSaves();
            Debug.Log("-----------------------------------GENERATORS DATA---------------------------------");
            foreach (var generatorSave in generatorSaves)
            {
                var generatorData = _industryLibrary.GetGenerator(generatorSave.generatorId);
                if (!generatorData.isAutoGenerate)
                {
                    continue;
                }

                var resourceCount = GameWallet.GetCurrencyBalance<EBigInteger>(generatorData.resourceName);
                var production = generatorData.GetProductionCount();
                float tickTime = generatorData.GetProductionTime();
                Debug.Log($"Id = {generatorData.id} resourceCount = {resourceCount} production = {production} tickTime = {tickTime}");
            }
            
            Debug.Log($"Balances: BTC = {GameWallet.GetCurrencyBalance<EBigInteger>(CurrencyNameEnum.Btc)} LTC = {GameWallet.GetCurrencyBalance<EBigInteger>(CurrencyNameEnum.Ltc)} DOGE = {GameWallet.GetCurrencyBalance<EBigInteger>(CurrencyNameEnum.Doge)}");
            Debug.Log("-----------------------------------------------------------------------------------");
        }

#endif
    }
}