public class TBankConfig
{
public string ApiUrl { get; set; } = "https://api.tbank.ru/invoice"; // Пример URL
    public TerminalData TerminalData { get; set; } = new();
    public int InvoiceExpirationMinutes { get; set; } = 15;
}

public class TerminalData
{
    public string TerminalId { get; set; } = "TBANK_TERMINAL_123";
    public string PublicKey { get; set; } = "PUBLIC_KEY_123";
}