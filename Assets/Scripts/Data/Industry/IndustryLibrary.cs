using System;
using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using TopCore;
using UnityEngine;

namespace StandaloneHumster
{
    [CreateAssetMenu(fileName = "IndustryLibrary", menuName = "Data/Game/Industry/IndustryLibrary")]
    public class IndustryLibrary : ScriptableObject
    {
        #region Inner Classes

        [Serializable]
        public class IndustryColor
        {
            public CurrencyNameEnum industryCurrency;
            public Color color;
        }

        #endregion Inner Classes
        [Expandable] public IndustryData[] industries;
        public IndustryColor[] industryColors;
        
        public GeneratorData[] GetGenerators(string industryId)
        {
            var industryData = GetIndustryData(industryId);
            int rank = Settings.Get<PlayerData>().rank;
            var allGenerators = industryData.generators.Where(g => g.unlockRank <= rank).ToArray();
            if (allGenerators.Length == 0)
            {
                allGenerators = new[] { industryData.generators[0] };

            }
            return allGenerators;
        }

        public GeneratorData[] GetAllGenerators()
        {
            var generators = new List<GeneratorData>();
            foreach (var industry in industries)
            {
                generators.AddRange(GetGenerators(industry.id));
            }

            return generators.ToArray();
            
        }

        public GeneratorData[]  GetAllGeneratorsByRank(int rank)
        {
            return GetAllGenerators().Where(g => g.unlockRank <= rank).ToArray();
        }
        public CurrencyNameEnum GetIndustryCurrency(string industryId)
        {
            return GetIndustryData(industryId).industryCurrency;
        }

        public GeneratorData GetGenerator(string generatorId)
        {
            foreach (var industry in industries)
            {
                var generatorData = industry.GetGenerator(generatorId);
                if (generatorData != null)
                {
                    return generatorData;
                }
            }

            throw new NullReferenceException($"Generator {generatorId} not found in IndustryLibrary");
        }

        public string GetGeneratorIndustry(string generatorId)
        {
            foreach (var industry in industries)
            {
                var generatorData = industry.GetGenerator(generatorId);
                if (generatorData != null)
                {
                    return industry.id;
                }
            }

            throw new NullReferenceException($"Generator {generatorId} not found in IndustryLibrary");
        }

        
        public Color GetIndustryColor(CurrencyNameEnum industryCurrency)
        {
            var industryColor = industryColors.FirstOrDefault(c => c.industryCurrency == industryCurrency);
            if (industryColor == null)
            {
                throw new NullReferenceException($"IndustryColor for industryCurrency {industryCurrency} not found in IndustryLibrary.");
            }

            return industryColor.color;
        }

        
        public GeneratorData GetGeneratorByCurrency(CurrencyNameEnum currencyName)
        {
            foreach (var industry in industries)
            {
                var generatorData = industry.GetGeneratorByCurrency(currencyName);
                if (generatorData)
                {
                    return generatorData;
                }
            }

            throw new NullReferenceException($"Generator with currency {currencyName} not found in IndustryLibrary");
            //return industries.SelectMany(industry => industry.generators).FirstOrDefault(generator => generator.resourceName == currencyName);
        }

        public GeneratorData GetGeneratorByResource(CurrencyNameEnum currencyName)
        {
            foreach (var industry in industries)
            {
                var generatorData = industry.GetGeneratorByResource(currencyName);
                if (generatorData)
                {
                    return generatorData;
                }
            }

            throw new NullReferenceException($"Generator with currency {currencyName} not found in IndustryLibrary");
        }

        #region Private Members

        private IndustryData GetIndustryData(string industryId)
        {
            var industryData = industries.FirstOrDefault(i => i.id == industryId);
            if (!industryData)
            {
                throw new NullReferenceException($"Industry with id {industryId} not found in IndustryLibrary");
            }

            return industryData;
        }

        #endregion Private Members



    }
}