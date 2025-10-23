using AIWallet.Contract.Dto.Auth;
using AIWallet.Shared;

namespace AIWallet.Contract.Service;

public interface IAuthService
{
    Task<ResponseResult> SignUp(CreateUserDto dto);
    Task<ResponseResult> ConfirmEmail(ConfirmPhoneOrEmailDto dto);
    Task<ResponseResult> ConfirmPhone(ConfirmPhoneOrEmailDto dto);
}
