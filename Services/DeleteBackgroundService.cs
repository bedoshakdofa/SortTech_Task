
using Task_Sortech.Repository.Interfaces;

namespace Task_Sortech;

public class DeleteBackgroundService:BackgroundService
{
    private readonly ICountryRepository _repository;
    private readonly ILogger<DeleteBackgroundService> _logger;
    public DeleteBackgroundService(ICountryRepository  repository,ILogger<DeleteBackgroundService> logger)
    {
        _repository = repository;
        _logger = logger;
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Starting Background Service");
        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("one span is over");
            _repository.RemoveTempExpCountry();
            await Task.Delay(TimeSpan.FromMinutes(5),stoppingToken);
        }
    }
}