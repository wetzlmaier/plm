using EplusE.Inspire.BusinessLogic.Properties;
using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic
{
    /// <summary>
    /// Enums for <see cref="Status"/> in the approval process.
    /// </summary>
    public enum FreigabeStatus
    {
        /// <summary>
        /// Product is being edited.
        /// </summary>
        [LocalizedDisplayName(typeof(FreigabeStatus), "InBearbeitung", typeof(Resources))]
        InBearbeitung
    }
}
