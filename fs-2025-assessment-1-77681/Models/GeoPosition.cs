using System.Text.Json.Serialization;

namespace fs_2025_assessment_1_77681.Models
{
    // Simple model that stores the GPS position of a station
    public class GeoPosition
    {
        // Latitude value taken from the JSON file
        [JsonPropertyName("lat")]
        public double Lat { get; set; }

        // Longitude value taken from the JSON file
        [JsonPropertyName("lng")]
        public double Lng { get; set; }
    }
}
