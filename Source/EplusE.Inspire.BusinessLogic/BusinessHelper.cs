using System.Collections.Generic;
using System.Data.Objects;
using System.Linq;
using EplusE.Inspire.DataAccess;
using EplusE.Inspire.DomainModel;

namespace EplusE.Inspire.BusinessLogic
{
    /// <summary>
    /// Helper class for business services.
    /// </summary>
    public static class BusinessHelper
    {
        /// <summary>
        /// Returns the specified entities as <see cref="IList{T}"/>
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="entities"></param>
        /// <returns></returns>
        public static IList<TEntity> CreateResult<TEntity>(IEnumerable<TEntity> entities) where TEntity : Entity
        {
            var result = new List<TEntity>(entities);
            result.ForEach(e => e.StartTracking());
            return result;
        }

        /// <summary>
        /// Returns the only element in the specified entities or null.
        /// </summary>
        /// <typeparam name="TEntity">The specified entities.</typeparam>
        /// <param name="entities"></param>
        /// <returns></returns>
        public static TEntity CreateSingleOrDefaultResult<TEntity>(IEnumerable<TEntity> entities) where TEntity : Entity
        {
            var result = CreateResult(entities).SingleOrDefault();
            if (result != null)
                result.StartTracking();
            return result;
        }

        /// <summary>
        /// Applies an <see cref="EntityView{TEntity}"/> to the specified <see cref="IObjectQuery{T}"/> and returns the resulting <see cref="IObjectQuery{T}"/>.
        /// </summary>
        /// <typeparam name="TEntity">The entity type.</typeparam>
        /// <param name="query">The specified <see cref="IObjectQuery{T}"/>.</param>
        /// <param name="view">The <see cref="EntityView{TEntity}"/>.</param>
        /// <returns>The resulting <see cref="IObjectQuery{T}"/>.</returns>
        public static IObjectQuery<TEntity> ApplyView<TEntity>(IObjectQuery<TEntity> query, EntityView<TEntity> view)
        {
            query.MergeOption = MergeOption.NoTracking;

            if (view == null)
                return query;

            return view.Aggregate(query, (current, path) => current.Include(path));
        }
    }
}
