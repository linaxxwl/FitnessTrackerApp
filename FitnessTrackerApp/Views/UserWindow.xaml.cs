using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using FitnessTrackerApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessTrackerApp.Views
{
    public partial class UserWindow : Window
    {
        public UserWindow(Account account)
        {
            InitializeComponent();
            DataContext = new UserViewModel(account);

            HeaderUserName.Text = account.FullName;
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var login = new LoginWindow();
            login.Show();
            Close();
        }

        private void NumberOnly(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^[0-9]+$");
        }
    }


    public class UserViewModel : INotifyPropertyChanged
    {
        private readonly FitnessTrackerContext _context;
        private readonly Account _account;

        private User _myUser = null!;
        private Workout _selectedWorkout = null!;
        private ObservableCollection<Workout> _myWorkouts = new();
        private ObservableCollection<Exercise> _exercises = new();

        public UserViewModel(Account account)
        {
            _account = account;
            _context = new FitnessTrackerContext();
            _context.Database.EnsureCreated();

            LoadData();

            SelectedWorkout = new Workout { WorkoutDate = DateTime.Today };

            SaveProfileCommand   = new RelayCommand(SaveProfile);
            AddWorkoutCommand    = new RelayCommand(AddWorkout);
            UpdateWorkoutCommand = new RelayCommand(UpdateWorkout);
            DeleteWorkoutCommand = new RelayCommand(DeleteWorkout);
            ClearWorkoutCommand  = new RelayCommand(ClearWorkout);
            GenerateAnalysisCommand = new RelayCommand(GenerateAnalysis);

            GenerateAnalysis();
        }


        private void LoadData()
        {
            // Профиль пользователя
            var user = _context.Users.FirstOrDefault(u => u.UserId == _account.UserId);

            if (user == null)
            {
                user = new User
                {
                    FullName  = _account.FullName,
                    BirthDate = DateTime.Today,
                    WeightKg  = 0,
                    HeightCm  = 0
                };
                _context.Users.Add(user);

                _account.UserId = user.UserId;
                _context.SaveChanges();
            }

            MyUser = user;

            // Только тренировки этого пользователя
            _context.Workouts
                .Where(w => w.UserId == MyUser.UserId)
                .Load();

            MyWorkouts = new ObservableCollection<Workout>(
                _context.Workouts.Local
                    .Where(w => w.UserId == MyUser.UserId)
                    .ToList());

            // Упражнения — только просмотр
            _context.Exercises.Load();
            Exercises = _context.Exercises.Local.ToObservableCollection();
        }

        private void Refresh()
        {
            // Перезагружаем тренировки
            var workouts = _context.Workouts
                .Where(w => w.UserId == MyUser.UserId)
                .ToList();

            MyWorkouts = new ObservableCollection<Workout>(workouts);

            OnPropertyChanged(nameof(MyBMI));
            GenerateAnalysis();
        }

        public User MyUser
        {
            get => _myUser;
            set { _myUser = value; OnPropertyChanged(); OnPropertyChanged(nameof(MyBMI)); }
        }

        public ObservableCollection<Workout> MyWorkouts
        {
            get => _myWorkouts;
            set { _myWorkouts = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Exercise> Exercises
        {
            get => _exercises;
            set { _exercises = value; OnPropertyChanged(); }
        }

        public Workout SelectedWorkout
        {
            get => _selectedWorkout;
            set { _selectedWorkout = value; OnPropertyChanged(); }
        }

        public string MyBMI
        {
            get
            {
                if (MyUser == null || MyUser.HeightCm <= 0 || MyUser.WeightKg <= 0)
                    return "—";
                double h = MyUser.HeightCm / 100.0;
                double bmi = (double)MyUser.WeightKg / (h * h);
                return bmi.ToString("F1");
            }
        }

        private int _analysisWorkoutCount;
        public int AnalysisWorkoutCount
        {
            get => _analysisWorkoutCount;
            set { _analysisWorkoutCount = value; OnPropertyChanged(); }
        }

        private double _analysisTotalCalories;
        public double AnalysisTotalCalories
        {
            get => _analysisTotalCalories;
            set { _analysisTotalCalories = value; OnPropertyChanged(); }
        }

        private double _analysisAverageCalories;
        public double AnalysisAverageCalories
        {
            get => _analysisAverageCalories;
            set { _analysisAverageCalories = value; OnPropertyChanged(); }
        }

        private double _analysisAverageDuration;
        public double AnalysisAverageDuration
        {
            get => _analysisAverageDuration;
            set { _analysisAverageDuration = value; OnPropertyChanged(); }
        }

        private double _analysisBMI;
        public double AnalysisBMI
        {
            get => _analysisBMI;
            set { _analysisBMI = value; OnPropertyChanged(); }
        }

        private string _activityLevel = "—";
        public string ActivityLevel
        {
            get => _activityLevel;
            set { _activityLevel = value; OnPropertyChanged(); }
        }

        private string _bmiCategory = "";
        public string BMICategory
        {
            get => _bmiCategory;
            set { _bmiCategory = value; OnPropertyChanged(); }
        }

        public ICommand SaveProfileCommand   { get; }
        public ICommand AddWorkoutCommand    { get; }
        public ICommand UpdateWorkoutCommand { get; }
        public ICommand DeleteWorkoutCommand { get; }
        public ICommand ClearWorkoutCommand  { get; }
        public ICommand GenerateAnalysisCommand { get; }

        private void SaveProfile()
        {
            try
            {
                if (MyUser.WeightKg <= 0)
                {
                    MessageBox.Show("Введите корректный вес");
                    return;
                }
                if (MyUser.HeightCm <= 0)
                {
                    MessageBox.Show("Введите корректный рост");
                    return;
                }

                _context.SaveChanges();
                OnPropertyChanged(nameof(MyBMI));
                MessageBox.Show("Профиль сохранён!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void AddWorkout()
        {
            try
            {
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

                SelectedWorkout.UserId = MyUser.UserId;

                _context.Workouts.Add(SelectedWorkout);
                _context.SaveChanges();

                Refresh();
                ClearWorkout();
                MessageBox.Show("Тренировка добавлена!");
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
                if (SelectedWorkout == null || SelectedWorkout.WorkoutId <= 0)
                {
                    MessageBox.Show("Выберите тренировку из таблицы");
                    return;
                }
                _context.SaveChanges();
                Refresh();
                MessageBox.Show("Тренировка обновлена!");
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
                    MessageBox.Show("Выберите тренировку из таблицы");
                    return;
                }

                var res = MessageBox.Show("Удалить тренировку?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (res != MessageBoxResult.Yes) return;

                var w = _context.Workouts.FirstOrDefault(x => x.WorkoutId == SelectedWorkout.WorkoutId);
                if (w == null) { MessageBox.Show("Тренировка не найдена"); return; }

                _context.Workouts.Remove(w);
                _context.SaveChanges();

                Refresh();
                ClearWorkout();
                MessageBox.Show("Тренировка удалена!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ClearWorkout()
        {
            SelectedWorkout = new Workout { WorkoutDate = DateTime.Today };
        }

        private void GenerateAnalysis()
        {
            var workouts = _context.Workouts
                .Where(w => w.UserId == MyUser.UserId)
                .ToList();

            double bmi = 0;
            if (MyUser.HeightCm > 0 && MyUser.WeightKg > 0)
            {
                double h = (double)MyUser.HeightCm / 100.0;
                bmi = (double)MyUser.WeightKg / (h * h);
            }

            AnalysisBMI = Math.Round(bmi, 1);

            BMICategory = bmi switch
            {
                > 0 and < 18.5 => "Недостаточный вес",
                >= 18.5 and < 25.0 => "Норма",
                >= 25.0 and < 30.0 => "Избыточный вес",
                >= 30.0 => "Ожирение",
                _ => "Заполните профиль"
            };

            if (!workouts.Any())
            {
                AnalysisWorkoutCount    = 0;
                AnalysisTotalCalories   = 0;
                AnalysisAverageCalories = 0;
                AnalysisAverageDuration = 0;
                ActivityLevel           = "Нет тренировок";
                return;
            }

            AnalysisWorkoutCount    = workouts.Count;
            AnalysisTotalCalories   = workouts.Sum(w => w.CaloriesBurned);
            AnalysisAverageCalories = Math.Round(workouts.Average(w => w.CaloriesBurned), 1);
            AnalysisAverageDuration = Math.Round(workouts.Average(w => w.DurationMinutes), 1);

            ActivityLevel = workouts.Count >= 10 ? "Высокая" :
                            workouts.Count >= 5  ? "Средняя" :
                                                   "Низкая";
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null!)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
