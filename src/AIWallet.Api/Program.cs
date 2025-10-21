using AIWallet.Infrastructure;
using AIWallet.Api.Extensions;
using AIWallet.Api.HostedServices;
using Microsoft.EntityFrameworkCore;
using AIWallet.Core.Entities.OpenId;
using AIWallet.Api.Services;
using Serilog;

namespace AIWallet.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(builder.Configuration)
                .CreateLogger();

            // Add services to the container.
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Host.UseSerilog();

            builder.Services.AddMainDatabase(builder.Configuration);

            builder.Services.AddInfrastructureLayer();

            builder.Services.RegisterOpenIddict();

            builder.Services.AddHostedService<OpenIddictSeederService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
