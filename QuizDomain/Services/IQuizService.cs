using QuizDomain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizDomain.Services
{
    public interface IQuizService
    {
        IEnumerable<Quiz> GetAllQuizzes();
        IEnumerable<Quiz> SearchQuizzes(string text);
        Quiz CreateSampleQuiz();   // np. do zainicjowania danych testowych
    }
}
