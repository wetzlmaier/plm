using System.ComponentModel.DataAnnotations;
using System.Linq;
using EplusE.Inspire.BusinessLogic.Properties;
using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DataAccess;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic.Validation
{
    /// <summary>
    /// <see cref="IValidator"/> for <see cref="Arbeitsplatzgruppe"/>.
    /// </summary>
    public class ArbeitsplatzgruppeValidator : EntityWithBezeichnungValidator<Arbeitsplatzgruppe>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ArbeitsplatzgruppeValidator"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        public ArbeitsplatzgruppeValidator(IBusinessService businessService)
            : base(businessService)
        {
        }

        /// <summary>
        /// <see cref="IValidator.ValidateDelete"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary ValidateDelete(Arbeitsplatzgruppe entity)
        {
            var summary = new ValidationSummary();

            using (IRepository repository = RepositoryManager.Instance.Create())
            {
                foreach (var prozessmodul in (from p in repository.GetQuery<Prozessmodul>() where p.ArbeitsplatzgruppeId == entity.Id select p))
                {
                    summary.Add(new ValidationResult(string.Format(Resources.ArbeitsplatzgruppeValidator_IsUsedByProzessmodul, prozessmodul)));
                }
            }

            return summary;
        }
    }
}
