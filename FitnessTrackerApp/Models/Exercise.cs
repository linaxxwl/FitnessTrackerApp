using System.Collections.Generic;

namespace FitnessTrackerApp.Models
{
    public class Exercise
    {
        public int ExerciseId { get; set; }

        public string ExerciseName { get; set; } = string.Empty;

        public string MuscleGroup { get; set; } = string.Empty;

        public int DefaultReps { get; set; }

        public int DefaultSets { get; set; }

        // Связи
        public List<WorkoutExercise> WorkoutExercises { get; set; } = new();

        public List<Progress> ProgressRecords { get; set; } = new();
    }
}