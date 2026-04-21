using System.Collections.Generic;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic
{
    /// <summary>
    /// Interface for approval service.
    /// </summary>
    public interface IFreigabeService
    {
        /// <summary>
        /// Gets a <see cref="IDictionary{TKey,TValue}"/> of cached <see cref="Status"/>.
        /// </summary>
        IDictionary<FreigabeStatus, Status> Status { get; }

        /// <summary>
        /// Creates a new <see cref="Statusverlauf"/> entry for the specified <see cref="FreigabeStatus"/>.
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        Statusverlauf CreateStatusverlauf(FreigabeStatus status);
    }
}
