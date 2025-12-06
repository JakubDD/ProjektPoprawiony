using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizDomain.Interfaces
{
    public interface IAnswer
    {
        int Id { get; }
        string Text { get; }
        bool IsCorrect { get; }
    }
}
