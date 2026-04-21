using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic.Validation
{
    /// <summary>
    /// <see cref="IValidator"/> for <see cref="Anweisungstyp"/>.
    /// </summary>
    public class AnweisungstypValidator : EntityWithBezeichnungValidator<Anweisungstyp>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AnweisungstypValidator"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        public AnweisungstypValidator(IBusinessService businessService)
            : base(businessService)
        {
        }

        /// <summary>
        /// <see cref="IValidator.ValidateDelete"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary ValidateDelete(Anweisungstyp entity)
        {
            throw new System.NotImplementedException();
        }
    }
}
