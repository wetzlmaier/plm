using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic.Validation
{
    /// <summary>
    /// <see cref="IValidator"/> for <see cref="Produktgruppe"/>.
    /// </summary>
    public class ProduktgruppeValidator : EntityWithBezeichnungValidator<Produktgruppe>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ProduktgruppeValidator"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        public ProduktgruppeValidator(IBusinessService businessService)
            : base(businessService)
        {
        }

        /// <summary>
        /// <see cref="IValidator.ValidateDelete"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary ValidateDelete(Produktgruppe entity)
        {
            throw new System.NotImplementedException();
        }
    }
}
