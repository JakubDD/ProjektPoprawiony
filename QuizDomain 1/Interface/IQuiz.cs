using System;
using System.Collections.Generic;
using System.Text;
using QuizWpf;

namespace QuizDomain.Interface
{
    public interface IQuiz<TQuestion, TAnswer>
        where TQuestion : IQuestion<TAnswer>
        where TAnswer : IAnswer
    {
        int Id { get; }
        string Title { get; }
        string Description { get; }

        IReadOnlyCollection<TQuestion> Questions { get; }

        void AddQuestion(TQuestion question);
    }
}
