using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic
{
    /// <summary>
    /// Interface for user management.
    /// </summary>
    public interface IBenutzerService
    {
        /// <summary>
        /// Creates and returns a new <see cref="Benutzer"/> with the specified name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>A new <see cref="Benutzer"/> with the specified name.</returns>
        Benutzer CreateBenutzer(string name);

        /// <summary>
        /// Loads and returns the current logged in <see cref="Benutzer"/>.
        /// </summary>
        /// <returns>The current logged in <see cref="Benutzer"/>.</returns>
        Benutzer LoadCurrentBenutzer();

        /// <summary>
        /// Loads and returns the <see cref="Benutzer"/> with the specified name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>The <see cref="Benutzer"/> with the specified name.</returns>
        Benutzer LoadBenutzer(string name);
    }
}
