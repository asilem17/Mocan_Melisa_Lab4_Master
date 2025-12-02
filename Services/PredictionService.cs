using Mocan_Melisa_Lab4_Master.Models;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Net.Http;

namespace Mocan_Melisa_Lab4_Master.Services
{
    public class PredictionService : IPredictionService
    {
        private readonly HttpClient _httpClient;

        public PredictionService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> PredictAsync(PredictionHistory input)
        {
            var response = await _httpClient.PostAsJsonAsync("predict", new
            {
                PassengerCount = input.PassengerCount,
                TripTimeInSecs = input.TripTimeInSecs,
                TripDistance = input.TripDistance,
                PaymentType = input.PaymentType
            });

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<PredictionApiResponse>();

            return result?.PredictedLabel?.Replace("\"", "") ?? "Prediction Failed";
        }

        private class PredictionApiResponse
        {
            public string? PredictedLabel { get; set; }
        }
    }
}