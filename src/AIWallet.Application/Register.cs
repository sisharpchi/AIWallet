using AIWallet.Application.Service;
using AIWallet.Application.Validation;
using AIWallet.Contract.Dto.Auth;
using AIWallet.Contract.Service;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace AIWallet.Application;

public static class Register
{
    public static IServiceCollection AddApplicationLayer(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<ISmsService, SmsService>();
        services.AddScoped<IValidator<CreateUserDto>, CreateUserDtoValidator>();

        return services;
    }
}