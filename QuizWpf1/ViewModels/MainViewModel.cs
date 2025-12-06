using QuizData.Db;
using QuizData.Repositories;
using QuizData.Services;
using QuizDomain.Entities;
using QuizDomain.Interfaces;
using QuizDomain.Services;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace QuizWpf.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IQuizService _quizService;

        public ObservableCollection<Quiz> Quizzes { get; } = new ObservableCollection<Quiz>();

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (value != _searchText)
                {
                    _searchText = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand LoadAllCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand CreateSampleCommand { get; }

        public MainViewModel()
        {
            // Tu tworzysz "ręcznie" zależności
            var dbContext = new QuizDbContext();
            IRepository<Quiz> quizRepository = new EfRepository<Quiz>(dbContext);
            _quizService = new QuizService(quizRepository);

            LoadAllCommand = new RelayCommand(_ => LoadAll());
            SearchCommand = new RelayCommand(_ => Search());
            CreateSampleCommand = new RelayCommand(_ => CreateSample());
        }

        private void LoadAll()
        {
            Quizzes.Clear();
            foreach (var quiz in _quizService.GetAllQuizzes())
                Quizzes.Add(quiz);
        }

        private void Search()
        {
            Quizzes.Clear();
            foreach (var quiz in _quizService.SearchQuizzes(SearchText))
                Quizzes.Add(quiz);
        }

        private void CreateSample()
        {
            _quizService.CreateSampleQuiz();
            LoadAll();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    // Prosta implementacja ICommand
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Predicate<object> _canExecute;

        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute?.Invoke(parameter) ?? true;

        public void Execute(object parameter) => _execute(parameter);

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    


    }
}