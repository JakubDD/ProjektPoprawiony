using System.Linq;
using Microsoft.EntityFrameworkCore;
using QuizDomain.Interfaces;
using QuizData.Db;

namespace QuizData.Repositories
{
    public class EfRepository<T> : IRepository<T> where T : class
    {
        private readonly QuizDbContext _context;
        private readonly DbSet<T> _set;

        public EfRepository(QuizDbContext context)
        {
            _context = context;
            _set = _context.Set<T>();
        }

        public IQueryable<T> Query() => _set.AsQueryable();

        public T GetById(int id) => _set.Find(id);

        public void Add(T entity) => _set.Add(entity);

        public void Update(T entity) => _set.Update(entity);

        public void Remove(T entity) => _set.Remove(entity);

        public int SaveChanges() => _context.SaveChanges();
    }
}
