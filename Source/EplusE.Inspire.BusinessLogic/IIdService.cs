using EplusE.Inspire.DomainModel;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic
{
    /// <summary>
    /// Interface for id operations.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IIdService<T> : ICrudService<T> where T : EntityWithBezeichnung
    {
        /// <summary>
        /// Loads and returns the entity specified by its description.
        /// </summary>
        /// <param name="bezeichnung">The description.</param>
        /// <returns>The entity specified by its description.</returns>
        T LoadById(string bezeichnung);

        /// <summary>
        /// Returns true, if an <see cref="Entity"/> with the specified description already exists.
        /// </summary>
        /// <param name="bezeichnung">The description.</param>
        /// <returns>True, if an <see cref="Entity"/> with the specified description already exists.</returns>
        bool Exists(string bezeichnung);
    }
}
