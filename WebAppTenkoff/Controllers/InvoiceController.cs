using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;


[ApiController]
[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class InvoiceController : ControllerBase
{

   private readonly PaymentConfig _paymentConfig;
   private readonly TBankClient _tBankClient;
   private readonly ILogger<InvoiceController> _logger;
   private readonly PaymentRepository _paymentRepository;

    public InvoiceController(IOptions<PaymentConfig> paymentConfig, ILogger<InvoiceController> logger, TBankClient tBankClient, PaymentRepository paymentRepository)
    {
        _paymentConfig = paymentConfig.Value;
        _logger = logger;
        _tBankClient = tBankClient;
        _paymentRepository = paymentRepository;
    }



    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateInvoice([FromBody] InvoiceRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Проверка наличия контакта
        if (string.IsNullOrEmpty(request.Phone) &&
            string.IsNullOrEmpty(request.Email))
        {
            return BadRequest("Необходимо указать телефон или email");
        }

        try
        {
            // Формируем основание платежа
            var paymentReason = GeneratePaymentReason(request.Amount);

            // Рассчёт времени истечения счёта
            var expiresAt = DateTime.UtcNow.AddMinutes(_tBankClient.Config.InvoiceExpirationMinutes);

            // Вызов ТБанка
            var paymentUrl = await _tBankClient.CreateInvoiceAsync(
                request.Amount,
                paymentReason,
                request.Phone,
                request.Email,
                expiresAt);

                 // Формируем ответ партнёру              
        return Ok(new
            {
                paymentUrl = paymentUrl,
                expiresAt = expiresAt
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании платежа");
            return Problem("Внутренняя ошибка сервера");

        }
    }

    [HttpGet("{paymentId}/status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetPaymentStatus(string paymentId)
    {
        if (!_paymentRepository.TryGetPayment(paymentId, out var payment))
        {
            return NotFound("Платёж не найден");
        }

        // Проверяем, не истёк ли счёт
        if (DateTime.UtcNow > payment.ExpiresAt && payment.Status == "waiting")
        {
            _paymentRepository.UpdatePaymentStatus(paymentId, "expired");
        }

        return Ok(new
        {
            status = payment.Status,
            paidAt = payment.PaidAt
        });
    }

 private string GeneratePaymentReason(decimal amount)
    {
        var random = new Random();

        // Рассчитаем стоимость дня проживания
        var dailyRate = _paymentConfig.PriceRange.Min +
                (decimal)random.NextDouble() *
                (_paymentConfig.PriceRange.Max - _paymentConfig.PriceRange.Min);

        // Рассчитаем количество дней
        var daysCount = (int)(amount / dailyRate);
        if (daysCount <= 0)
            daysCount = 1; // Минимум 1 день

        // Сгенерируем даты
        var checkInDate = DateTime.Now.Date.AddDays(random.Next(0, 90)); // 3 месяца вперед
        var checkOutDate = checkInDate.AddDays(daysCount);

        // Выберем случайный объект
        var address = _paymentConfig.Addresses[random.Next(_paymentConfig.Addresses.Count)];

        return $"Проживание: {address}, с {checkInDate:dd.MM.yyyy} по {checkOutDate:dd.MM.yyyy}";
    }

       
    }
