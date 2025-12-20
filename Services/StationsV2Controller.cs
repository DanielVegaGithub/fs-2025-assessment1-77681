using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using fs_2025_assessment_1_77681.Models;
using fs_2025_assessment_1_77681.Services;
using Microsoft.AspNetCore.Mvc;

namespace fs_2025_assessment_1_77681.Controllers
{
    // API controller for version 2 of the stations endpoints.
    // Unlike V1, this version uses a service that simulates CosmosDB.
    [ApiController]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/stations")]
    public class StationsV2Controller : ControllerBase
    {
        private readonly ICosmosStationService _cosmosService;

        // Injects the "Cosmos" service (mock implementation)
        public StationsV2Controller(ICosmosStationService cosmosService)
        {
            _cosmosService = cosmosService;
        }

        // ===================================================================
        // GET api/v2/stations
        // Returns all stations with filters, search, sorting and paging.
        // Logic is similar to V1 but reading from the Cosmos mock service.
        // ===================================================================
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Station>>> GetStations(
            [FromQuery] string? status,
            [FromQuery] int? minBikes,
            [FromQuery(Name = "q")] string? query,
            [FromQuery] string? sort,
            [FromQuery] string? dir,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            // Get all stations from the "Cosmos" service
            var stations = await _cosmosService.GetAllStationsAsync();
            var result = stations.AsQueryable();

            // Filter by status (OPEN / CLOSED)
            if (!string.IsNullOrWhiteSpace(status))
            {
                var normalized = status.Trim().ToUpperInvariant();
                if (normalized == "OPEN" || normalized == "CLOSED")
                {
                    result = result.Where(s => s.Status.ToUpperInvariant() == normalized);
                }
            }

            // Filter by minimum available bikes
            if (minBikes.HasValue && minBikes.Value >= 0)
            {
                result = result.Where(s => s.AvailableBikes >= minBikes.Value);
            }

            // Text search on name or address
            if (!string.IsNullOrWhiteSpace(query))
            {
                var q = query.Trim().ToLowerInvariant();
                result = result.Where(s =>
                    s.Name.ToLowerInvariant().Contains(q) ||
                    s.Address.ToLowerInvariant().Contains(q));
            }

            // Sorting logic (name, available bikes, occupancy)
            var descending = string.Equals(dir, "desc", StringComparison.OrdinalIgnoreCase);

            result = sort?.ToLowerInvariant() switch
            {
                "availablebikes" => descending
                    ? result.OrderByDescending(s => s.AvailableBikes)
                    : result.OrderBy(s => s.AvailableBikes),

                "occupancy" => descending
                    ? result.OrderByDescending(s => s.Occupancy)
                    : result.OrderBy(s => s.Occupancy),

                "name" or _ => descending
                    ? result.OrderByDescending(s => s.Name)
                    : result.OrderBy(s => s.Name)
            };

            // Basic defensive paging
            if (page < 1) page = 1;
            if (pageSize <= 0 || pageSize > 100) pageSize = 20;

            var skip = (page - 1) * pageSize;
            var list = result.Skip(skip).Take(pageSize).ToList();

            // Return the final filtered list
            return Ok(list);
        }

       
        // GET api/v2/stations/{number}
        // Returns a single station by number (using the Cosmos mock).
        
        [HttpGet("{number:int}")]
        public async Task<ActionResult<Station>> GetStationByNumber(int number)
        {
            var station = await _cosmosService.GetStationByNumberAsync(number);

            if (station == null)
            {
                return NotFound(); // 404 if the station doesn't exist
            }

            return Ok(station);
        }

       
        // GET api/v2/stations/summary
        // Returns a summary for all stations using the "Cosmos" service.
        
        [HttpGet("summary")]
        public async Task<ActionResult<StationSummaryDto>> GetSummary()
        {
            var summary = await _cosmosService.GetSummaryAsync();
            return Ok(summary);
        }
    }
}
