using System.ComponentModel.DataAnnotations;
using EplusE.Inspire.BusinessLogic.Properties;
using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic.Validation
{
    /// <summary>
    /// <see cref="IValidator"/> for <see cref="EntityWithBezeichnung"/>
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class EntityWithBezeichnungValidator<T> : ValidatorBase<T> where T : EntityWithBezeichnung, new()
    {
        /// <summary>
        /// <see cref="IBusinessService"/> for derived classes.
        /// </summary>
        protected IBusinessService BusinessService { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="EntityWithBezeichnungValidator{T}"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        protected EntityWithBezeichnungValidator(IBusinessService businessService)
        {
            BusinessService = businessService;
        }

        /// <summary>
        /// <see cref="IValidator.ValidateDelete"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary Validate(T entity)
        {
            var summary = new ValidationSummary();

            T existingEntity = BusinessService.Id<T>().LoadById(entity.Bezeichnung);
            if (existingEntity != null && (!new EntityComparer<T>().Equals(existingEntity, entity) || entity.IsTransient))
                summary.Add(new ValidationResult(Resources.EntityWithBezeichnungValidator_EntityWithBezeichnungAlreadyExists));

            return summary;
        }
    }
}
