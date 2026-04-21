using System.ComponentModel.DataAnnotations;
using EplusE.Inspire.BusinessLogic.Properties;
using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic.Validation
{
    /// <summary>
    /// <see cref="IValidator"/> for <see cref="Anweisung"/>.
    /// </summary>
    public class AnweisungValidator : EntityWithBezeichnungValidator<Anweisung>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AnweisungValidator"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        public AnweisungValidator(IBusinessService businessService)
            : base(businessService)
        {
        }

        /// <summary>
        /// <see cref="IValidator.Validate"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary Validate(Anweisung entity)
        {
            var summary = new ValidationSummary();

            var produktversion = entity.Produktversion;
            if (entity.Produktversion == null)
            {
                if (entity.ProduktversionId == 0)
                    summary.Add(new ValidationResult(Resources.AuspraegungValidator_NoProduktmerkmalAssigned));
                else
                {
                    produktversion = BusinessService.Crud<Produktversion>().LoadById(entity.ProduktversionId);
                }
            }

            var existingEntity = BusinessService.Produkt().LoadAnweisungByBezeichnung(produktversion, entity.Bezeichnung);
            if (existingEntity != null && (!new EntityComparer<Anweisung>().Equals(existingEntity, entity) || entity.IsTransient))
                summary.Add(new ValidationResult(Resources.EntityWithBezeichnungValidator_EntityWithBezeichnungAlreadyExists));

            if (entity.ProzessmodulId == 0 && entity.Prozessmodul == null)
                summary.Add(new ValidationResult(Resources.AnweisungValidator_NoProzessmodulAssigned));

            if (entity.AnweisungstypId == 0 && entity.Anweisungstyp == null)
                summary.Add(new ValidationResult(Resources.AnweisungValidator_NoAnweisungstypAssigned));

            return summary;
        }

        /// <summary>
        /// <see cref="IValidator.ValidateDelete"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary ValidateDelete(Anweisung entity)
        {
            throw new System.NotImplementedException();
        }
    }
}
