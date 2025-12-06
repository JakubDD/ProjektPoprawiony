using System;
using System.Collections.Generic;
using QuizDomain.Interfaces;

namespace QuizDomain.Entities
{
    public class Question : IQuestion
    {
        protected Question() { }

        private readonly List<Answer> _answers = new List<Answer>();

        // 🔹 DLA LOGIKI
        public IReadOnlyList<IAnswer> Answers => _answers.AsReadOnly();

        // 🔹 DLA EF CORE
        public ICollection<Answer> AnswerEntities => _answers;

        public int Id { get; private set; }
        public string Text { get; private set; } = null;
        public int Points { get; private set; }

        public Question(string text, int points = 1)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Treść pytania nie może być pusta.", nameof(text));

            if (points <= 0)
                throw new ArgumentOutOfRangeException(nameof(points), "Liczba punktów musi być dodatnia.");

            Text = text;
            Points = points;
        }

        public void AddAnswer(IAnswer answer)
        {
            if (answer is null)
                throw new ArgumentNullException(nameof(answer));

            _answers.Add((Answer)answer);
        }
    }
}