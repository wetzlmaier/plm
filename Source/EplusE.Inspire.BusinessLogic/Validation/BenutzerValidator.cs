using System;
using System.ComponentModel.DataAnnotations;
using EplusE.Inspire.BusinessLogic.Properties;
using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic.Validation
{
    /// <summary>
    /// <see cref="IValidator"/> for <see cref="Benutzer"/>.
    /// </summary>
    public class BenutzerValidator : ValidatorBase<Benutzer>
    {
        /// <summary>
        /// <see cref="IBusinessService"/> for derived classes.
        /// </summary>
        private readonly IBusinessService _businessService;

        /// <summary>
        /// Initializes a new instance of the <see cref="BenutzerValidator"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        public BenutzerValidator(IBusinessService businessService)
        {
            _businessService = businessService;
        }

        /// <summary>
        /// <see cref="IValidator.Validate"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary Validate(Benutzer entity)
        {
            var summary = new ValidationSummary();

            var existingEntity = _businessService.Benutzer().LoadBenutzer(entity.Name);
            if (existingEntity != null && (!new EntityComparer<Benutzer>().Equals(existingEntity, entity) || entity.IsTransient))
                summary.Add(new ValidationResult(Resources.BenutzerValidator_EntityWithNameAlreadyExists));

            return summary;
        }

        /// <summary>
        /// <see cref="IValidator.ValidateDelete"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override ValidationSummary ValidateDelete(Benutzer entity)
        {
            throw new NotImplementedException();
        }
    }
}
