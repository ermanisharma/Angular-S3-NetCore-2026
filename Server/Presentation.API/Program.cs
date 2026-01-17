using Amazon.S3;
using Core.Application.Abstractions;
using Core.Application.Services;
using Infrastructure.Storage;
using Presentation.API.Middleware;

namespace Presentation.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAWSService<IAmazonS3>();
            builder.Services.AddScoped<IFileStorageService, S3FileStorageService>();
            builder.Services.AddScoped<S3QueryService>();

            // Configure CORS from appsettings
            var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() 
                ?? new[] { "http://localhost:51380" };

            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.WithOrigins(allowedOrigins)
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            // Add health checks
            builder.Services.AddHealthChecks()
                .AddCheck("self", () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy());

            builder.Services.AddControllers();
            builder.Services.AddResponseCompression();
            builder.Services.AddEndpointsApiExplorer();
            
            // Only add Swagger in development
            if (builder.Environment.IsDevelopment())
            {
                builder.Services.AddSwaggerGen();
            }

            var app = builder.Build();

            // Configure the HTTP request pipeline
            app.UseExceptionHandler("/error");
            app.UseStatusCodePages();

            // Only enable Swagger in development
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseResponseCompression();
            app.UseCors();
            app.UseHttpsRedirection();
            app.UseAuthorization();

            // Map health check endpoint
            app.MapHealthChecks("/health");

            app.MapControllers();

            app.Run();
        }
    }
}
