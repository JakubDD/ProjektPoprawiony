using System.Windows;
using QuizWpf.ViewModels;

namespace QuizWpf
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
