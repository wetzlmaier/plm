using System;
using System.Data.Objects;
using System.Linq;
using EplusE.Inspire.DataAccess;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic
{
    /// <summary>
    /// Business service for id operations.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class IdService<T> : CrudService<T>, IIdService<T> where T : EntityWithBezeichnung, new()
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="IdService{T}"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        public IdService(IBusinessService businessService):base(businessService)
        {
            
        }

        /// <summary>
        /// <see cref="IIdService{T}.LoadById(string)"/>
        /// </summary>
        /// <param name="bezeichnung"></param>
        /// <returns></returns>
        public T LoadById(string bezeichnung)
        {
            try
            {
                using (IRepository repository = RepositoryManager.Instance.Create())
                {
                    var query = repository.GetQuery<T>();
                    query.MergeOption = MergeOption.NoTracking;
                    return (from e in query where e.Bezeichnung == bezeichnung select e).SingleOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw ExceptionHelper.HandleException(ex);
            }
        }

        /// <summary>
        /// <see cref="IIdService{T}.Exists(string)"/>
        /// </summary>
        /// <param name="bezeichnung"></param>
        /// <returns></returns>
        public bool Exists(string bezeichnung)
        {
            return LoadById(bezeichnung) != null;
        }
    }
}
