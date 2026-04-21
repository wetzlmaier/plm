using System.Collections.Generic;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic
{
    /// <summary>
    /// Interface for business service that handles <see cref="Produkt"/>.
    /// </summary>
    public interface IProduktService
    {
        /// <summary>
        /// Creates and returns a new <see cref="Produkt"/> with the corresponding <see cref="Produktversion"/> and <see cref="Statusverlauf"/>.
        /// </summary>
        /// <returns>A new <see cref="Produkt"/> with the corresponding <see cref="Produktversion"/> and <see cref="Statusverlauf"/>.</returns>
        Produkt CreateProdukt();

        /// <summary>
        /// Creates and returns a new <see cref="Produktversion"/> for the specified <see cref="Produkt"/>.
        /// </summary>
        /// <param name="produkt">The <see cref="Produkt"/>.</param>
        /// <returns>A new <see cref="Produktversion"/> for the specified <see cref="Produkt"/>.</returns>
        Produktversion CreateProduktversion(Produkt produkt);

        /// <summary>
        /// Returns true, if a <see cref="Produkt"/> with the specified <see cref="Produkt.Nummer"/> already exists.
        /// </summary>
        /// <param name="nummer"></param>
        /// <returns>True, if a <see cref="Produkt"/> with the specified <see cref="Produkt.Nummer"/> already exists.</returns>
        bool ExistsWithNummer(string nummer);

        /// <summary>
        /// Loads and returns the <see cref="Produkt"/> with the specified <see cref="Produkt.Nummer"/>.
        /// </summary>
        /// <param name="nummer"></param>
        /// <returns>The <see cref="Produkt"/> with the specified <see cref="Produkt.Nummer"/>.</returns>
        Produkt LoadByNummer(string nummer);

        /// <summary>
        /// Returns true, if a <see cref="Produkt"/> with the specified version exists.
        /// </summary>
        /// <param name="produkt">The <see cref="Produkt"/>.</param>
        /// <param name="version">The version.</param>
        /// <returns>True, if a <see cref="Produkt"/> with the specified version exists.</returns>
        bool VersionExists(Produkt produkt, int version);

        /// <summary>
        /// Loads and returns the specified <see cref="Produktversion"/> for the <see cref="Produkt"/>.
        /// </summary>
        /// <param name="produkt">The <see cref="Produkt"/>.</param>
        /// <param name="version">The version.</param>
        /// <returns>The specified version for the <see cref="Produkt"/>.</returns>
        Produktversion LoadVersion(Produkt produkt, int version);

        /// <summary>
        /// Loads and returns the collection of <see cref="Anweisung"/> for the specified <see cref="Produktversion"/> id.
        /// </summary>
        /// <param name="version">The <see cref="Produktversion"/></param>
        /// <param name="view">The <see cref="EntityView{T}"/> </param>
        /// <returns>The collection of <see cref="Anweisung"/> for the specified <see cref="Produktversion"/>.</returns>
        IList<Anweisung> LoadAllAnweisungen(Produktversion version, EntityView<Anweisung> view);

        /// <summary>
        /// Loads and returns the collection of <see cref="Anweisung"/> for the specified <see cref="Produktversion"/> id.
        /// </summary>
        /// <param name="versionId">The <see cref="Produktversion"/></param>
        /// <param name="view">The <see cref="EntityView{T}"/> </param>
        /// <returns>The collection of <see cref="Anweisung"/> for the specified <see cref="Produktversion"/>.</returns>
        IList<Anweisung> LoadAllAnweisungen(long versionId, EntityView<Anweisung> view);

        /// <summary>
        /// Loads and returns the collection of <see cref="Beschraenkung"/> for the specified <see cref="Produktversion"/>.
        /// </summary>
        /// <param name="version">The <see cref="Produktversion"/></param>
        /// <returns>The collection of <see cref="Beschraenkung"/> for the specified <see cref="Produktversion"/>.</returns>
        IList<Beschraenkung> LoadAllBeschraenkungen(Produktversion version);

        /// <summary>
        /// Loads and returns the collection of <see cref="Beschraenkung"/> for the specified <see cref="Produktversion"/> id.
        /// </summary>
        /// <param name="versionId">The <see cref="Produktversion"/> id.</param>
        /// <returns>The collection of <see cref="Beschraenkung"/> for the specified <see cref="Produktversion"/> id.</returns>
        IList<Beschraenkung> LoadAllBeschraenkungen(long versionId);

        /// <summary>
        /// Loads and returns the <see cref="Anweisung"/> specified by the assigned <see cref="Produktversion"/> and its description.
        /// </summary>
        /// <param name="version">The <see cref="Produktversion"/>.</param>
        /// <param name="bezeichnung">The description.</param>
        /// <returns>The entity specified by its description.</returns>
        Anweisung LoadAnweisungByBezeichnung(Produktversion version, string bezeichnung);
    }
}
