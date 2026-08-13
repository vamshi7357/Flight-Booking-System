using check_in.DTOs;

namespace check_in.Services
{
    public class PaymentClientService : IPaymentClientService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<PaymentClientService> _logger;

        public PaymentClientService(HttpClient httpClient, ILogger<PaymentClientService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<PaymentDto?> GetByPnrAsync(string pnr)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/payment/pnr/{pnr}");
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Payment Service returned {StatusCode} for PNR {PNR}", response.StatusCode, pnr);
                    return null;
                }
                return await response.Content.ReadFromJsonAsync<PaymentDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Payment Service for PNR {PNR}", pnr);
                return null;
            }
        }
    }
}
