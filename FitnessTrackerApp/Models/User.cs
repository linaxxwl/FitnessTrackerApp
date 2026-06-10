using System;
using System.Collections.Generic;

namespace FitnessTrackerApp.Models
{
    public class User
    {
        public int UserId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public DateTime BirthDate { get; set; }

        public decimal WeightKg { get; set; }

        public int HeightCm { get; set; }

        // Связи
        public List<Workout> Workouts { get; set; } = new();

        public List<Progress> ProgressRecords { get; set; } = new();
    }
}