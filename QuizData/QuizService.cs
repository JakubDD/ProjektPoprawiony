using Microsoft.EntityFrameworkCore;
using QuizDomain;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QuizData
{
    public class QuizService
    {
        private readonly QuizDbContext _context;
        private readonly IRepository<Quiz> _quizRepository;

        public QuizService(QuizDbContext context)
        {
            _context = context;
            _quizRepository = new Repository<Quiz>(_context);
        }

        /// <summary>
        /// Tworzy bazę jeśli nie istnieje i wypełnia przykładowym quizem.
        /// </summary>
        public async Task InitializeDatabaseAsync()
        {
            await _context.Database.EnsureCreatedAsync();

            if (await _context.Quizzes.AnyAsync())
                return;

            var quiz = new Quiz("Quiz z OOP", "Podstawy programowania obiektowego");

            var q1 = new Question("Co oznacza skrót OOP?", 1);
            q1.AddAnswer(new Answer("Object-Oriented Programming", true));
            q1.AddAnswer(new Answer("Only One Process", false));
            q1.AddAnswer(new Answer("Open Operational Protocol", false));

            var q2 = new Question("Który z poniższych NIE jest filarem OOP?", 1);
            q2.AddAnswer(new Answer("Dziedziczenie", false));
            q2.AddAnswer(new Answer("Polimorfizm", false));
            q2.AddAnswer(new Answer("Hermetyzacja", false));
            q2.AddAnswer(new Answer("Kompilacja", true));

            quiz.AddQuestion(q1);
            quiz.AddQuestion(q2);

            // powiązanie relacji dla EF
            foreach (var question in quiz.Questions)
            {
                question.Quiz = quiz;
                foreach (var answer in question.Answers)
                {
                    answer.Question = question;
                }
            }

            await _quizRepository.AddAsync(quiz);
        }

        /// <summary>
        /// Zwraca wszystkie quizy z pytaniami i odpowiedziami (Include + LINQ).
        /// </summary>
        public async Task<List<Quiz>> GetAllQuizzesAsync()
        {
            return await _context.Quizzes
                .Include(q => q.Questions)
                    .ThenInclude(q => q.Answers)
                .OrderBy(q => q.Title)  // LINQ
                .ToListAsync();
        }

        /// <summary>
        /// Filtruje quizy po fragmencie tytułu (LINQ + Contains).
        /// </summary>
        public async Task<List<Quiz>> FindQuizzesByTitleAsync(string titlePart)
        {
            return await _context.Quizzes
                .Where(q => q.Title.Contains(titlePart))
                .OrderBy(q => q.Title)
                .ToListAsync();
        }

        /// <summary>
        /// Zwraca quiz po id z całym drzewem pytań i odpowiedzi.
        /// </summary>
        public async Task<Quiz?> GetQuizByIdAsync(int id)
        {
            return await _context.Quizzes
                .Include(q => q.Questions)
                    .ThenInclude(q => q.Answers)
                .FirstOrDefaultAsync(q => q.Id == id);
        }

        /// <summary>
        /// Dodaje nowy quiz.
        /// </summary>
        public async Task AddQuizAsync(Quiz quiz)
        {
            await _quizRepository.AddAsync(quiz);
        }

        /// <summary>
        /// Aktualizuje istniejący quiz.
        /// </summary>
        public async Task UpdateQuizAsync(Quiz quiz)
        {
            await _quizRepository.UpdateAsync(quiz);
        }

        /// <summary>
        /// Usuwa quiz.
        /// </summary>
        public async Task DeleteQuizAsync(int id)
        {
            await _quizRepository.DeleteAsync(id);
        }
    }
}
