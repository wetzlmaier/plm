using System.Collections.Generic;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic
{
    /// <summary>
    /// Interface for <see cref="Variante"/> management.
    /// </summary>
    public interface IVarianteService
    {
        /// <summary>
        /// Loads and returns all <see cref="Auspraegung"/> for the specified <see cref="Produktmerkmal"/>.
        /// </summary>
        /// <param name="produktmerkmal">The specified <see cref="Produktmerkmal"/>.</param>
        /// <returns>All <see cref="Auspraegung"/> for the specified <see cref="Produktmerkmal"/>.</returns>
        IList<Auspraegung> LoadAllAuspraegungen(Produktmerkmal produktmerkmal);

        /// <summary>
        /// Loads and returns all <see cref="Auspraegung"/> for the specified id of <see cref="Produktmerkmal"/>.
        /// </summary>
        /// <param name="produktmerkmalId">The specified id of <see cref="Produktmerkmal"/>.</param>
        /// <returns>All <see cref="Auspraegung"/> for the specified <see cref="Produktmerkmal"/>.</returns>
        IList<Auspraegung> LoadAllAuspraegungen(long produktmerkmalId);
        
        /// <summary>
        /// Loads and returns the <see cref="Auspraegung"/> specified by the assigned <see cref="Produktmerkmal"/> and its description.
        /// </summary>
        /// <param name="produktmerkmal">The <see cref="Produktmerkmal"/>.</param>
        /// <param name="bezeichnung">The description.</param>
        /// <returns>The entity specified by its description.</returns>
        Auspraegung LoadAuspraegungByBezeichnung(Produktmerkmal produktmerkmal, string bezeichnung);

        /// <summary>
        /// Loads and returns the <see cref="Auspraegung"/> specified by the assigned <see cref="Produktmerkmal"/> and its <see cref="Auspraegung.Bestellcode"/>.
        /// </summary>
        /// <param name="produktmerkmal">The <see cref="Produktmerkmal"/>.</param>
        /// <param name="bestellcode">The <see cref="Auspraegung.Bestellcode"/>.</param>
        /// <returns>The entity specified by its description.</returns>
        Auspraegung LoadAuspraegungByBestellcode(Produktmerkmal produktmerkmal, string bestellcode);
    }
}
