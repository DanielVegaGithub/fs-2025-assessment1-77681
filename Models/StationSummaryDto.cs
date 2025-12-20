namespace fs_2025_assessment_1_77681.Models
{
    // Simple DTO used to return summary information
    // about all DublinBikes stations.
    public class StationSummaryDto
    {
        // Total number of stations
        public int TotalStations { get; set; }

        // Sum of all bike stands from every station
        public int TotalBikeStands { get; set; }

        // Total number of available bikes
        public int TotalAvailableBikes { get; set; }

        // Total number of free stands
        public int TotalAvailableBikeStands { get; set; }

        // How many stations are OPEN
        public int OpenStations { get; set; }

        // How many stations are CLOSED
        public int ClosedStations { get; set; }
    }
}
