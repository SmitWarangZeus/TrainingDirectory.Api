using Polly.CircuitBreaker;

namespace TrainingDirectory.api.Services
{
    public class TraineeService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public TraineeService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<HttpResponseMessage> GetByIdAsync(int Id)
        {
            var client = _httpClientFactory.CreateClient("InternalService");

            try
            {
                return await client.GetAsync($"/api/trainees/{Id}");
            }
            catch (TaskCanceledException ex)
            {
                Console.WriteLine("Request timed out.");
                var errorResponse = new HttpResponseMessage(System.Net.HttpStatusCode.GatewayTimeout)
                {
                    ReasonPhrase = $"Request failed: {ex.Message}",
                    Content = new StringContent($"Error contacting internal service: {ex.Message}")
                };
                return errorResponse;
            }
            catch (BrokenCircuitException ex)
            {
                Console.WriteLine("API calls blocked for some time");
                var errorResponse = new HttpResponseMessage(System.Net.HttpStatusCode.ServiceUnavailable)
                {
                    ReasonPhrase = $"Request failed: {ex.Message}",
                    Content = new StringContent($"Error contacting internal service: {ex.Message}")
                };
                return errorResponse;
            }
        }
    }
}
