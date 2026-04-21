using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic.Validation
{
    /// <summary>
    /// <see cref="IValidator"/> for <see cref="Notiz"/>.
    /// </summary>
    public class NotizValidator : EntityWithBezeichnungValidator<Notiz>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NotizValidator"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        public NotizValidator(IBusinessService businessService)
            : base(businessService)
        {
        }

        /// <summary>
        /// <see cref="IValidator.ValidateDelete"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary ValidateDelete(Notiz entity)
        {
            throw new System.NotImplementedException();
        }
    }
}
