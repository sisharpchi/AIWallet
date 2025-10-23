using AIWallet.Contract.Service;

namespace AIWallet.Application.Service;

public class EmailService : IEmailService
{
    public Task SendConfirmationEmailAsync(string toEmail, string token)
    {
        throw new NotImplementedException();
    }
}
