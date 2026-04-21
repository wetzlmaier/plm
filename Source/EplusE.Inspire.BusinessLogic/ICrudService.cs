using System.Collections.Generic;
using EplusE.Inspire.DomainModel;

namespace EplusE.Inspire.BusinessLogic
{
    /// <summary>
    /// Business service interface for create, read, update and delete operations performed on the <see cref="Entity"/>.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface ICrudService<T> where T : Entity
    {
        /// <summary>
        /// Creates a new <see cref="Entity"/>
        /// </summary>
        /// <returns></returns>
        T Create();

        /// <summary>
        /// Loads and returns the entity specified by its id.
        /// </summary>
        /// <param name="id">The id.</param>
        /// <returns>The entity specified by its id.</returns>
        T LoadById(long id);

        /// <summary>
        /// Loads and returns the entity specified by its id and applies the specified <see cref="EntityView{TEntity}"/>.
        /// </summary>
        /// <param name="id">The id.</param>
        /// <param name="view">The <see cref="EntityView{TEntity}"/>.</param>
        /// <returns>The entity specified by its id and applies the specified <see cref="EntityView{TEntity}"/>.</returns>
        T LoadById(long id, EntityView<T> view);

        /// <summary>
        /// Loads and returns the entities specified by their ids.
        /// </summary>
        /// <param name="ids">The ids.</param>
        /// <returns>The entities specified by their ids.</returns>
        IList<T> LoadByIds(IEnumerable<long> ids);

        /// <summary>
        /// Loads and returns the entities specified by their ids and applies the specified <see cref="EntityView{TEntity}"/>.
        /// </summary>
        /// <param name="ids">The ids.</param>
        /// <param name="view">The <see cref="EntityView{TEntity}"/>.</param>
        /// <returns>The entities specified by their ids and applies the specified <see cref="EntityView{TEntity}"/>.</returns>
        IList<T> LoadByIds(IEnumerable<long> ids, EntityView<T> view);

        /// <summary>
        /// Reloads and returns the specified entities.
        /// </summary>
        /// <param name="entities">The entities.</param>
        /// <returns>The reloaded entities.</returns>
        IDictionary<long, T> Reload(IEnumerable<T> entities);

        /// <summary>
        /// Loads and returns the specified entities and applies the specified <see cref="EntityView{TEntity}"/>.
        /// </summary>
        /// <param name="entities">The entities.</param>
        /// <param name="view">The <see cref="EntityView{TEntity}"/>.</param>
        /// <returns>The reloaded entities.</returns>
        IDictionary<long, T> Reload(IEnumerable<T> entities, EntityView<T> view);

        /// <summary>
        /// Loads and returns all <see cref="Entity"/> of the specified type.
        /// </summary>
        /// <returns>All <see cref="Entity"/> of the specified type.</returns>
        IList<T> LoadAll();

        /// <summary>
        /// Loads and returns all <see cref="Entity"/> of the specified type and applies the specified <see cref="EntityView{TEntity}"/>.
        /// </summary>
        /// <param name="view">The <see cref="EntityView{TEntity}"/>.</param>
        /// <returns>All <see cref="Entity"/> of the specified type and applies the specified <see cref="EntityView{TEntity}"/>.</returns>
        IList<T> LoadAll(EntityView<T> view);

        /// <summary>
        /// Returns true, if an <see cref="Entity"/> with the specified id already exists.
        /// </summary>
        /// <param name="id">The id.</param>
        /// <returns>True, if an <see cref="Entity"/> with the specified id already exists.</returns>
        bool Exists(long id);

        /// <summary>
        /// Saves the specified <see cref="Entity"/>.
        /// </summary>
        /// <param name="entity">The entity.</param>
        void Save(T entity);

        /// <summary>
        /// Deletes the specified <see cref="Entity"/>.
        /// </summary>
        /// <param name="entity">The entity.</param>
        void Delete(T entity);
    }
}
