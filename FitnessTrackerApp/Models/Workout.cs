using System;
using System.Collections.Generic;

namespace FitnessTrackerApp.Models
{
    public class Workout
    {
        public int WorkoutId { get; set; }

        public DateTime WorkoutDate { get; set; }

        public int DurationMinutes { get; set; }

        public int CaloriesBurned { get; set; }

        // FK
        public int UserId { get; set; }

        // Навигация
        public User User { get; set; } = null!;

        public WorkoutHeartRate WorkoutHeartRate { get; set; } = null!;

        public List<WorkoutExercise> WorkoutExercises { get; set; } = new();
    }
}