using System.Collections.Generic;

namespace EplusE.Inspire.Common.ComponentModel
{
    /// <summary>
    /// Provides the display names for properties.
    /// </summary>
    public interface IDisplayNamesProvider
    {
        /// <summary>
        /// The dictionary of available display names.
        /// </summary>
        IDictionary<string, string> DisplayNames { get; }
    }
}
