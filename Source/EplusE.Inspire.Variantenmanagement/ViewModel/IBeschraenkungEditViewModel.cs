using System.Collections.ObjectModel;
using System.Windows.Input;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// Interface extension for <see cref="IViewModel"/> for editing <see cref="Beschraenkung"/>.
    /// </summary>
    public interface IBeschraenkungEditViewModel : IMasterDataEditViewModel<Beschraenkung>
    {
        /// <summary>
        /// Gets or sets the assigned <see cref="Produktversion"/>.
        /// </summary>
        long ProduktversionId { get; set; }

        /// <summary>
        /// Gets the available <see cref="Produktmerkmale"/>
        /// </summary>
        TrackableCollection<Produktmerkmal> Produktmerkmale { get; }

        /// <summary>
        /// <see cref="ICommand"/> for adding a if-value.
        /// </summary>
        ICommand AddWennCommand { get; }

        /// <summary>
        /// <see cref="ICommand"/> for adding a then-value.
        /// </summary>
        ICommand AddDannCommand { get; }

        /// <summary>
        /// Gets the available values for <see cref="Beschraenkung.Verknuepfung"/>.
        /// </summary>
        ObservableCollection<EnumViewModel<int>> Verknuepfungen { get; }

        /// <summary>
        /// Gets or sets the current <see cref="Beschraenkung.Verknuepfung"/>.
        /// </summary>
        EnumViewModel<int> Verknuepfung { get; set; }
    }
}
