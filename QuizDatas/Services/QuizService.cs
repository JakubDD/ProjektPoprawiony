using System.Collections.Generic;
using System.Linq;
using QuizDomain.Entities;
using QuizDomain.Interfaces;
using QuizDomain.Services;

namespace QuizData.Services
{
    public class QuizService : IQuizService
    {
        private readonly IRepository<Quiz> _quizRepository;

        public QuizService(IRepository<Quiz> quizRepository)
        {
            _quizRepository = quizRepository;
        }

        public IEnumerable<Quiz> GetAllQuizzes()
        {
            // LINQ – pobierz wszystkie
            return _quizRepository
                .Query()
                .ToList();
        }

        public IEnumerable<Quiz> SearchQuizzes(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return GetAllQuizzes();

            // LINQ – filtrowanie po tytule/opisie
            text = text.ToLower();
            return _quizRepository
                .Query()
                .Where(q => q.Title.ToLower().Contains(text)
                         || (q.Description != null && q.Description.ToLower().Contains(text)))
                .ToList();
        }

        public Quiz CreateSampleQuiz()
        {
            var quiz = new Quiz("Quiz z OOP", "Podstawy programowania obiektowego");

            var q1 = new Question("Co oznacza skrót OOP?", 1);
            q1.AddAnswer(new Answer("Object-Oriented Programming", true));
            q1.AddAnswer(new Answer("Only One Process", false));
            q1.AddAnswer(new Answer("Open Operational Protocol", false));

            quiz.AddQuestion(q1);

            _quizRepository.Add(quiz);
            _quizRepository.SaveChanges();

            return quiz;
        }
    }
}