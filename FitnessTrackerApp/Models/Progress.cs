using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessTrackerApp.Models
{
    public class Progress
    {
        public int ProgressId { get; set; }

        public DateTime RecordDate { get; set; }

        public decimal MaxWeightKg { get; set; }

        public int MaxReps { get; set; }


        // FK
        public int UserId { get; set; }

        public int ExerciseId { get; set; }


        // Навигация
        public User User { get; set; }

        public Exercise Exercise { get; set; }
    }
}