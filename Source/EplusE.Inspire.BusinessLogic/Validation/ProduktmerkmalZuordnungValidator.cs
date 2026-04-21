using System.ComponentModel.DataAnnotations;
using EplusE.Inspire.BusinessLogic.Properties;
using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic.Validation
{
    /// <summary>
    /// <see cref="IValidator"/> for <see cref="ProduktmerkmalZuordnung"/>.
    /// </summary>
    public class ProduktmerkmalZuordnungValidator : ValidatorBase<ProduktmerkmalZuordnung>
    {
        /// <summary>
        /// <see cref="IValidator.Validate"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary Validate(ProduktmerkmalZuordnung entity)
        {
            var summary = new ValidationSummary();

            if (entity.ProduktmerkmalId == 0 && entity.Produktmerkmal == null)
                summary.Add(new ValidationResult(Resources.ProduktmerkmalZuordnungValidator_NoProduktmerkmalAssigned));

            if (entity.ProduktversionId == 0 && entity.Produktversion == null)
                summary.Add(new ValidationResult(Resources.ProduktmerkmalZuordnungValidator_NoProduktversionAssigned));

            return summary;
        }

        /// <summary>
        /// <see cref="IValidator.ValidateDelete"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary ValidateDelete(ProduktmerkmalZuordnung entity)
        {
            throw new System.NotImplementedException();
        }
    }
}
