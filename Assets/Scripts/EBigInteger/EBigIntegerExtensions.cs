using System.Globalization;
using System.Numerics;

namespace TopCore
{
    public static class EBigIntegerExtensions
    {
        public static BigInteger Multiply(this BigInteger bigIntValue, float floatValue)
        {
            // Определим степень точности (количество знаков после запятой)
            const int precision = 10; // Например, 10 знаков после запятой

            // Преобразуем float в целое число и масштабируем его
            var scaleFactor = BigInteger.Pow(10, precision);
            var scaledFloat = new BigInteger(floatValue * (float)scaleFactor);

            // Выполним умножение и масштабирование
            var result = (bigIntValue * scaledFloat) / scaleFactor;

            return result;
        }
    }
}