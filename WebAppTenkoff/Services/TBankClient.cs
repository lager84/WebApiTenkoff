// Services/TBankClient.cs
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;

public class TBankClient
{
    private readonly HttpClient _httpClient;
    private readonly TBankConfig _config;

     private readonly ILogger<TBankClient> _logger;

    public TBankClient(HttpClient httpClient, IOptions<TBankConfig> config, ILogger<TBankClient> logger)
    {
        _httpClient = httpClient;
        _config = config.Value;
        _httpClient.BaseAddress = new Uri(_config.ApiUrl);
        _logger = logger;
    }

    public TBankConfig Config => _config;

    public async Task<string> CreateInvoiceAsync(
        decimal amount,
        string paymentReason,
        string? phone,
        string? email,
        DateTime expiresAt)
    {
        var request = new
        {
            amount = amount.ToString("F2"),
            reason = paymentReason,
            contactPhone = phone,
            contactEmail = email,
            expirationTime = expiresAt,
            terminalId = _config.TerminalData.TerminalId,
            publicKey = _config.TerminalData.PublicKey
        };

        try
        {
            var response = await _httpClient.PostAsJsonAsync("/create", request);
            response.EnsureSuccessStatusCode();




            var result = await response.Content.ReadFromJsonAsync<TBankResponse>();
            return result?.PaymentUrl ?? throw new Exception("Ответ не содержит ссылки на оплату");
        }
        catch (HttpRequestException ex)
        {
            throw new Exception("Ошибка связи с ТБанком", ex);
        }
        catch (Exception ex)
        {
            throw new Exception("Неизвестная ошибка при создании счёта", ex);
        }
    }

    private class TBankResponse
    {
        public string PaymentUrl { get; set; } = null!;
    }
}
