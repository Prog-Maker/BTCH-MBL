using System;
using System.Collections.Generic;
using System.Linq;

namespace TopCore
{
    /// <summary>
    ///     RandomHelper v.1.0.0 | 01.01.2022
    ///     Хелпер для получения значения из списка в зависимости от веса
    /// </summary>
    public static class RandomHelper
    {
        public static Random rnd = new();

        /// <summary>
        ///     Пример использования RandomHelper.GetRandomByWeight(enemies.Select(e => new Tuple<CharacterData, int>(e.enemy, e.weight)))
        /// </summary>
        /// <typeparam name="T">Любой класс который нужно выбрать в зависимости от веса</typeparam>
        /// <param name="items">Вес элемента</param>
        /// <returns></returns>
        public static T GetRandomByWeight<T>(IEnumerable<Tuple<T, int>> items)
        {
            return GetRandomByWeight(items.ToArray());
        }

        /// <summary>
        ///     Пример использования RandomHelper.GetRandomByWeight(enemies.Select(e => new Tuple<CharacterData, int>(e.enemy, e.weight)).ToArray())
        /// </summary>
        /// <typeparam name="T">Любой класс который нужно выбрать в зависимости от веса</typeparam>
        /// <param name="items">Вес элемента</param>
        /// <returns></returns>
        public static T GetRandomByWeight<T>(Tuple<T, int>[] items)
        {
            WeightedList<T> weightedList = new();
            foreach (var item in items)
            {
                weightedList.Add(item.Item1, item.Item2);
            }

            return weightedList.Next();
        }

        /// <summary>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="items"></param>
        /// <returns></returns>
        public static T GetRandomByPercent<T>(IEnumerable<Tuple<T, int>> items)
        {
            return GetRandomByPercent(items.ToArray());
        }

        /// <summary>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="items"></param>
        /// <returns></returns>
        public static T GetRandomByPercent<T>(Tuple<T, int>[] items)
        {
            // Calculate the summa of all portions.
            int poolSize = items.Sum(item => item.Item2);

            // Get a random integer from 0 to PoolSize.
            int randomNumber = rnd.Next(0, poolSize) + 1;

            // Detect the item, which corresponds to current random number.
            int accumulatedProbability = 0;
            foreach ((var item1, int item2) in items)
            {
                accumulatedProbability += item2;
                if (randomNumber <= accumulatedProbability)
                {
                    return item1;
                }
            }

            return default;
        }

        public static T GetRandomByPercent<T>(List<T> items, List<int> chances)
        {
            if (items.Count != chances.Count || !items.Any())
            {
                return default;
            }

            var itemsCollection = items.Select((t, i) => new Tuple<T, int>(t, chances[i])).ToList();

            return GetRandomByPercent(itemsCollection);
        }

        public static T GetRandomByPercent<T>(T[] items, int[] chances)
        {
            if (items.Length != chances.Length || !items.Any())
            {
                return default;
            }

            var itemsCollection = items.Select((t, i) => new Tuple<T, int>(t, chances[i])).ToList();

            return GetRandomByPercent(itemsCollection);
        }
    }
}