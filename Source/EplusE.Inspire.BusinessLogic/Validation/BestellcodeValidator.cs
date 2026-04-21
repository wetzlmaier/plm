using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic.Validation
{
    /// <summary>
    /// <see cref="IValidator"/> for <see cref="Bestellcode"/>.
    /// </summary>
    public class BestellcodeValidator : EntityWithBezeichnungValidator<Bestellcode>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BestellcodeValidator"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        public BestellcodeValidator(IBusinessService businessService)
            : base(businessService)
        {
        }

        /// <summary>
        /// <see cref="IValidator.ValidateDelete"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary ValidateDelete(Bestellcode entity)
        {
            throw new System.NotImplementedException();
        }
    }
}
