using System.ComponentModel.DataAnnotations;
using System.Linq;
using EplusE.Inspire.BusinessLogic.Properties;
using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic.Validation
{
    /// <summary>
    /// <see cref="IValidator"/> for <see cref="Produktversion"/>.
    /// </summary>
    public class ProduktversionValidator : ValidatorBase<Produktversion>
    {
        private readonly IBusinessService _businessService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProduktValidator"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        public ProduktversionValidator(IBusinessService businessService)
        {
            _businessService = businessService;
        }

        /// <summary>
        /// <see cref="IValidator.Validate"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary Validate(Produktversion entity)
        {
            var summary = new ValidationSummary();

            var existingEntity = _businessService.Produkt().LoadVersion(entity.Produkt, entity.Nummer);

            if (existingEntity != null && (!new EntityComparer<Produktversion>().Equals(existingEntity, entity) || entity.IsTransient))
                summary.Add(new ValidationResult(Resources.ProduktversionValidator_EntityWithNummerAlreadyExists));

            if (!entity.IsTransient && entity.Anweisungen.Count == 0)
                summary.Add(new ValidationResult(Resources.ProduktversionValidator_NoAnweisungAssigned));

            foreach (var anweisung in entity.Anweisungen)
            {
                summary.Merge(_businessService.Validation().Validate(anweisung));
            }

            foreach (var beschraenkung in entity.Beschraenkungen)
            {
                summary.Merge(_businessService.Validation().Validate(beschraenkung));
            }

            if (!entity.IsTransient && entity.ProduktmerkmalZuordnungen.Count == 0)
                summary.Add(new ValidationResult(Resources.ProduktversionValidator_NoProduktmerkmalAssigned));

            foreach (var zuordnung in entity.ProduktmerkmalZuordnungen)
            {
                summary.Merge(_businessService.Validation().Validate(zuordnung));

                // check if at least one Auspraegung of each Produktmerkmal exists
                var exists = entity.Auspraegungen.Any(x => x.ProduktmerkmalId == zuordnung.ProduktmerkmalId);

                if (!exists)
                {
                    var produktmerkmal = _businessService.Crud<Produktmerkmal>().LoadById(zuordnung.ProduktmerkmalId);
                    summary.Add(new ValidationResult(string.Format(Resources.ProduktversionValidator_NoAuspraegungOfProduktmerkmalAssigned, produktmerkmal.Bezeichnung)));
                }
            }

            if (!entity.IsTransient && entity.Auspraegungen.Count == 0)
                summary.Add(new ValidationResult(Resources.ProduktversionValidator_NoAuspraegungAssigned));

            foreach (var auspraegung in entity.Auspraegungen)
            {
                summary.Merge(_businessService.Validation().Validate(auspraegung));

                // check if the Produktmerkmal of any Auspraegung is assigned
                var exists = entity.ProduktmerkmalZuordnungen.Any(x => x.ProduktmerkmalId == auspraegung.ProduktmerkmalId);

                if (!exists)
                {
                    var produktmerkmal = _businessService.Crud<Produktmerkmal>().LoadById(auspraegung.ProduktmerkmalId);
                    summary.Add(new ValidationResult(string.Format(Resources.ProduktversionValidator_MissingProduktmerkmalOfAuspraegung, produktmerkmal.Bezeichnung, auspraegung.Bezeichnung)));
                }
            }

            return summary;
        }

        /// <summary>
        /// <see cref="IValidator.ValidateDelete"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary ValidateDelete(Produktversion entity)
        {
            throw new System.NotImplementedException();
        }
    }
}
