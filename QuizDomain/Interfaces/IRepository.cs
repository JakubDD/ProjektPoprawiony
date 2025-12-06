using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizDomain.Interfaces
{
    public interface IRepository<T> where T : class
    {
        IQueryable<T> Query();   // do LINQ (Where, OrderBy itd.)
        T GetById(int id);

        void Add(T entity);
        void Update(T entity);
        void Remove(T entity);

        int SaveChanges();
    }
}
