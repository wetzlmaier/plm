using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using EplusE.Inspire.Common.Windows;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.ViewModel;
using Syncfusion.Windows.Tools.Controls;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// Interface extension for <see cref="IViewModel"/> for editing <see cref="Anweisung"/>.
    /// </summary>
    public interface IAnweisungEditViewModel : IMasterDataEditViewModel<Anweisung>
    {
        /// <summary>
        /// Gets or sets the assigned <see cref="ProduktversionId"/>.
        /// </summary>
        long ProduktversionId { get; set; }

        /// <summary>
        /// The <see cref="IViewModel"/> for selecting a <see cref="Bild"/>.
        /// </summary>
        IModalDialogViewModel BildSelectViewModel { get; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for copying content to the clipboard.
        /// </summary>
        ICommandViewModel CopyCommand { get; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for clipboard paste.
        /// </summary>
        ICommandViewModel PasteCommand { get; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for cutting content.
        /// </summary>
        ICommandViewModel CutCommand { get; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for deleting content.
        /// </summary>
        ICommandViewModel DeleteCommand { get; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for inserting pictures.
        /// </summary>
        ICommandViewModel InsertPictureCommand { get; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for inserting tables.
        /// </summary>
        ICommandViewModel InsertTableCommand { get; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for inserting horizontal lines.
        /// </summary>
        ICommandViewModel InsertLineCommand { get; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for undo changes.
        /// </summary>
        ICommandViewModel UndoCommand { get; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for redo changes.
        /// </summary>
        ICommandViewModel RedoCommand { get; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for numbering lists.
        /// </summary>
        ICommandViewModel NumberingCommand { get; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for bulleted lists.
        /// </summary>
        ICommandViewModel BulletsCommand { get; }

        /// <summary>
        /// The <see cref="ICommandViewModel"/> inserts a <see cref="TableRow"/> below the current row.
        /// </summary>
        ICommandViewModel InsertRowBelowCommand { get; }

        /// <summary>
        /// The <see cref="ICommandViewModel"/> inserts a <see cref="TableRow"/> above the current row.
        /// </summary>
        ICommandViewModel InsertRowAboveCommand { get; }

        /// <summary>
        /// The <see cref="ICommandViewModel"/> inserts a <see cref="TableColumn"/> left to the current column.
        /// </summary>
        ICommandViewModel InsertColumnLeftCommand { get; }

        /// <summary>
        /// The <see cref="ICommandViewModel"/> inserts a <see cref="TableColumn"/> right to the current column.
        /// </summary>
        ICommandViewModel InsertColumnRightCommand { get; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for deleting <see cref="TableRow"/>.
        /// </summary>
        ICommandViewModel DeleteRowCommand { get; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for deleting <see cref="TableColumn"/>.
        /// </summary>
        ICommandViewModel DeleteColumnCommand { get; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for deleting <see cref="Table"/>.
        /// </summary>
        ICommandViewModel DeleteTableCommand { get; }

        /// <summary>
        /// The <see cref="ICommandViewModel"/> shows a properties dialog for <see cref="Table"/> or <see cref="Image"/>.
        /// </summary>
        ICommandViewModel PropertiesCommand { get; }

        /// <summary>
        /// The <see cref="ObservableCollection{StyleInfo}"/> of available <see cref="StyleInfo"/>.
        /// </summary>
        ObservableCollection<StyleInfo> Styles { get; set; }

        /// <summary>
        /// The <see cref="ICollectionView"/> for the styles shown in the <see cref="RibbonGallery"/>.
        /// </summary>
        ICollectionView ContextStyles { get; }

        /// <summary>
        /// Gets or sets the selected <see cref="StyleInfo"/> in the <see cref="RibbonGallery"/>.
        /// </summary>
        StyleInfo SelectedStyle { get; set; }

        /// <summary>
        /// Gets or sets the edited <see cref="FlowDocument"/>.
        /// </summary>
        FlowDocument Document { get; set; }

        /// <summary>
        /// Gets or sets the current <see cref="TextSelection"/>.
        /// </summary>
        TextSelection Selection { get; set; }

        /// <summary>
        /// Gets or sets the current caret position.
        /// </summary>
        TextPointer CaretPosition { get; set; }

        /// <summary>
        /// <see cref="IViewModel"/> for editing a <see cref="Prozessmodul"/>.
        /// </summary>
        IModalDialogViewModel ProzessmodulEditViewModel { get; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for adding a <see cref="Prozessmodul"/>.
        /// </summary>
        ICommandViewModel AddProzessmodulCommand { get; }

        /// <summary>
        /// The collection of available <see cref="Prozessmodul"/>.
        /// </summary>
        TrackableCollection<Prozessmodul> Prozessmodule { get; set; }

        /// <summary>
        /// The selected <see cref="Prozessmodul"/>.
        /// </summary>
        Prozessmodul Prozessmodul { get; set; }

        /// <summary>
        /// The collection of available <see cref="Anweisungstyp"/>.
        /// </summary>
        TrackableCollection<Anweisungstyp> Anweisungstypen { get; set; }

        /// <summary>
        /// The selected <see cref="Anweisungstyp"/>.
        /// </summary>
        Anweisungstyp Anweisungstyp { get; set; }

        /// <summary>
        /// The collection of available <see cref="Produktionsmethoden"/>.
        /// </summary>
        ObservableCollection<EnumViewModel<int>> Produktionsmethoden { get; }

        /// <summary>
        /// The selected <see cref="Produktionsmethoden"/>.
        /// </summary>
        EnumViewModel<int> Produktionsmethode { get; set; }

        /// <summary>
        /// <see cref="ICommand"/> that will be executed, when the <see cref="Document"/> text has been changed.
        /// </summary>
        ICommand TextChanged { get; }
    }
}