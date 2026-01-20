using System.Linq;
using UnityEngine;

namespace StandaloneHumster
{
    [CreateAssetMenu(fileName = "IndustryData", menuName = "Data/Game/Industry/IndustryData")]
    public class IndustryData : ScriptableObject
    {
        public string id;
        public CurrencyNameEnum industryCurrency;
        public GeneratorData[] generators;

        public GeneratorData GetGenerator(string generatorId)
        {
            return generators.FirstOrDefault(g => g.id == generatorId);
        }

        public GeneratorData GetGeneratorByCurrency(CurrencyNameEnum currencyName)
        {
            return generators.FirstOrDefault(g => g.generateResourceName == currencyName);
        }

        public GeneratorData GetGeneratorByResource(CurrencyNameEnum currencyName)
        {
            return generators.FirstOrDefault(g => g.resourceName == currencyName);
        }
    }
}   