using System.Collections.Generic;
using System.Threading.Tasks;
using fs_2025_assessment_1_77681.Models;

namespace fs_2025_assessment_1_77681.Services
{
    // Interface that represents a service reading station data
    // from an external source (simulating CosmosDB for API V2).
    public interface ICosmosStationService
    {
        // Returns all stations (async version)
        Task<IReadOnlyList<Station>> GetAllStationsAsync();

        // Finds a single station by its number
        Task<Station?> GetStationByNumberAsync(int number);

        // Returns a summary of all stations
        Task<StationSummaryDto> GetSummaryAsync();
    }
}
