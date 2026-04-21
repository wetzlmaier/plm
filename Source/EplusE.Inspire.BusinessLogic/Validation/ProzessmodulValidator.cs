using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic.Validation
{
    /// <summary>
    /// <see cref="IValidator"/> for <see cref="Prozessmodul"/>.
    /// </summary>
    public class ProzessmodulValidator : EntityWithBezeichnungValidator<Prozessmodul>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ProzessmodulValidator"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        public ProzessmodulValidator(IBusinessService businessService)
            : base(businessService)
        {
        }

        /// <summary>
        /// <see cref="IValidator.ValidateDelete"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary ValidateDelete(Prozessmodul entity)
        {
            throw new System.NotImplementedException();
        }
    }
}
