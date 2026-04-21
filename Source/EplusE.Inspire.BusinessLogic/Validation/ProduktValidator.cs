using System.ComponentModel.DataAnnotations;
using EplusE.Inspire.BusinessLogic.Properties;
using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic.Validation
{
    /// <summary>
    /// <see cref="IValidator"/> for <see cref="Produkt"/>.
    /// </summary>
    public class ProduktValidator : EntityWithBezeichnungValidator<Produkt>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ProduktValidator"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        public ProduktValidator(IBusinessService businessService)
            : base(businessService)
        {
        }

        /// <summary>
        /// <see cref="IValidator.Validate"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary Validate(Produkt entity)
        {
            var summary = base.Validate(entity);

            var existingEntity = BusinessService.Produkt().LoadByNummer(entity.Nummer);

            if (existingEntity != null && (!new EntityComparer<Produkt>().Equals(existingEntity, entity) || entity.IsTransient))
                summary.Add(new ValidationResult(Resources.ProduktValidator_EntityWithNummerAlreadyExists));

            if (entity.ProduktgruppeId == 0 && entity.Produktgruppe == null)
                summary.Add(new ValidationResult(Resources.ProduktValidator_NoProduktgruppeAssigned));

            if (!entity.IsTransient && entity.Produktversionen.Count == 0)
                summary.Add(new ValidationResult(Resources.ProduktValidator_NoProduktversionAdded));

            return summary;
        }

        /// <summary>
        /// <see cref="IValidator.ValidateDelete"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary ValidateDelete(Produkt entity)
        {
            throw new System.NotImplementedException();
        }
    }
}
