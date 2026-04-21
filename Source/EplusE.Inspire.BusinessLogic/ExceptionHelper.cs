using System;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity.Validation;
using System.Linq;
using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.Logging;
using ValidationException = EplusE.Inspire.Common.ComponentModel.DataAnnotations.ValidationException;

namespace EplusE.Inspire.BusinessLogic
{
    /// <summary>
    /// Helper class for exception handling
    /// </summary>
    public static class ExceptionHelper
    {
        /// <summary>
        /// Handles the exception.
        /// </summary>
        /// <param name="exception"></param>
        public static Exception HandleException(Exception exception)
        {
            if (exception == null)
                throw new ArgumentNullException("exception");

            Logger.Write(new ExceptionLogEntry(exception));

            switch (exception.GetType().FullName)
            {
                case "System.Data.Entity.Infrastructure.DbUpdateConcurrencyException":
                    return new OptimisticLockingException(exception);

                case "System.Data.Entity.Validation.DbEntityValidationException":

                    var summary = new ValidationSummary();
                    var ex = (DbEntityValidationException)exception;
                    foreach (var validationError in ex.EntityValidationErrors.SelectMany(validationResult => validationResult.ValidationErrors))
                    {
                        summary.Add(new ValidationResult(validationError.ErrorMessage));
                    }

                    return new ValidationException(summary, ex);

                default:
                    return exception;
            }
        }
    }
}
