using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagementSystem.Application.Interfaces
{
    public interface IGeneralRepository<T>
    {
        public IQueryable<T> GetAll();
        public T GetById(int id);
        public T GetByIdWithTracking(int id);
        public void Delete(int id);
        public void Add(T entity);
        public void Update(T entity);
        public bool IsExist(int id);
    }
}
