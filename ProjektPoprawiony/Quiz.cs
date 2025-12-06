using ProjektPoprawiony.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjektPoprawiony
{
    public class Quiz : IQuiz<Question, Answer>
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        private readonly List<Question> _questions = new List<Question>();
        public IReadOnlyCollection<Question> Questions => _questions.AsReadOnly();

        public Quiz() { }

        public Quiz(string title, string description)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Tytuł nie może być pusty.", nameof(title));

            Title = title;
            Description = description;
        }

        public void AddQuestion(Question question)
        {
            if (question is null)
                throw new ArgumentNullException(nameof(question));

            _questions.Add(question);
        }

        public override string ToString() => Title;
    }
}
