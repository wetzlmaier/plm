using System.ComponentModel.DataAnnotations;
using EplusE.Inspire.BusinessLogic.Properties;
using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic.Validation
{
    /// <summary>
    /// <see cref="IValidator"/> for <see cref="Produktmerkmal"/>.
    /// </summary>
    public class ProduktmerkmalValidator : EntityWithBezeichnungValidator<Produktmerkmal>
    {
        private readonly IBusinessService _businessService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProduktmerkmalValidator"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        public ProduktmerkmalValidator(IBusinessService businessService)
            : base(businessService)
        {
            _businessService = businessService;
        }

        /// <summary>
        /// <see cref="IValidator.Validate"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary Validate(Produktmerkmal entity)
        {
            var summary = base.Validate(entity);

            if (entity.Auspraegungen.Count == 0)
                summary.Add(new ValidationResult(Resources.ProduktmerkmalValidator_NoAuspraegungAssigned));

            foreach (var auspraegung in entity.Auspraegungen)
            {
                summary.Merge(_businessService.Validation().Validate(auspraegung));
            }

            return summary;
        }

        /// <summary>
        /// <see cref="IValidator.ValidateDelete"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary ValidateDelete(Produktmerkmal entity)
        {
            throw new System.NotImplementedException();
        }
    }
}
