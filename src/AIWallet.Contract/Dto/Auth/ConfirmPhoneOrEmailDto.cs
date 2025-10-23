namespace AIWallet.Contract.Dto.Auth;

public class ConfirmPhoneOrEmailDto
{
    public string Username { get; set; } = default!;
    public string Token { get; set; } = default!;
}
