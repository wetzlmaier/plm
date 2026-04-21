using System.ComponentModel.DataAnnotations;
using EplusE.Inspire.BusinessLogic.Properties;
using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic.Validation
{
    /// <summary>
    /// <see cref="IValidator"/> for <see cref="Auspraegung"/>.
    /// </summary>
    public class AuspraegungValidator : EntityWithBezeichnungValidator<Auspraegung>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AuspraegungValidator"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        public AuspraegungValidator(IBusinessService businessService)
            : base(businessService)
        {
        }

        /// <summary>
        /// <see cref="IValidator.Validate"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary Validate(Auspraegung entity)
        {
            var summary = new ValidationSummary();

            var produktmerkmal = entity.Produktmerkmal;
            if (entity.Produktmerkmal == null)
            {
                if (entity.ProduktmerkmalId == 0)
                    summary.Add(new ValidationResult(Resources.AuspraegungValidator_NoProduktmerkmalAssigned));
                else
                {
                    produktmerkmal = BusinessService.Crud<Produktmerkmal>().LoadById(entity.ProduktmerkmalId);
                }
            }

            var existingEntity = BusinessService.Variante().LoadAuspraegungByBezeichnung(produktmerkmal, entity.Bezeichnung);
            if (existingEntity != null && (!new EntityComparer<Auspraegung>().Equals(existingEntity, entity) || entity.IsTransient))
                summary.Add(new ValidationResult(Resources.EntityWithBezeichnungValidator_EntityWithBezeichnungAlreadyExists));

            existingEntity = BusinessService.Variante().LoadAuspraegungByBestellcode(produktmerkmal, entity.Bestellcode);
            if (existingEntity != null && (!new EntityComparer<Auspraegung>().Equals(existingEntity, entity) || entity.IsTransient))
                summary.Add(new ValidationResult(Resources.AuspraegungValidator_EntityWithBestellcodeAlreadyExists));

            if (produktmerkmal != null && entity.Bestellcode.Length != produktmerkmal.Laenge)
                summary.Add(new ValidationResult(string.Format(Resources.AuspraegungValidator_InvalidBestellcodeLength, produktmerkmal.Laenge)));

            return summary;
        }

        /// <summary>
        /// <see cref="IValidator.ValidateDelete"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary ValidateDelete(Auspraegung entity)
        {
            throw new System.NotImplementedException();
        }
    }
}
