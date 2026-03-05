using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using ProjectTaskTracker.Application.Abstract;
using ProjectTaskTracker.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ProjectTaskTracker.Infrastructure.EfRepositories
{
    public class GenericRepository<T> : IRepository<T> where T : class
    {
        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;
        private readonly IUnitOfWork _unitOfWork;
        public GenericRepository(AppDbContext context, IUnitOfWork unitOfWork)
        {
            _context = context;
            _dbSet = _context.Set<T>();
            _unitOfWork = unitOfWork;
        }

        public async Task CreateAsync(T entity)
        {
           await _dbSet.AddAsync(entity);
           await _unitOfWork.SaveChangesAsync();
        }

        public Task DeleteAsync(T entity)
        {
          _dbSet.Remove(entity);
            return _unitOfWork.SaveChangesAsync();
        }

        public IQueryable<T> GetAll()=> _dbSet.AsNoTracking();
     

        public IQueryable<T> GetAllExpression(Expression<Func<T, bool>> predicate)=>_dbSet.Where(predicate).AsNoTracking();


        public async Task<T?> GetByIdAsync(int id)=>await _dbSet.FindAsync(id);


        public async Task UpdateAsync(T entity)
        {
           _dbSet.Update(entity);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
