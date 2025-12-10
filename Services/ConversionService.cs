using System;
using System.Collections.Generic;

namespace Unit_Converter
{
    public class ConversionService
    {
        private Dictionary<string, double> conversionRates;

        public ConversionService()
        {
            conversionRates = new Dictionary<string, double>
            {
                { "Метр_Километр", 0.001 },
                { "Метр_Сантиметр", 100 },
                { "Километр_Метр", 1000 },
                { "Километр_Сантиметр", 100000 },
                { "Сантиметр_Метр", 0.01 },
                { "Сантиметр_Километр", 0.00001 },
                { "Килограмм_Грамм", 1000 },
                { "Килограмм_Тонна", 0.001 },
                { "Грамм_Килограмм", 0.001 },
                { "Грамм_Тонна", 0.000001 },
                { "Тонна_Килограмм", 1000 },
                { "Тонна_Грамм", 1000000 },
            };
        }

        public void UpdateCurrencyRate(string key, double rate)
        {
            conversionRates[key] = rate;
        }

        public double Convert(string category, double value, string fromUnit, string toUnit)
        {
            string conversionKey = fromUnit + "_" + toUnit;

            if (conversionRates.ContainsKey(conversionKey))
            {
                return value * conversionRates[conversionKey];
            }
            else if (category == "Температура")
            {
                return ConvertTemperature(value, fromUnit, toUnit);
            }
            else if (fromUnit == toUnit)
            {
                return value;
            }
            else
            {
                string reverseKey = toUnit + "_" + fromUnit;
                if (conversionRates.ContainsKey(reverseKey))
                {
                    return value / conversionRates[reverseKey];
                }
            }

            throw new InvalidOperationException("Конвертация не поддерживается для выбранных единиц.");
        }

        private double ConvertTemperature(double value, string fromUnit, string toUnit)
        {
            if (fromUnit == "Цельсий" && toUnit == "Кельвин")
                return value + 273.15;
            else if (fromUnit == "Кельвин" && toUnit == "Цельсий")
                return value - 273.15;
            else if (fromUnit == "Цельсий" && toUnit == "Фаренгейт")
                return (value * 9 / 5) + 32;
            else if (fromUnit == "Фаренгейт" && toUnit == "Цельсий")
                return (value - 32) * 5 / 9;
            else if (fromUnit == "Кельвин" && toUnit == "Фаренгейт")
                return (value - 273.15) * 9 / 5 + 32;
            else if (fromUnit == "Фаренгейт" && toUnit == "Кельвин")
                return (value - 32) * 5 / 9 + 273.15;
            else if (fromUnit == toUnit)
                return value;

            throw new InvalidOperationException("Конвертация не поддерживается для выбранных единиц температуры.");
        }

        public string FormatResult(double result)
        {
            if (Math.Abs(result) >= 10000 || (Math.Abs(result) < 0.001 && result != 0))
                return $"{result:E4}";
            else
                return $"{result:F6}";
        }
    }
}
