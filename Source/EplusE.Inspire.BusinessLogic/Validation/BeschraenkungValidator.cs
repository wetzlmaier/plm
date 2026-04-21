using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic.Validation
{
    /// <summary>
    /// <see cref="IValidator"/> for <see cref="Beschraenkung"/>.
    /// </summary>
    public class BeschraenkungValidator : ValidatorBase<Beschraenkung>
    {
        private IBusinessService _businessService;

        /// <summary>
        /// Initializes a new instance of the <see cref="BeschraenkungValidator"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        public BeschraenkungValidator(IBusinessService businessService)
        {
            _businessService = businessService;
        }

        /// <summary>
        /// <see cref="IValidator.Validate"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary Validate(Beschraenkung entity)
        {
            return new ValidationSummary();
        }

        /// <summary>
        /// <see cref="IValidator.ValidateDelete"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary ValidateDelete(Beschraenkung entity)
        {
            throw new System.NotImplementedException();
        }
    }
}
