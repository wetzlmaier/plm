using EplusE.Inspire.BusinessLogic.Properties;
using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic
{
    /// <summary>
    /// Enums for <see cref="Beschraenkung.Verknuepfung"/>.
    /// </summary>
    public enum Verknuepfung
    {
        /// <summary>
        /// Muss
        /// </summary>
        [LocalizedDisplayName(typeof(Verknuepfung), "Muss", typeof(Resources))]
        Muss,

        /// <summary>
        /// Darf nicht
        /// </summary>
        [LocalizedDisplayName(typeof(Verknuepfung), "DarfNicht", typeof(Resources))]
        DarfNicht,
    }
}
