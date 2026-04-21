using EplusE.Inspire.DomainModel;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// Interface extension for <see cref="IViewModel"/> for editing <see cref="Prozessmodul"/>.
    /// </summary>
    public interface IProduktmerkmalEditViewModel : IMasterDataEditViewModel<Produktmerkmal>
    {
        /// <summary>
        /// The collection of available <see cref="Arbeitsplatzgruppe"/>.
        /// </summary>
        TrackableCollection<Merkmalsgruppe> Merkmalsgruppen { get; set; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for adding a <see cref="Merkmalsgruppe"/>.
        /// </summary>
        ICommandViewModel AddMerkmalsgruppeCommand { get; }

        /// <summary>
        /// <see cref="IViewModel"/> for editing a <see cref="Merkmalsgruppe"/>.
        /// </summary>
        IModalDialogViewModel EditViewModel { get; }

        /// <summary>
        /// The selected <see cref="Merkmalsgruppe"/>.
        /// </summary>
        Merkmalsgruppe Merkmalsgruppe { get; set; }

        /// <summary>
        /// The <see cref="IViewModel"/> for editing the assigned <see cref="Auspraegung"/>.
        /// </summary>
        IAuspraegungCollectionViewModel AuspraegungCollectionViewModel { get; }
    }
}