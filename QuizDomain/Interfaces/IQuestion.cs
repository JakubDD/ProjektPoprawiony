using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace QuizDomain.Interfaces
{
    public interface IQuestion
    {
        int Id { get; }
        string Text { get; }
        int Points { get; }

        IReadOnlyList<IAnswer> Answers { get; }

        void AddAnswer(IAnswer answer);
    }
}
