using System.Collections.Generic;

namespace FitnessTrackerApp.Models
{
    public class HeartRateZone
    {
        public int ZoneId { get; set; }

        public string ZoneName { get; set; } = string.Empty;

        public int MinHeartRate { get; set; }

        public int MaxHeartRate { get; set; }

        public string Description { get; set; } = string.Empty;

        public List<WorkoutHeartRate> WorkoutHeartRates { get; set; } = new();
    }
}