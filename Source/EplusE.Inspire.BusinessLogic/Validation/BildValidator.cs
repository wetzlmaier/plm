using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic.Validation
{
    /// <summary>
    /// <see cref="IValidator"/> for <see cref="Bild"/>.
    /// </summary>
    public class BildValidator : EntityWithBezeichnungValidator<Bild>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BildValidator"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        public BildValidator(IBusinessService businessService)
            : base(businessService)
        {
        }

        /// <summary>
        /// <see cref="IValidator.ValidateDelete"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary ValidateDelete(Bild entity)
        {
            throw new System.NotImplementedException();
        }
    }
}
