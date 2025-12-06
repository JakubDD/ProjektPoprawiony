using QuizWpf;

using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;

namespace QuizWpf
{
    public partial class MainWindow : Window
    {
        private readonly QuizDbContext _context;
        private readonly QuizService _quizService;
        private List<Quiz> _quizzes = new List<Quiz>();

        public MainWindow()
        {
            InitializeComponent();

            _context = new QuizDbContext();
            _quizService = new QuizService(_context);

            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await InitializeAndLoadAsync();
        }

        private async Task InitializeAndLoadAsync()
        {
            // Tworzenie bazy i danych testowych
            await _quizService.InitializeDatabaseAsync();

            // Pobranie quizów
            _quizzes = await _quizService.GetAllQuizzesAsync();

            QuizListBox.ItemsSource = _quizzes;
        }

        private void QuizListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (QuizListBox.SelectedItem is Quiz selectedQuiz)
            {
                QuizDescriptionTextBlock.Text = selectedQuiz.Description;

                // Pokaż pytania
                QuestionListBox.ItemsSource = selectedQuiz.Questions;
                AnswerListBox.ItemsSource = null;
            }
            else
            {
                QuizDescriptionTextBlock.Text = string.Empty;
                QuestionListBox.ItemsSource = null;
                AnswerListBox.ItemsSource = null;
            }
        }

        private void QuestionListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (QuestionListBox.SelectedItem is Question selectedQuestion)
            {
                AnswerListBox.ItemsSource = selectedQuestion.Answers;
            }
            else
            {
                AnswerListBox.ItemsSource = null;
            }
        }
    }
}
