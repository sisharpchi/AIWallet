using AIWallet.Contract.Service;

namespace AIWallet.Application.Service;

public class SmsService : ISmsService
{
    public Task SendAsync(string phoneNumber, string token)
    {
        throw new NotImplementedException();
    }
}
