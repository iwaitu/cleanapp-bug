using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanApp.Infrastructure
{
    public interface IUnitOfWork<TContext> : IDisposable where TContext : DbContext
    {
        void BeginTransaction();
        void AddEntity<TEntity>(TEntity entity) where TEntity : class;
        Task<bool> CommitAsync();
        Task<TEntity?> FindByIdAsync<TEntity>(object id) where TEntity : class;
        IQueryable<TEntity> GetRepository<TEntity>() where TEntity : class;
        void RemoveEntity<TEntity>(TEntity entity) where TEntity : class;
        void Rollback();
        void UpdateEntity<TEntity>(TEntity entity) where TEntity : class;
    }
}
