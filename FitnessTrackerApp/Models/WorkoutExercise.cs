using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessTrackerApp.Models
{
    public class WorkoutExercise
    {
        public int WorkoutExerciseId { get; set; }

        public int ActualReps { get; set; }

        public int ActualSets { get; set; }

        public decimal WeightUsedKg { get; set; }


        // FK
        public int WorkoutId { get; set; }

        public int ExerciseId { get; set; }

        public Workout Workout { get; set; }

        public Exercise Exercise { get; set; }
    }
}