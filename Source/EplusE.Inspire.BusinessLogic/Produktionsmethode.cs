using EplusE.Inspire.BusinessLogic.Properties;
using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic
{
    /// <summary>
    /// Enums for <see cref="Anweisung.Produktionsmethode"/>.
    /// </summary>
    public enum Produktionsmethode
    {
        /// <summary>
        /// Einstufig
        /// </summary>
        [LocalizedDisplayName(typeof(Produktionsmethode), "Einstufig", typeof(Resources))]
        Einstufig,

        /// <summary>
        /// Mehrstufig
        /// </summary>
        [LocalizedDisplayName(typeof(Produktionsmethode), "Mehrstufig", typeof(Resources))]
        Mehrstufig,
    }
}
