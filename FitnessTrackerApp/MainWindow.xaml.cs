using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using FitnessTrackerApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace FitnessTrackerApp
{
    public partial class MainWindow : Window
    {
        public MainWindow(Account account)
        {
            InitializeComponent();

            DataContext =
                new MainViewModel(account);
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var login = new Views.LoginWindow();
            login.Show();
            Close();
        }

        // Только цифры
        private void NumberOnly(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^[0-9]+$");
        }

        // Только буквы, пробел и дефис
        private void LettersOnly(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^[а-яА-ЯёЁa-zA-Z\s-]+$");
        }
    }
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly FitnessTrackerContext _context;
        private Account _currentAccount = null!;

        private ObservableCollection<User> _users = new();
        private ObservableCollection<Workout> _workouts = new();
        private ObservableCollection<Exercise> _exercises = new();

        private User _selectedUser = null!;
        private Workout _selectedWorkout = null!;
        private Exercise _selectedExercise = null!;

        private User? _analysisUser;
        private string _analysisResult = "";

        public MainViewModel(Account account)
        {
            _currentAccount = account;

            _context = new FitnessTrackerContext();

            _context.Database.EnsureCreated();

            LoadData();

            SelectedUser = new User
            {
                BirthDate = DateTime.Today
            };

            SelectedWorkout = new Workout
            {
                WorkoutDate = DateTime.Today
            };

            SelectedExercise = new Exercise();

            AddUserCommand = new RelayCommand(AddUser);

            UpdateUserCommand = new RelayCommand(UpdateUser);

            DeleteUserCommand = new RelayCommand(DeleteUser);

            ClearUserFormCommand =
                new RelayCommand(ClearUserForm);

            AddWorkoutCommand =
                new RelayCommand(AddWorkout);

            UpdateWorkoutCommand =
                new RelayCommand(UpdateWorkout);

            DeleteWorkoutCommand =
                new RelayCommand(DeleteWorkout);

            ClearWorkoutFormCommand =
                new RelayCommand(ClearWorkoutForm);

            AddExerciseCommand =
                new RelayCommand(AddExercise);

            UpdateExerciseCommand =
                new RelayCommand(UpdateExercise);

            DeleteExerciseCommand =
                new RelayCommand(DeleteExercise);

            ClearExerciseFormCommand =
                new RelayCommand(ClearExerciseForm);

            GenerateAnalysisCommand =
                new RelayCommand(GenerateAnalysis);
        }

        #region Collections

        public ObservableCollection<User> Users
        {
            get => _users;
            set { _users = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Workout> Workouts
        {
            get => _workouts;
            set { _workouts = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Exercise> Exercises
        {
            get => _exercises;
            set { _exercises = value; OnPropertyChanged(); }
        }

        #endregion

        #region Selected

        public User SelectedUser
        {
            get => _selectedUser;
            set
            {
                _selectedUser = value;

                OnPropertyChanged();
                OnPropertyChanged(nameof(UserBMI));
                OnPropertyChanged(nameof(UserEfficiency));
            }
        }

        public Workout SelectedWorkout
        {
            get => _selectedWorkout;
            set
            {
                _selectedWorkout = value;
                OnPropertyChanged();
            }
        }

        public Exercise SelectedExercise
        {
            get => _selectedExercise;
            set
            {
                _selectedExercise = value;
                OnPropertyChanged();
            }
        }

        #endregion

        #region Commands

        public ICommand AddUserCommand { get; }
        public ICommand UpdateUserCommand { get; }
        public ICommand DeleteUserCommand { get; }
        public ICommand ClearUserFormCommand { get; }

        public ICommand AddWorkoutCommand { get; }
        public ICommand UpdateWorkoutCommand { get; }
        public ICommand DeleteWorkoutCommand { get; }
        public ICommand ClearWorkoutFormCommand { get; }

        public ICommand AddExerciseCommand { get; }
        public ICommand UpdateExerciseCommand { get; }
        public ICommand DeleteExerciseCommand { get; }
        public ICommand ClearExerciseFormCommand { get; }

        public ICommand GenerateAnalysisCommand { get; }

        #endregion

        #region LOAD

        private void LoadData()
        {
            _context.Users.Load();
            Users = _context.Users.Local.ToObservableCollection();

            _context.Workouts.Include(w => w.User).Load();
            Workouts = _context.Workouts.Local.ToObservableCollection();

            _context.Exercises.Load();
            Exercises = _context.Exercises.Local.ToObservableCollection();
        }

        private void Refresh()
        {
            LoadData();

            OnPropertyChanged(nameof(UserCount));
            OnPropertyChanged(nameof(WorkoutCount));
            OnPropertyChanged(nameof(ExerciseCount));
            OnPropertyChanged(nameof(TotalCalories));

            OnPropertyChanged(nameof(MaxCaloriesWorkout));
            OnPropertyChanged(nameof(AverageWorkoutDuration));
            OnPropertyChanged(nameof(AverageCalories));
            OnPropertyChanged(nameof(MostActiveUser));
        }

        #endregion

        #region STATS

        public int UserCount => Users?.Count ?? 0;
        public int WorkoutCount => Workouts?.Count ?? 0;
        public int ExerciseCount => Exercises?.Count ?? 0;

        public int TotalCalories =>
            Workouts?.Sum(w => w.CaloriesBurned) ?? 0;

        public string UserBMI
        {
            get
            {
                if (SelectedUser == null)
                    return "";

                if (SelectedUser.HeightCm <= 0)
                    return "";

                double height = SelectedUser.HeightCm / 100.0;

                double bmi =
                    (double)SelectedUser.WeightKg /
                    (height * height);

                return bmi.ToString("F1");
            }
        }

        public string MaxCaloriesWorkout
        {
            get
            {
                if (!Workouts.Any())
                    return "Нет данных";

                var workout = Workouts
                    .OrderByDescending(w => w.CaloriesBurned)
                    .First();

                return workout.CaloriesBurned + " ккал";
            }
        }
        public string AverageWorkoutDuration
        {
            get
            {
                if (!Workouts.Any())
                    return "Нет данных";

                return Workouts
                    .Average(w => w.DurationMinutes)
                    .ToString("F0") + " мин";
            }
        }

        public string AverageCalories
        {
            get
            {
                if (!Workouts.Any())
                    return "Нет данных";

                return Workouts
                    .Average(w => w.CaloriesBurned)
                    .ToString("F0") + " ккал";
            }
        }

        public string MostActiveUser
        {
            get
            {
                if (!Workouts.Any())
                    return "Нет данных";

                var userId = Workouts
                    .GroupBy(w => w.UserId)
                    .OrderByDescending(g => g.Count())
                    .First()
                    .Key;

                var user = Users
                    .FirstOrDefault(u => u.UserId == userId);

                return user?.FullName ?? "";
            }
        }

        public string MostEfficientUser
        {
            get
            {
                var result = Workouts
                    .Where(w => w.DurationMinutes > 0)
                    .GroupBy(w => w.UserId)
                    .Select(g => new
                    {
                        UserId = g.Key,
                        Efficiency = g.Average(w => (double)w.CaloriesBurned / w.DurationMinutes)
                    })
                    .OrderByDescending(x => x.Efficiency)
                    .FirstOrDefault();

                if (result == null)
                    return "Нет данных";

                var user = Users.FirstOrDefault(u => u.UserId == result.UserId);

                return $"{user?.FullName} ({result.Efficiency:F2} ккал/мин)";
            }
        }

        public string UserEfficiency
        {
            get
            {
                if (SelectedUser == null)
                    return "";

                var userWorkouts = Workouts
                    .Where(w => w.UserId == SelectedUser.UserId && w.DurationMinutes > 0)
                    .ToList();

                if (!userWorkouts.Any())
                    return "Нет данных";

                double efficiency = userWorkouts
                    .Average(w => (double)w.CaloriesBurned / w.DurationMinutes);

                return efficiency.ToString("F2") + " ккал/мин";
            }
        }

        public User? AnalysisUser
        {
            get => _analysisUser;
            set
            {
                _analysisUser = value;
                OnPropertyChanged();
            }
        }

        public string AnalysisResult
        {
            get => _analysisResult;
            set
            {
                _analysisResult = value;
                OnPropertyChanged();
            }
        }

        #endregion

        #region USERS

        private void AddUser()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(SelectedUser.FullName))
                {
                    MessageBox.Show("Введите ФИО пользователя");
                    return;
                }

                if (SelectedUser.WeightKg <= 0)
                {
                    MessageBox.Show("Введите корректный вес");
                    return;
                }

                if (SelectedUser.HeightCm <= 0)
                {
                    MessageBox.Show("Введите корректный рост");
                    return;
                }

                _context.Users.Add(SelectedUser);
                _context.SaveChanges();
                OnPropertyChanged(nameof(UserBMI));

                Refresh();

                MessageBox.Show("Пользователь добавлен");

                ClearUserForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void UpdateUser()
        {
            try
            {
                _context.SaveChanges();
                OnPropertyChanged(nameof(UserBMI));
                Refresh();

                MessageBox.Show("Данные пользователя обновлены");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DeleteUser()
        {
            try
            {
                if (SelectedUser == null || SelectedUser.UserId <= 0)
                {
                    MessageBox.Show("Выберите пользователя.");
                    return;
                }

                var res = MessageBox.Show(
                    "Удалить пользователя?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (res != MessageBoxResult.Yes)
                    return;

                var user = _context.Users
                    .FirstOrDefault(u => u.UserId == SelectedUser.UserId);

                if (user == null)
                {
                    MessageBox.Show("Пользователь не найден.");
                    return;
                }

                _context.Users.Remove(user);
                _context.SaveChanges();

                Refresh();
                ClearUserForm();

                MessageBox.Show("Пользователь удалён");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ClearUserForm()
        {
            SelectedUser = new User { BirthDate = DateTime.Today };
        }

        #endregion

        #region WORKOUTS

        private void AddWorkout()
        {
            try
            {
                if (SelectedWorkout.UserId == 0)
                {
                    MessageBox.Show("Выберите пользователя");
                    return;
                }

                if (SelectedWorkout.DurationMinutes <= 0)
                {
                    MessageBox.Show("Введите длительность тренировки");
                    return;
                }

                if (SelectedWorkout.CaloriesBurned <= 0)
                {
                    MessageBox.Show("Введите количество калорий");
                    return;
                }

                _context.Workouts.Add(SelectedWorkout);
                _context.SaveChanges();

                Refresh();

                MessageBox.Show("Тренировка добавлена");

                ClearWorkoutForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void UpdateWorkout()
        {
            try
            {
                _context.SaveChanges();
                Refresh();

                MessageBox.Show("Тренировка обновлена");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DeleteWorkout()
        {
            try
            {
                if (SelectedWorkout == null || SelectedWorkout.WorkoutId <= 0)
                {
                    MessageBox.Show("Выберите тренировку из таблицы.");
                    return;
                }

                var res = MessageBox.Show(
                    "Удалить тренировку?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (res != MessageBoxResult.Yes)
                    return;

                var workout = _context.Workouts
                    .FirstOrDefault(w => w.WorkoutId == SelectedWorkout.WorkoutId);

                if (workout == null)
                {
                    MessageBox.Show("Тренировка не найдена.");
                    return;
                }

                _context.Workouts.Remove(workout);
                _context.SaveChanges();

                Refresh();
                ClearWorkoutForm();

                MessageBox.Show("Тренировка удалена");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ClearWorkoutForm()
        {
            SelectedWorkout = new Workout { WorkoutDate = DateTime.Today };
        }

        #endregion

        #region EXERCISES

        private void AddExercise()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(SelectedExercise.ExerciseName))
                {
                    MessageBox.Show("Введите название упражнения");
                    return;
                }

                if (SelectedExercise.DefaultReps <= 0)
                {
                    MessageBox.Show("Введите количество повторов");
                    return;
                }

                if (SelectedExercise.DefaultSets <= 0)
                {
                    MessageBox.Show("Введите количество подходов");
                    return;
                }

                _context.Exercises.Add(SelectedExercise);
                _context.SaveChanges();

                Refresh();

                MessageBox.Show("Упражнение добавлено");

                ClearExerciseForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void UpdateExercise()
        {
            try
            {
                _context.SaveChanges();
                Refresh();

                MessageBox.Show("Упражнение обновлено");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void GenerateAnalysis()
        {
            if (AnalysisUser == null)
            {
                MessageBox.Show("Выберите пользователя");
                return;
            }

            var userWorkouts = Workouts
                .Where(w => w.UserId == AnalysisUser.UserId)
                .ToList();

            double bmi = 0;

            if (AnalysisUser.HeightCm > 0)
            {
                double height = (double)AnalysisUser.HeightCm / 100.0;

                bmi =
                    (double)AnalysisUser.WeightKg /
                    (height * height);
            }

            // если тренировок нет
            if (!userWorkouts.Any())
            {
                AnalysisWorkoutCount = 0;
                AnalysisTotalCalories = 0;
                AnalysisAverageCalories = 0;
                AnalysisAverageDuration = 0;

                AnalysisBMI = Math.Round(bmi, 1);

                ActivityLevel = "Нет тренировок";

                return;
            }

            double totalCalories = userWorkouts.Sum(w => w.CaloriesBurned);
            double avgCalories = userWorkouts.Average(w => w.CaloriesBurned);
            double avgDuration = userWorkouts.Average(w => w.DurationMinutes);

            AnalysisWorkoutCount = userWorkouts.Count;
            AnalysisTotalCalories = totalCalories;
            AnalysisAverageCalories = avgCalories;
            AnalysisAverageDuration = avgDuration;
            AnalysisBMI = Math.Round(bmi, 1);

            ActivityLevel =
                userWorkouts.Count >= 10 ? "Высокая" :
                userWorkouts.Count >= 5 ? "Средняя" :
                "Низкая";
        }

        private int _analysisWorkoutCount;
        public int AnalysisWorkoutCount
        {
            get => _analysisWorkoutCount;
            set
            {
                _analysisWorkoutCount = value;
                OnPropertyChanged();
            }
        }

        private double _analysisTotalCalories;
        public double AnalysisTotalCalories
        {
            get => _analysisTotalCalories;
            set
            {
                _analysisTotalCalories = value;
                OnPropertyChanged();
            }
        }

        private double _analysisAverageCalories;
        public double AnalysisAverageCalories
        {
            get => _analysisAverageCalories;
            set
            {
                _analysisAverageCalories = value;
                OnPropertyChanged();
            }
        }

        private double _analysisAverageDuration;
        public double AnalysisAverageDuration
        {
            get => _analysisAverageDuration;
            set
            {
                _analysisAverageDuration = value;
                OnPropertyChanged();
            }
        }

        private double _analysisBMI;
        public double AnalysisBMI
        {
            get => _analysisBMI;
            set
            {
                _analysisBMI = value;
                OnPropertyChanged();
            }
        }

        private string _activityLevel = "";
        public string ActivityLevel
        {
            get => _activityLevel;
            set
            {
                _activityLevel = value;
                OnPropertyChanged();
            }
        }

        private void DeleteExercise()
        {
            try
            {
                if (SelectedExercise == null || SelectedExercise.ExerciseId <= 0)
                {
                    MessageBox.Show("Выберите упражнение.");
                    return;
                }

                var res = MessageBox.Show(
                    "Удалить упражнение?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (res != MessageBoxResult.Yes)
                    return;

                var exercise = _context.Exercises
                    .FirstOrDefault(e => e.ExerciseId == SelectedExercise.ExerciseId);

                if (exercise == null)
                {
                    MessageBox.Show("Упражнение не найдено.");
                    return;
                }

                _context.Exercises.Remove(exercise);
                _context.SaveChanges();

                Refresh();
                ClearExerciseForm();

                MessageBox.Show("Упражнение удалено");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ClearExerciseForm()
        {
            SelectedExercise = new Exercise();
        }

        #endregion

        #region INotify

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null!)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        #endregion
    }
}

public class RelayCommand : ICommand
{
    private readonly Action _execute;
    private readonly Func<bool>? _canExecute;

    public RelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public bool CanExecute(object? parameter)
        => _canExecute == null || _canExecute();

    public void Execute(object? parameter)
        => _execute();

    public event EventHandler? CanExecuteChanged
    {
        add { CommandManager.RequerySuggested += value; }
        remove { CommandManager.RequerySuggested -= value; }
    }
}