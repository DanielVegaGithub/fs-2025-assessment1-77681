using System;
using System.Text.Json.Serialization;

namespace fs_2025_assessment_1_77681.Models
{
    // Main model that represents a DublinBikes station.
    // This class matches the fields from the JSON file.
    public class Station
    {
        // Station ID number
        [JsonPropertyName("number")]
        public int Number { get; set; }

        // Contract name (usually "Dublin")
        [JsonPropertyName("contract_name")]
        public string ContractName { get; set; } = string.Empty;

        // Station name
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        // Station address
        [JsonPropertyName("address")]
        public string Address { get; set; } = string.Empty;

        // GPS position (lat/lng)
        [JsonPropertyName("position")]
        public GeoPosition Position { get; set; } = new GeoPosition();

        // Shows if card payment is available
        [JsonPropertyName("banking")]
        public bool Banking { get; set; }

        // Special "bonus" stations
        [JsonPropertyName("bonus")]
        public bool Bonus { get; set; }

        // Total number of bike stands
        [JsonPropertyName("bike_stands")]
        public int BikeStands { get; set; }

        // Free stands at the moment
        [JsonPropertyName("available_bike_stands")]
        public int AvailableBikeStands { get; set; }

        // Bikes available right now
        [JsonPropertyName("available_bikes")]
        public int AvailableBikes { get; set; }

        // Station status: OPEN or CLOSED
        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        // Last update time in epoch milliseconds
        [JsonPropertyName("last_update")]
        public long LastUpdateEpochMs { get; set; }

     
        //CALCULATED PROPERTIES (not from JSON)
       
        // Occupancy: bikes available / total stands
        [JsonIgnore]
        public double Occupancy
        {
            get
            {
                if (BikeStands <= 0)
                    return 0;

                return (double)AvailableBikes / BikeStands;
            }
        }

        // Converts epoch time to UTC
        [JsonIgnore]
        public DateTimeOffset LastUpdateUtc
        {
            get
            {
                return DateTimeOffset.FromUnixTimeMilliseconds(LastUpdateEpochMs);
            }
        }

        // Converts time to Dublin timezone (fallback to local if needed)
        [JsonIgnore]
        public DateTimeOffset LastUpdateLocal
        {
            get
            {
                try
                {
                    var tz = TimeZoneInfo.FindSystemTimeZoneById("Europe/Dublin");
                    return TimeZoneInfo.ConvertTime(LastUpdateUtc, tz);
                }
                catch
                {
                    return LastUpdateUtc.ToLocalTime();
                }
            }
        }
    }
}
