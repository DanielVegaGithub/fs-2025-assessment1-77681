using System.Collections.Generic;
using fs_2025_assessment_1_77681.Models;

namespace fs_2025_assessment_1_77681.Services
{
    // Main interface for the V1 service that works with station data
    // loaded in memory from the JSON file.
    public interface IStationService
    {
        // Returns all stations without any filters
        IReadOnlyList<Station> GetAllStations();

        // Returns a filtered list of stations:
        // status, min bikes, search text, sorting and paging
        IEnumerable<Station> GetStationsFiltered(
            string? status,
            int? minBikes,
            string? query,
            string? sort,
            string? dir,
            int page,
            int pageSize);

        // Finds a station by its number
        Station? GetStationByNumber(int number);

        // Returns a summary with totals (stations, bikes, stands, etc.)
        StationSummaryDto GetSummary();

        // Creates a new station (auto-assigns Number if missing)
        // Throws an exception if the number already exists
        Station CreateStation(Station station);

        // Updates an existing station (returns null if not found)
        Station? UpdateStation(int number, Station station);

        // Randomly updates bike availability (used by the background service)
        void RandomizeAvailability();
    }
}

