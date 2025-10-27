using AIWallet.Application.Client;
using AIWallet.Application.Options;
using AIWallet.Application.Service;
using AIWallet.Application.Validation;
using AIWallet.Contract.Dto.Auth;
using AIWallet.Contract.Service;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace AIWallet.Application;

public static class Register
{
    public static IServiceCollection AddApplicationLayer(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<ISmsService, SmsService>();
        services.AddScoped<IValidator<CreateUserDto>, CreateUserDtoValidator>();

        services.AddSingleton(sp =>
        {
            var options = sp.GetRequiredService<IOptions<PayPalOptions>>().Value;
            return new PayPalClient(options.Mode, options.ClientId, options.Secret);
        });

        return services;
    }

    public static IServiceCollection AddEmailConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        var smtpSettings = configuration.GetSection("SmtpSettings");

        var fromEmail = smtpSettings["FromEmail"];
        var fromName = smtpSettings["FromName"];
        var host = smtpSettings["Host"];
        var port = int.Parse(smtpSettings["Port"]!);
        var username = smtpSettings["Username"];
        var password = smtpSettings["Password"];
        var enableSsl = bool.Parse(smtpSettings["EnableSsl"]!);

        services
            .AddFluentEmail(fromEmail, fromName)
            .AddSmtpSender(new SmtpClient(host)
            {
                Port = port,
                Credentials = new NetworkCredential(username, password),
                EnableSsl = enableSsl
            });

        return services;
    }
}