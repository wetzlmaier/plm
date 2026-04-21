using EplusE.Inspire.DomainModel;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// Interface extension for <see cref="IViewModel"/> for editing <see cref="Prozessmodul"/>.
    /// </summary>
    public interface IProzessmodulEditViewModel : IMasterDataEditViewModel<Prozessmodul>
    {
        /// <summary>
        /// The collection of available <see cref="Arbeitsplatzgruppe"/>.
        /// </summary>
        TrackableCollection<Arbeitsplatzgruppe> Arbeitsplatzgruppen { get; set; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for adding a <see cref="Arbeitsplatzgruppe"/>.
        /// </summary>
        ICommandViewModel AddArbeitsplatzgruppeCommand { get; }

        /// <summary>
        /// <see cref="IViewModel"/> for editing a <see cref="Arbeitsplatzgruppe"/>.
        /// </summary>
        IModalDialogViewModel EditViewModel { get; }

        /// <summary>
        /// The selected <see cref="Arbeitsplatzgruppe"/>.
        /// </summary>
        Arbeitsplatzgruppe Arbeitsplatzgruppe { get; set; }
    }
}