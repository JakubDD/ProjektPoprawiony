using System;
using System.Collections.Generic;
using System.Text;

namespace ProjektPoprawiony.Interface
{
    public interface IAnswer
    {
        int Id { get; }
        string Text { get; }
        bool IsCorrect { get; }
    }
}
