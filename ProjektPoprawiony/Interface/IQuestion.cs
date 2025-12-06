using System;
using System.Collections.Generic;
using System.Text;

namespace ProjektPoprawiony.Interface
{
    public interface IQuestion<TAnswer>
       where TAnswer : IAnswer
    {
        int Id { get; }
        string Text { get; }
        int Points { get; }

        IReadOnlyCollection<TAnswer> Answers { get; }

        void AddAnswer(TAnswer answer);
    }
}
