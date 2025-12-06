using QuizDomain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QuizDomain.Entities
{
    public class Quiz : IQuiz
    {
        protected Quiz() { }

        // Pole domenowe
        private readonly List<Question> _questions = new List<Question>();

        // 🔹 DLA LOGIKI (interfejs)
        public IReadOnlyList<IQuestion> Questions => _questions.AsReadOnly();

        // 🔹 DLA EF CORE – NAWIGACJA
        // Ważne: public i zwraca ICollection<Question>
        public ICollection<Question> QuestionEntities => _questions;

        public int Id { get; private set; }
        public string Title { get; private set; } = null;
        public string Description { get; private set; }

        public Quiz(string title, string description = null)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Tytuł quizu nie może być pusty.", nameof(title));

            Title = title;
            Description = description;
        }

        public void AddQuestion(IQuestion question)
        {
            if (question is null)
                throw new ArgumentNullException(nameof(question));

            _questions.Add((Question)question);
        }

        public int GetTotalPoints() => _questions.Sum(q => q.Points);
    }
}