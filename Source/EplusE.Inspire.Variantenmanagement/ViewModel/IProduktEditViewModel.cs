using EplusE.Inspire.DomainModel;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// Interface extension for <see cref="IViewModel"/> for editing <see cref="Produkt"/>.
    /// </summary>
    public interface IProduktEditViewModel : IMasterDataEditViewModel<Produkt>
    {
        /// <summary>
        /// <see cref="ICommandViewModel"/> for adding a <see cref="Produktgruppe"/>.
        /// </summary>
        ICommandViewModel AddProduktgruppeCommand { get; }

        /// <summary>
        /// The collection of available <see cref="Produktgruppe"/>.
        /// </summary>
        TrackableCollection<Produktgruppe> Produktgruppen { get; set; }

        /// <summary>
        /// <see cref="IViewModel"/> for editing a <see cref="Produktgruppe"/>.
        /// </summary>
        IModalDialogViewModel EditViewModel { get; }

        /// <summary>
        /// The selected <see cref="Produktgruppe"/>.
        /// </summary>
        Produktgruppe Produktgruppe { get; set; }
    }
}
