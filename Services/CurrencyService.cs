using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace Unit_Converter
{
    public class CurrencyService
    {
        private static readonly HttpClient httpClient = new HttpClient();
        private DateTime lastUpdate = DateTime.MinValue;
        private const string ApiUrl = "https://api.exchangerate-api.com/v4/latest/USD";

        public bool IsUpdateNeeded()
        {
            return (DateTime.Now - lastUpdate).TotalMinutes >= 60;
        }

        public async Task<CurrencyRates> UpdateRatesAsync()
        {
            if (!IsUpdateNeeded())
                return null;

            try
            {
                var response = await httpClient.GetStringAsync(ApiUrl);
                var json = JObject.Parse(response);
                var rates = json["rates"];

                double usdToRub = (double)rates["RUB"];
                double usdToEur = (double)rates["EUR"];
                double usdToByn = (double)rates["BYN"];

                lastUpdate = DateTime.Now;

                return new CurrencyRates
                {
                    UsdToRub = usdToRub,
                    UsdToEur = usdToEur,
                    UsdToByn = usdToByn
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
    }

    public class CurrencyRates
    {
        public double UsdToRub { get; set; }
        public double UsdToEur { get; set; }
        public double UsdToByn { get; set; }
    }
}
