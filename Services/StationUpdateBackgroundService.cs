using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace fs_2025_assessment_1_77681.Services
{
    // Background service that runs while the API is running.
    // It simulates a real-time feed by updating bike availability every 30 seconds.
    public class StationUpdateBackgroundService : BackgroundService
    {
        private readonly ILogger<StationUpdateBackgroundService> _logger;
        private readonly IStationService _stationService;

        // Injects the logger and the station service
        public StationUpdateBackgroundService(
            ILogger<StationUpdateBackgroundService> logger,
            IStationService stationService)
        {
            _logger = logger;
            _stationService = stationService;
        }

        // Main loop of the background service.
        // This method runs automatically when the API starts.
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // Randomly updates station availability (simulating live data)
                    _stationService.RandomizeAvailability();

                    // Logs the update time
                    _logger.LogInformation("Stations availability randomized at: {Time}", DateTimeOffset.Now);
                }
                catch (Exception ex)
                {
                    // Log the error but keep the service running
                    _logger.LogError(ex, "Error randomizing stations availability");
                }

                // Wait 30 seconds before updating again
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }
    }
}
