using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessTrackerApp.Models
{
    public class WorkoutHeartRate
    {
        public int WorkoutHeartRateId { get; set; }

        public int AvgHeartRate { get; set; }

        public int MaxHeartRate { get; set; }


        // FK
        public int WorkoutId { get; set; }

        public int ZoneId { get; set; }

        public Workout Workout { get; set; }

        public HeartRateZone Zone { get; set; }
    }
}