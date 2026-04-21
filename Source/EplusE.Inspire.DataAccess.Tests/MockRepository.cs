using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using EplusE.Inspire.Common;
using EplusE.Inspire.DomainModel;

namespace EplusE.Inspire.DataAccess.Tests
{
    public class MockRepository : InMemoryDatabase, IRepository
    {
        private bool _isDisposed;

        internal bool IsDisposed
        {
            get
            {
                return _isDisposed;
            }
            set
            {
                _isDisposed = value;
                UnitOfWork.IsDisposed = value;
            }
        }

        public MockRepository()
        {
            UnitOfWork = new MockUnitOfWork(this);
        }

        IUnitOfWork IRepository.UnitOfWork
        {
            get { return UnitOfWork; }
        }

        public MockUnitOfWork UnitOfWork { get; private set; }

        public IQueryable<TEntity> FilterDeleted<TEntity>(IQueryable<TEntity> entities)
        {
            if (typeof(IDeletable).IsAssignableFrom(typeof(TEntity)))
            {
                var deletableEntities = (IQueryable<IDeletable>)entities;
                return deletableEntities.Where(entity => !entity.IsDeleted).Cast<TEntity>();
            }

            return entities;
        }

        public void UpdateEntityState(EntityState state)
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            IsDisposed = true;
        }

        private void CheckIfDisposed()
        {
            if (IsDisposed)
                throw new ObjectDisposedException("Object disposed");
        }

        public TEntity GetByKey<TEntity>(object keyValue) where TEntity : Entity
        {
            CheckIfDisposed();
            return (TEntity)ObjectCloner.DeepClone((from e in GetList<TEntity>() where e.Id == (long)keyValue select e).Single());
        }

        public IObjectQuery<TEntity> GetQuery<TEntity>() where TEntity : Entity
        {
            CheckIfDisposed();

            var list = GetList<TEntity>();
            return new MockObjectQuery<TEntity>(list.AsQueryable());
        }

        public IQueryable<TEntity> GetQueryable<TEntity>(Expression<Func<TEntity, bool>> predicate) where TEntity : Entity
        {
            CheckIfDisposed();
            return GetList<TEntity>().AsQueryable();
        }

        public TEntity Single<TEntity>(Expression<Func<TEntity, bool>> criteria) where TEntity : Entity
        {
            CheckIfDisposed();
            throw new NotImplementedException();
        }

        public TEntity SingleOrDefault<TEntity>(Expression<Func<TEntity, bool>> criteria) where TEntity : Entity
        {
            throw new NotImplementedException();
        }

        public TEntity First<TEntity>(Expression<Func<TEntity, bool>> predicate) where TEntity : Entity
        {
            CheckIfDisposed();
            throw new NotImplementedException();
        }

        public EntityState EntityState<TEntity>(TEntity entity) where TEntity : Entity
        {
            throw new NotImplementedException();
        }

        public void UpdateEntityState<TEntity>(TEntity entity, EntityState state) where TEntity : class
        {
            throw new NotImplementedException();
        }

        public void DetectChanges()
        {
            throw new NotImplementedException();
        }
        /*
        public void Attach<TEntity>(TEntity entity, params Expression<Func<TEntity, object>>[] paths) where TEntity : Entity
        {
            CheckIfDisposed();
            throw new NotImplementedException();
        }

        public void AttachAll<TEntity>(IEnumerable<TEntity> entities, params Expression<Func<TEntity, object>>[] paths) where TEntity : Entity
        {
            CheckIfDisposed();

            foreach (var entity in entities)
                Attach(entity, paths);
        }*/

        public void Delete<TEntity>(TEntity entity) where TEntity : Entity
        {
            CheckIfDisposed();

            GetList<TEntity>().Remove(entity);
            entity.ChangeTracker.State=ObjectState.Deleted;
        }

        public void Delete<TEntity>(Expression<Func<TEntity, bool>> criteria) where TEntity : Entity
        {
            CheckIfDisposed();
            throw new NotImplementedException();
        }

        public void ApplyChanges<TEntity>(TEntity entity) where TEntity : Entity
        {
            CheckIfDisposed();

            switch (entity.ChangeTracker.State)
            {
                case ObjectState.Unchanged:
                    break;
                case ObjectState.Added:
                    entity.Id = NextId<TEntity>();
                    GetInternalList<TEntity>().Add(entity);
                    break;
                case ObjectState.Modified:
                    break;
                case ObjectState.Deleted:
                    Remove(entity);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            ChangesApplied = true;
        }

        public IEnumerable<TEntity> Find<TEntity>(Expression<Func<TEntity, bool>> criteria) where TEntity : Entity
        {
            CheckIfDisposed();
            throw new NotImplementedException();
        }

        public TEntity FindOne<TEntity>(Expression<Func<TEntity, bool>> criteria) where TEntity : Entity
        {
            CheckIfDisposed();
            throw new NotImplementedException();
        }

        public IEnumerable<TEntity> GetAll<TEntity>() where TEntity : Entity
        {
            CheckIfDisposed();
            throw new NotImplementedException();
        }

        public IEnumerable<TEntity> Get<TEntity, TOrderBy>(Expression<Func<TEntity, TOrderBy>> orderBy, int pageIndex, int pageSize, SortOrder sortOrder = SortOrder.Ascending) where TEntity : Entity
        {
            CheckIfDisposed();
            throw new NotImplementedException();
        }

        public IEnumerable<TEntity> Get<TEntity, TOrderBy>(Expression<Func<TEntity, bool>> criteria, Expression<Func<TEntity, TOrderBy>> orderBy, int pageIndex, int pageSize, SortOrder sortOrder = SortOrder.Ascending) where TEntity : Entity
        {
            CheckIfDisposed();
            throw new NotImplementedException();
        }

        public int Count<TEntity>() where TEntity : Entity
        {
            CheckIfDisposed();
            return GetList<TEntity>().Count;
        }

        public int Count<TEntity>(Expression<Func<TEntity, bool>> criteria) where TEntity : Entity
        {
            CheckIfDisposed();
            throw new NotImplementedException();
        }

        internal bool ChangesApplied { get; set; }
    }
}
