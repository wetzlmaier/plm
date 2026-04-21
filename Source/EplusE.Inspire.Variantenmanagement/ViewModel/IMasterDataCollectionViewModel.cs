using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Controls;
using System.Windows.Input;
using EplusE.Inspire.Controls;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.Mvvm.ViewModel;
using EplusE.Inspire.Variantenmanagement.View;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// Interface extension for <see cref="IViewModel"/> for selecting master data entities.
    /// </summary>
    /// <typeparam name="T">The entity type.</typeparam>
    public interface IMasterDataCollectionViewModel<T> : IMasterDataViewModel where T : Entity
    {
        /// <summary>
        /// <see cref="ICommand"/> that is executed, when the <see cref="MasterDataCollectionView"/> has been loaded.
        /// </summary>
        ICommand LoadedCommand { get; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for editing.
        /// </summary>
        ICommandViewModel EditCommand { get; }

        /// <summary>
        /// The selected item in the <see cref="ListView"/>.
        /// </summary>
        T SelectedItem { get; set; }

        /// <summary>
        /// The collection of available items.
        /// </summary>
        TrackableCollection<T> Items { get; }

        /// <summary>
        /// The default <see cref="SortDescription"/> for the <see cref="Items"/>.
        /// </summary>
        SortDescription DefaultOrder { get; set; }

        /// <summary>
        /// The collection of visible <see cref="ColumnDescriptor"/>.
        /// </summary>
        ObservableCollection<ColumnDescriptor> Columns { get; }

        /// <summary>
        /// Collection of <see cref="ICommandViewModel"/> for the <see cref="ToolBar"/>.
        /// </summary>
        ObservableCollection<ICommandViewModel> Commands { get; }

        /// <summary>
        /// <see cref="IViewModel"/> for editing single entities.
        /// </summary>
        IModalDialogViewModel EditViewModel { get; }

        /// <summary>
        /// Returns true, if a preview of the selected entity is available.
        /// </summary>
        bool IsPreviewAvailable { get; }

        /// <summary>
        /// Enables or disables the manual sorting.
        /// </summary>
        bool ManualSortingEnabled { get; }

        /// <summary>
        /// True if the delayed saving of entities is enabled; otherwise, false.
        /// </summary>
        bool SaveDelayed { get; set; }

        /// <summary>
        /// Saves the entities now that are marked for delayed saving.
        /// </summary>
        void SaveChangedEntitiesNow();
    }
}
