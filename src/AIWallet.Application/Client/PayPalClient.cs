namespace AIWallet.Application.Client;

public class PayPalClient
{
    public PayPalClient(string mode, string clinetId, string secret)
    {
        Mode = mode;
        ClinetId = clinetId;
        Secret = secret;
    }

    public string Mode { get; set; }
    public string ClinetId { get; set; }
    public string Secret { get; set; }
    public string BaseUrl => Mode == "Live"
        ? "https://api-m.paypal.com"
        : "https://api-m.sandbox.paypal.com";
}
