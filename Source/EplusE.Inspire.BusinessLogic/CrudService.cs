using System;
using System.Collections.Generic;
using System.Linq;
using EplusE.Inspire.DataAccess;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.Logging;

namespace EplusE.Inspire.BusinessLogic
{
    /// <summary>
    /// Business service for create, read, update and delete operations performed on the <see cref="Entity"/>.
    /// </summary>
    /// <typeparam name="T">The entity type.</typeparam>
    public class CrudService<T> : ICrudService<T> where T : Entity, new()
    {
        private readonly IBusinessService _businessService;

        /// <summary>
        /// Initializes a new instance of the <see cref="CrudService{T}"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        public CrudService(IBusinessService businessService)
        {
            _businessService = businessService;
        }

        /// <summary>
        /// <see cref="ICrudService{T}.Create"/>
        /// </summary>
        /// <returns></returns>
        public T Create()
        {
            var entity = new T();
            entity.StartTracking();
            return entity;
        }

        /// <summary>
        /// <see cref="ICrudService{T}.LoadById(long)"/>
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public T LoadById(long id)
        {
            return LoadById(id, null);
        }

        /// <summary>
        /// <see cref="ICrudService{T}.LoadById(long, EntityView{T})"/>
        /// </summary>
        /// <param name="id"></param>
        /// <param name="view"></param>
        /// <returns></returns>
        public T LoadById(long id, EntityView<T> view)
        {
            try
            {
                Logger.Write(new DebugLogEntry("CrudService.LoadById loads entity with id '{0}' and view '{1}'.", id, view));

                using (IRepository repository = RepositoryManager.Instance.Create())
                {
                    IObjectQuery<T> query = repository.GetQuery<T>();
                    query = BusinessHelper.ApplyView(query, view);
                    var result = BusinessHelper.CreateSingleOrDefaultResult(from c in query where c.Id == id select c);
                    Logger.Write(new DebugLogEntry("CrudService.LoadById returns entity '{0}'.", result));
                    return result;
                }
            }
            catch (Exception ex)
            {
                throw ExceptionHelper.HandleException(ex);
            }
        }

        /// <summary>
        /// <see cref="ICrudService{T}.LoadByIds(IEnumerable{long})"/>
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public IList<T> LoadByIds(IEnumerable<long> ids)
        {
            return LoadByIds(ids, null);
        }

        /// <summary>
        /// <see cref="ICrudService{T}.LoadByIds(IEnumerable{long}, EntityView{T})"/>
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="view"> </param>
        /// <returns></returns>
        public IList<T> LoadByIds(IEnumerable<long> ids, EntityView<T> view)
        {
            if (ids == null)
                throw new ArgumentNullException("ids");

            if (!ids.Any())
                return new List<T>();

            try
            {
                using (IRepository repository = RepositoryManager.Instance.Create())
                {
                    IObjectQuery<T> query = repository.GetQuery<T>();
                    query = BusinessHelper.ApplyView(query, view);
                    return BusinessHelper.CreateResult(from c in query where ids.Contains(c.Id) select c);
                }
            }
            catch (Exception ex)
            {
                throw ExceptionHelper.HandleException(ex);
            }
        }

        /// <summary>
        /// <see cref="ICrudService{T}.Reload(IEnumerable{T})"/>
        /// </summary>
        /// <param name="entities"></param>
        /// <returns></returns>
        public IDictionary<long, T> Reload(IEnumerable<T> entities)
        {
            return Reload(entities, null);
        }

        /// <summary>
        /// <see cref="ICrudService{T}.Reload(IEnumerable{T}, EntityView{T})"/>
        /// </summary>
        /// <param name="entities"></param>
        /// <param name="view"></param>
        /// <returns></returns>
        public IDictionary<long, T> Reload(IEnumerable<T> entities, EntityView<T> view)
        {
            if (entities == null)
                throw new ArgumentNullException("entities");

            List<long> ids = entities.Select(entity => entity.Id).ToList();
            return LoadByIds(ids, view).ToDictionary(e => e.Id, e => e);
        }

        /// <summary>
        /// <see cref="ICrudService{T}.Exists"/>
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Exists(long id)
        {
            return LoadById(id) != null;
        }

        /// <summary>
        /// <see cref="ICrudService{T}.LoadAll()"/>
        /// </summary>
        /// <returns></returns>
        public IList<T> LoadAll()
        {
            return LoadAll(null);
        }

        /// <summary>
        /// <see cref="ICrudService{T}.LoadAll(EntityView{T})"/>
        /// </summary>
        /// <param name="view"></param>
        /// <returns></returns>
        public IList<T> LoadAll(EntityView<T> view)
        {
            try
            {
                using (IRepository repository = RepositoryManager.Instance.Create())
                {
                    IObjectQuery<T> query = repository.GetQuery<T>();
                    query = BusinessHelper.ApplyView(query, view);
                    return BusinessHelper.CreateResult(from c in query select c);
                }
            }
            catch (Exception ex)
            {
                throw ExceptionHelper.HandleException(ex);
            }
        }

        /// <summary>
        /// <see cref="ICrudService{T}.Save"/>
        /// </summary>
        /// <param name="entity"></param>
        public void Save(T entity)
        {
            if (Equals(entity, default(T)))
                throw new ArgumentNullException("entity");

            try
            {
                _businessService.Validation().Validate(entity, true);

                using (IRepository repository = RepositoryManager.Instance.Create())
                {
                    repository.UnitOfWork.BeginTransaction();
                    repository.ApplyChanges(entity);
                    repository.UnitOfWork.CommitTransaction();
                    entity.AcceptChanges();
                }
            }
            catch (Exception ex)
            {
                throw ExceptionHelper.HandleException(ex);
            }
        }

        /// <summary>
        /// <see cref="ICrudService{T}.Delete"/>
        /// </summary>
        /// <param name="entity"></param>
        public void Delete(T entity)
        {
            if (Equals(entity, default(T)))
                throw new ArgumentNullException("entity");

            try
            {
                _businessService.Validation().ValidateDelete(entity);

                using (IRepository repository = RepositoryManager.Instance.Create())
                {
                    repository.UnitOfWork.BeginTransaction();
                    repository.Delete(entity);
                    repository.ApplyChanges(entity);
                    repository.UnitOfWork.CommitTransaction();
                }
            }
            catch (Exception ex)
            {
                throw ExceptionHelper.HandleException(ex);
            }
        }
    }
}
