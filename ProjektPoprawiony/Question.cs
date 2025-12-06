using ProjektPoprawiony.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjektPoprawiony
{
    public class Question : IQuestion<Answer>
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public int Points { get; set; } = 1;

        private readonly List<Answer> _answers = new List<Answer>();
        public IReadOnlyCollection<Answer> Answers => _answers.AsReadOnly();

        // dla EF Core
        public int QuizId { get; set; }
        public Quiz? Quiz { get; set; }

        public Question() { }

        public Question(string text, int points = 1)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Treść pytania nie może być pusta.", nameof(text));

            if (points <= 0)
                throw new ArgumentOutOfRangeException(nameof(points), "Liczba punktów musi być dodatnia.");

            Text = text;
            Points = points;
        }

        public void AddAnswer(Answer answer)
        {
            if (answer is null)
                throw new ArgumentNullException(nameof(answer));

            _answers.Add(answer);
        }

        public override string ToString() => $"{Text} ({Points} pkt)";
    }
}
