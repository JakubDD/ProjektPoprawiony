using ProjektPoprawiony.Interface;
using System;


namespace ProjektPoprawiony
{
    public class Answer : IAnswer
    {
        // EF Core będzie potrzebował set; więc zostawiamy public set;
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }

        // relacja do pytania
        public int QuestionId { get; set; }
        public Question? Question { get; set; }

        public Answer() { }

        public Answer(string text, bool isCorrect)
        {
            Text = text;
            IsCorrect = isCorrect;
        }

        public override string ToString() => $"{Text} ({(IsCorrect ? "OK" : "Źle")})";
    }
}
