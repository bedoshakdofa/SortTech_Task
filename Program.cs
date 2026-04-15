using System.Threading.RateLimiting;
using API.Middleware;
using Microsoft.AspNetCore.RateLimiting;
using Task_Sortech;
using Task_Sortech.Interfaces;
using Task_Sortech.Repository;
using Task_Sortech.Repository.Interfaces;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//services
builder.Services.AddSingleton<ICountryRepository,CountryRepository>();
builder.Services.AddSingleton<ILogRepository,LogRepository>();
builder.Services.AddScoped<IIpGeoService, IpGeoService>();
builder.Services.AddSingleton<CountryCodeServices>();
builder.Services.AddHostedService<DeleteBackgroundService>();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("per-user", httpContext =>
    {
        return RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()??httpContext.Connection.RemoteIpAddress?.ToString(),
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
            }
        );
    });
});

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "Task Sortech API",
        Version = "v1"
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services=scope.ServiceProvider.GetRequiredService<CountryCodeServices>();
    await services.IntializeAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRateLimiter();
app.UseMiddleware<ExceptionMiddleware>();
app.UseHttpsRedirection();
app.MapControllers().RequireRateLimiting("per-user");
app.Run();
