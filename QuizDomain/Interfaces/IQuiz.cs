using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizDomain.Interfaces
{
    public interface IQuiz
    {
        int Id { get; }
        string Title { get; }
        string Description { get; }

        IReadOnlyList<IQuestion> Questions { get; }

        void AddQuestion(IQuestion question);
        int GetTotalPoints();
    }
}
