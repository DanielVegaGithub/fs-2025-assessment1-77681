using System.Collections.Generic;
using System.Threading.Tasks;
using fs_2025_assessment_1_77681.Models;

namespace fs_2025_assessment_1_77681.Services
{
    // Mock service that imitates reading data from CosmosDB.
    // This is used for API V2 instead of reading directly from the JSON.
    public class MockCosmosStationService : ICosmosStationService
    {
        private readonly IStationService _stationService;

        // Injects the V1 service so we can reuse its data
        public MockCosmosStationService(IStationService stationService)
        {
            _stationService = stationService;
        }

        // Returns all stations as if they came from CosmosDB (async simulated)
        public Task<IReadOnlyList<Station>> GetAllStationsAsync()
        {
            var stations = _stationService.GetAllStations();
            return Task.FromResult(stations);
        }

        // Returns one station by number (simulated async)
        public Task<Station?> GetStationByNumberAsync(int number)
        {
            var station = _stationService.GetStationByNumber(number);
            return Task.FromResult(station);
        }

        // Returns the summary object, same as V1 but pretending it's "from Cosmos"
        public Task<StationSummaryDto> GetSummaryAsync()
        {
            var summary = _stationService.GetSummary();
            return Task.FromResult(summary);
        }
    }
}
