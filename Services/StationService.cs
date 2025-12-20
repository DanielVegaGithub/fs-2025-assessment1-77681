using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using fs_2025_assessment_1_77681.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Caching.Memory;

namespace fs_2025_assessment_1_77681.Services
{
    // Main service used in V1 to work with station data.
    // It loads the JSON, applies filters, sorting, paging,
    // and also handles create/update, summary and caching.
    public class StationService : IStationService
    {
        // In-memory list with all stations
        private readonly List<Station> _stations;

        // In-memory cache for storing query results
        private readonly IMemoryCache _cache;

        // Main constructor: loads the JSON file on application startup
        public StationService(IHostEnvironment env, IMemoryCache cache)
        {
            _cache = cache;

            // Full path to the JSON file
            var filePath = Path.Combine(env.ContentRootPath, "Data", "dublinbike.json");

            // If the file doesn't exist, we just start with an empty list
            if (!File.Exists(filePath))
            {
                _stations = new List<Station>();
                return;
            }

            // Read the JSON content
            var json = File.ReadAllText(filePath);

            // Make JSON deserialization ignore case in property names
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            // Deserialize JSON into a list of Station objects
            var stations = JsonSerializer.Deserialize<List<Station>>(json, options);

            _stations = stations ?? new List<Station>();
        }

        // Extra constructor used only in unit tests (we inject the data manually)
        public StationService(List<Station> stations, IMemoryCache cache)
        {
            _stations = stations ?? new List<Station>();
            _cache = cache;
        }

        // Returns all stations with no filters
        public IReadOnlyList<Station> GetAllStations() => _stations;

        // Applies filters, search, sorting and paging to the station list
        public IEnumerable<Station> GetStationsFiltered(
            string? status,
            int? minBikes,
            string? query,
            string? sort,
            string? dir,
            int page,
            int pageSize)
        {
            // Cache key based on the query parameters
            var cacheKey = $"stations_{status}_{minBikes}_{query}_{sort}_{dir}_{page}_{pageSize}";

            // If we already have this query in cache, return it
            if (_cache.TryGetValue(cacheKey, out IEnumerable<Station> cached))
            {
                return cached;
            }

            var result = _stations.AsQueryable();

            // Filter by status: OPEN / CLOSED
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

            // Text search on name and address
            if (!string.IsNullOrWhiteSpace(query))
            {
                var q = query.Trim().ToLowerInvariant();
                result = result.Where(s =>
                    s.Name.ToLowerInvariant().Contains(q) ||
                    s.Address.ToLowerInvariant().Contains(q));
            }

            // Sorting (name, available bikes, occupancy)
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

            // Basic paging with safe defaults
            if (page < 1) page = 1;
            if (pageSize <= 0 || pageSize > 100) pageSize = 20;

            var skip = (page - 1) * pageSize;

            var list = result.Skip(skip).Take(pageSize).ToList();

            // Store result in cache for 5 minutes
            _cache.Set(cacheKey, list, TimeSpan.FromMinutes(5));

            return list;
        }

        // Returns one station by its number (with cache support)
        public Station? GetStationByNumber(int number)
        {
            var cacheKey = $"station_{number}";

            // Try to get the station from cache first
            if (_cache.TryGetValue(cacheKey, out Station cached))
            {
                return cached;
            }

            var station = _stations.FirstOrDefault(s => s.Number == number);

            if (station != null)
            {
                _cache.Set(cacheKey, station, TimeSpan.FromMinutes(5));
            }

            return station;
        }

        // Builds and returns a summary with totals and counts
        public StationSummaryDto GetSummary()
        {
            const string cacheKey = "stations_summary";

            // If already cached, return it directly
            if (_cache.TryGetValue(cacheKey, out StationSummaryDto cachedSummary))
            {
                return cachedSummary;
            }

            // Calculate basic stats
            var totalStations = _stations.Count;
            var totalBikeStands = _stations.Sum(s => s.BikeStands);
            var totalAvailableBikes = _stations.Sum(s => s.AvailableBikes);
            var totalAvailableBikeStands = _stations.Sum(s => s.AvailableBikeStands);
            var openStations = _stations.Count(s => s.Status.ToUpperInvariant() == "OPEN");
            var closedStations = _stations.Count(s => s.Status.ToUpperInvariant() == "CLOSED");

            var summary = new StationSummaryDto
            {
                TotalStations = totalStations,
                TotalBikeStands = totalBikeStands,
                TotalAvailableBikes = totalAvailableBikes,
                TotalAvailableBikeStands = totalAvailableBikeStands,
                OpenStations = openStations,
                ClosedStations = closedStations
            };

            // Cache the summary for 5 minutes
            _cache.Set(cacheKey, summary, TimeSpan.FromMinutes(5));

            return summary;
        }

        // Creates a new station and adds it to the in-memory list
        public Station CreateStation(Station station)
        {
            if (station == null)
                throw new ArgumentNullException(nameof(station));

            // If no number is provided, generate a new one
            if (station.Number == 0)
            {
                var next = _stations.Count == 0 ? 1 : _stations.Max(s => s.Number) + 1;
                station.Number = next;
            }
            else if (_stations.Any(s => s.Number == station.Number))
            {
                // Avoid duplicates
                throw new InvalidOperationException("A station with this number already exists.");
            }

            // Make sure we don't store negative values
            if (station.BikeStands < 0) station.BikeStands = 0;
            if (station.AvailableBikes < 0) station.AvailableBikes = 0;
            if (station.AvailableBikeStands < 0) station.AvailableBikeStands = 0;

            // Set last update to "now"
            station.LastUpdateEpochMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            // Add station to the list
            _stations.Add(station);

            // Clear cache so new data is reflected
            ClearCache();

            return station;
        }

        // Updates an existing station. Returns null if it doesn't exist
        public Station? UpdateStation(int number, Station station)
        {
            var existing = _stations.FirstOrDefault(s => s.Number == number);
            if (existing == null)
                return null;

            // Copy values from the input station
            existing.Name = station.Name;
            existing.Address = station.Address;
            existing.Position = station.Position;
            existing.Banking = station.Banking;
            existing.Bonus = station.Bonus;
            existing.BikeStands = station.BikeStands < 0 ? 0 : station.BikeStands;
            existing.AvailableBikes = station.AvailableBikes < 0 ? 0 : station.AvailableBikes;
            existing.AvailableBikeStands = station.AvailableBikeStands < 0 ? 0 : station.AvailableBikeStands;
            existing.Status = station.Status;
            existing.LastUpdateEpochMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            // Clear cache to avoid stale data
            ClearCache();
            return existing;
        }

        // Randomly changes bike availability for all stations
        // (this is called by the background service to simulate a live feed)
        public void RandomizeAvailability()
        {
            var random = new Random();

            foreach (var station in _stations)
            {
                if (station.BikeStands <= 0)
                    continue;

                // Pick a random number of bikes between 0 and total stands
                var availableBikes = random.Next(0, station.BikeStands + 1);

                station.AvailableBikes = availableBikes;
                station.AvailableBikeStands = station.BikeStands - availableBikes;

                // Update last update timestamp
                station.LastUpdateEpochMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            }

            ClearCache();
        }

        // Clears the in-memory cache completely
        private void ClearCache()
        {
            if (_cache is MemoryCache memoryCache)
            {
                memoryCache.Compact(1.0); // Remove everything from cache
            }
        }
    }
}
