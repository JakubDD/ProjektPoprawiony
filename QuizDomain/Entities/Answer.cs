using System;
using QuizDomain.Interfaces;

namespace QuizDomain.Entities
{
    public class Answer : IAnswer
    {
        // Wymagane przez EF Core
        protected Answer() { }

        public int Id { get; private set; }
        public string Text { get; private set; } = null;
        public bool IsCorrect { get; private set; }

        public Answer(string text, bool isCorrect)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Tekst odpowiedzi nie może być pusty.", nameof(text));

            Text = text;
            IsCorrect = isCorrect;
        }
    }
}
