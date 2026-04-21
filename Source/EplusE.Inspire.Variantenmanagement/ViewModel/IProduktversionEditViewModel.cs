using System.Collections.ObjectModel;
using System.ComponentModel;
using EplusE.Inspire.Controls;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// Interface extension for <see cref="IViewModel"/> for editing <see cref="Produktversion"/>.
    /// </summary>
    public interface IProduktversionEditViewModel : IMasterDataEditViewModel<Produktversion>
    {
        /// <summary>
        /// Gets or sets a collection of available <see cref="Produktmerkmal"/> for selection.
        /// </summary>
        TrackableCollection<Produktmerkmal> AvailableProduktmerkmale { get; set; }

        /// <summary>
        /// Gets or sets the collection of selected <see cref="Produktmerkmal"/>.
        /// </summary>
        TrackableCollection<Produktmerkmal> SelectedProduktmerkmale { get; set; }

        /// <summary>
        /// The collection of visible <see cref="ColumnDescriptor"/> for <see cref="Produktmerkmal"/>.
        /// </summary>
        ObservableCollection<ColumnDescriptor> ProduktmerkmalColumns { get; }

        /// <summary>
        /// Gets or sets the first item in the current selected <see cref="Produktmerkmal"/>.
        /// </summary>
        Produktmerkmal SelectedProduktmerkmal { get; set; }

        /// <summary>
        /// Gets the <see cref="ProduktmerkmalZuordnungViewModel"/> for the current selected <see cref="Produktmerkmal"/>.
        /// </summary>
        ProduktmerkmalZuordnungViewModel ProduktmerkmalZuordnung { get; }

        /// <summary>
        /// <see cref="SortDescription"/> for the <see cref="Produktmerkmal"/> collection editor.
        /// </summary>
        SortDescription ProduktmerkmalOrder { get; }

        /// <summary>
        /// The <see cref="IViewModel"/> for editing the assigned <see cref="Beschraenkung"/>.
        /// </summary>
        IBeschraenkungCollectionViewModel BeschraenkungCollectionViewModel { get; }

        /// <summary>
        /// The <see cref="IViewModel"/> for editing the assigned <see cref="Anweisung"/>.
        /// </summary>
        IAnweisungCollectionViewModel AnweisungCollectionViewModel { get; }

        /// <summary>
        /// Gets or sets a collection of available <see cref="Auspraegung"/> for selection.
        /// </summary>
        TrackableCollection<Auspraegung> AvailableAuspraegungen { get; set; }

        /// <summary>
        /// Gets or sets the collection of selected <see cref="Auspraegung"/>.
        /// </summary>
        TrackableCollection<Auspraegung> SelectedAuspraegungen { get; set; }

        /// <summary>
        /// The collection of visible <see cref="ColumnDescriptor"/> for <see cref="Auspraegung"/>.
        /// </summary>
        ObservableCollection<ColumnDescriptor> AuspraegungColumns { get; }

        /// <summary>
        /// <see cref="SortDescription"/> for the <see cref="Auspraegung"/> collection editor.
        /// </summary>
        SortDescription AuspraegungOrder { get; }
    }
}
