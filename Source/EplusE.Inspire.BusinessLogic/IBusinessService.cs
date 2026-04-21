using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic
{
    /// <summary>
    /// Interface for business services.
    /// </summary>
    public interface IBusinessService
    {
        /// <summary>
        /// Returns the <see cref="ICrudService{T}"/>.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        ICrudService<T> Crud<T>() where T : Entity, new();
        
        /// <summary>
        /// Returns the <see cref="IIdService{T}"/>.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        IIdService<T> Id<T>() where T : EntityWithBezeichnung, new();

        /// <summary>
        /// Returns the <see cref="IValidationService"/>.
        /// </summary>
        /// <returns></returns>
        IValidationService Validation();

        /// <summary>
        /// Returns the <see cref="IFreigabeService"/>.
        /// </summary>
        /// <returns></returns>
        IFreigabeService Freigabe();

        /// <summary>
        /// Returns the <see cref="IBenutzerService"/>.
        /// </summary>
        /// <returns></returns>
        IBenutzerService Benutzer();

        /// <summary>
        /// Returns the <see cref="IProduktService"/>.
        /// </summary>
        /// <returns></returns>
        IProduktService Produkt();

        /// <summary>
        /// Returns the <see cref="IVarianteService"/>.
        /// </summary>
        /// <returns></returns>
        IVarianteService Variante();
    }
}
