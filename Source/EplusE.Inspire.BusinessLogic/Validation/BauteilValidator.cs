using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic.Validation
{
    /// <summary>
    /// <see cref="IValidator"/> for <see cref="Bauteil"/>.
    /// </summary>
    public class BauteilValidator : EntityWithBezeichnungValidator<Bauteil>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BauteilValidator"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        public BauteilValidator(IBusinessService businessService)
            : base(businessService)
        {
        }

        /// <summary>
        /// <see cref="IValidator.ValidateDelete"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary ValidateDelete(Bauteil entity)
        {
            throw new System.NotImplementedException();
        }
    }
}
