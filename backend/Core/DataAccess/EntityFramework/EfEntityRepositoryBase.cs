using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Core.DataAccess.EntityFramework
{
    public class EfEntityRepositoryBase<TEntity, TContext> : IEntityRepository<TEntity>
        where TEntity : class, IEntity, new()
        where TContext : DbContext
    {
        protected IDbContextFactory<TContext> ContextFactory { get; }

        public EfEntityRepositoryBase(IDbContextFactory<TContext> contextFactory)
        {
            ContextFactory = contextFactory;
        }

        public void Add(TEntity entity) => Save(entity, EntityState.Added);

        public void Delete(TEntity entity) => Save(entity, EntityState.Deleted);

        public void Update(TEntity entity) => Save(entity, EntityState.Modified);

        public TEntity Get(Expression<Func<TEntity, bool>> filter)
        {
            using var context = ContextFactory.CreateDbContext();
            return context.Set<TEntity>().SingleOrDefault(filter);
        }

        public List<TEntity> GetAll(Expression<Func<TEntity, bool>> filter = null)
        {
            using var context = ContextFactory.CreateDbContext();
            return filter == null
                ? context.Set<TEntity>().ToList()
                : context.Set<TEntity>().Where(filter).ToList();
        }

        private void Save(TEntity entity, EntityState state)
        {
            using var context = ContextFactory.CreateDbContext();
            context.Entry(entity).State = state;
            context.SaveChanges();
        }
    }
}
