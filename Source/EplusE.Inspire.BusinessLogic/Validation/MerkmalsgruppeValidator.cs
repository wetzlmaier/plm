using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic.Validation
{
    /// <summary>
    /// <see cref="IValidator"/> for <see cref="Merkmalsgruppe"/>.
    /// </summary>
    public class MerkmalsgruppeValidator : EntityWithBezeichnungValidator<Merkmalsgruppe>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MerkmalsgruppeValidator"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        public MerkmalsgruppeValidator(IBusinessService businessService)
            : base(businessService)
        {
        }

        /// <summary>
        /// <see cref="IValidator.ValidateDelete"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary ValidateDelete(Merkmalsgruppe entity)
        {
            throw new System.NotImplementedException();
        }
    }
}
