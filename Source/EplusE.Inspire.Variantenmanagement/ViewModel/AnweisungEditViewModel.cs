using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using EplusE.Inspire.BusinessLogic;
using EplusE.Inspire.Common.Drawing;
using EplusE.Inspire.Common.Linq.Expressions;
using EplusE.Inspire.Common.Windows;
using EplusE.Inspire.Controls;
using EplusE.Inspire.Controls.ViewModel;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Logging;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;
using EplusE.Inspire.Variantenmanagement.Properties;
using GalaSoft.MvvmLight.Command;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for editing <see cref="Anweisung"/>.
    /// </summary>
    [Export(typeof(IAnweisungEditViewModel))]
    [Export(typeof(IMasterDataEditViewModel<Anweisung>))]
    public class AnweisungEditViewModel : MasterDataEditViewModel<Anweisung>, IAnweisungEditViewModel
    {
        private ICollectionView _contextStyles;
        private ObservableCollection<StyleInfo> _styles;
        private StyleInfo _selectedStyle;
        private FlowDocument _document;
        private readonly ModalReferenceEditor _modalBildReferenceEditor;
        private readonly ModalReferenceEditor _modalProzessmodulReferenceEditor;
        private readonly BildCollectionViewModel _collectionViewModel;
        private TextSelection _selection;
        private TextPointer _caretPosition;
        private bool _caretPositionChanging;
        private bool _selectedStyleChanging;
        private EnumViewModel<int> _produktionsmethode;
        private TrackableCollection<Prozessmodul> _prozessmodule;
        private TrackableCollection<Anweisungstyp> _anweisungstypen;
        private readonly IBusinessService _businessService;
        private readonly IMasterDataEditViewModel<Prozessmodul> _prozessmodulEditViewModel;
        private long _produktversionId;

        /// <summary>
        /// Initializes a new instance of the <see cref="AnweisungEditViewModel"/> class. 
        /// </summary>
        /// <param name="businessService">The <see cref="IBusinessService"/>.</param>
        /// <param name="messageService">The <see cref="IMessageService"/>.</param>
        /// <param name="prozessmodulEditViewModel">The <see cref="IProzessmodulEditViewModel"/>.</param>
        /// <param name="bildEditViewModel">The <see cref="IBildEditViewModel"/>.</param>
        [ImportingConstructor]
        public AnweisungEditViewModel(IBusinessService businessService, IMessageService messageService, IProzessmodulEditViewModel prozessmodulEditViewModel, IBildEditViewModel bildEditViewModel)
            : base(Resources.AnweisungEditViewModel_DisplayName, messageService)
        {
            _businessService = businessService;

            Styles = new ObservableCollection<StyleInfo>();

            var font = new Style();
            font.Setters.Add(new Setter(TextElement.FontFamilyProperty, new FontFamily("Tahoma")));

            var style = new Style { BasedOn = font };
            style.Setters.Add(new Setter(TextElement.FontWeightProperty, FontWeights.Normal));
            style.Setters.Add(new Setter(TextElement.FontSizeProperty, 12.0));
            _styles.Add(new StyleInfo("Normal", typeof(TextElement), style));

            style = new Style { BasedOn = font };
            style.Setters.Add(new Setter(TextElement.FontWeightProperty, FontWeights.Bold));
            style.Setters.Add(new Setter(TextElement.FontSizeProperty, 20.0));
            _styles.Add(new StyleInfo("Überschrift 1", typeof(TextElement), style));

            style = new Style { BasedOn = font };
            style.Setters.Add(new Setter(TextElement.FontWeightProperty, FontWeights.Bold));
            style.Setters.Add(new Setter(TextElement.FontSizeProperty, 18.0));
            _styles.Add(new StyleInfo("Überschrift 2", typeof(TextElement), style));

            style = new Style { BasedOn = font };
            style.Setters.Add(new Setter(TextElement.FontWeightProperty, FontWeights.Bold));
            style.Setters.Add(new Setter(TextElement.FontSizeProperty, 16.0));
            _styles.Add(new StyleInfo("Überschrift 3", typeof(TextElement), style));

            style = new Style { BasedOn = font };
            style.Setters.Add(new Setter(TextElement.FontWeightProperty, FontWeights.Bold));
            style.Setters.Add(new Setter(TextElement.FontSizeProperty, 14.0));
            _styles.Add(new StyleInfo("Überschrift 4", typeof(TextElement), style));

            style = new Style { BasedOn = font };
            style.Setters.Add(new Setter(TextElement.FontWeightProperty, FontWeights.Bold));
            style.Setters.Add(new Setter(TextElement.FontSizeProperty, 12.0));
            _styles.Add(new StyleInfo("Überschrift 5", typeof(TextElement), style));

            style = new Style { BasedOn = font };
            style.Setters.Add(new Setter(TextElement.FontStyleProperty, FontStyles.Italic));
            style.Setters.Add(new Setter(TextElement.FontWeightProperty, FontWeights.Bold));
            style.Setters.Add(new Setter(TextElement.ForegroundProperty, Brushes.Red));
            style.Setters.Add(new Setter(TextElement.FontSizeProperty, 12.0));
            _styles.Add(new StyleInfo("Warnung", typeof(TextElement), style));
            SelectedStyle = _styles[0];

            style = new Style {BasedOn = font };
            style.Setters.Add(new Setter(TextElement.FontWeightProperty, FontWeights.Normal));
            style.Setters.Add(new Setter(TextElement.FontSizeProperty, 12.0));
            style.Setters.Add(new Setter(Block.BorderBrushProperty, Brushes.Red));
            style.Setters.Add(new Setter(Block.BorderThicknessProperty, new Thickness(5)));
            _styles.Add(new StyleInfo("Starker Rand", typeof(Table), style));

            ContextStyles = CollectionViewSource.GetDefaultView(_styles);

            Document = CreateEmptyDocument();

            CopyCommand = CommonCommands.CreateCopyCommand(ApplicationCommands.Copy);
            RegisterCommand(CopyCommand);
            PasteCommand = CommonCommands.CreatePasteCommand(ApplicationCommands.Paste);
            RegisterCommand(PasteCommand);
            CutCommand = CommonCommands.CreateCutCommand(ApplicationCommands.Cut);
            RegisterCommand(CutCommand);
            DeleteCommand = CommonCommands.CreateDeleteCommand(ApplicationCommands.Delete);
            RegisterCommand(DeleteCommand);

            var insertPictureCommand = new RoutedCommand("InsertPicture", typeof(BindableRichTextBox));
            CommandManager.RegisterClassCommandBinding(typeof(BindableRichTextBox), new CommandBinding(insertPictureCommand, InsertPicture, CanInsertTableOrPicture));
            InsertPictureCommand = CommonCommands.CreatePictureCommand(insertPictureCommand);

            InsertTableCommand = CommonCommands.CreateTableCommand(RichTextBoxCommands.InsertTableCommand);
            InsertLineCommand = CommonCommands.CreateLineCommand(RichTextBoxCommands.InsertLineCommand);

            UndoCommand = CommonCommands.CreateUndoCommand(ApplicationCommands.Undo);
            RegisterCommand(UndoCommand);
            RedoCommand = CommonCommands.CreateRedoCommand(ApplicationCommands.Redo);
            RegisterCommand(RedoCommand);

            NumberingCommand = CommonCommands.CreateNumberingCommand(EditingCommands.ToggleNumbering);
            NumberingCommand.ImageSize = ImageSize.Size16X16;
            RegisterCommand(NumberingCommand);
            BulletsCommand = CommonCommands.CreateBulletsCommand(EditingCommands.ToggleBullets);
            BulletsCommand.ImageSize = ImageSize.Size16X16;
            RegisterCommand(BulletsCommand);

            InsertRowBelowCommand = CommonCommands.CreateInsertRowBelowCommand(RichTextBoxCommands.InsertRowBelowCommand);
            InsertRowBelowCommand.ImageSize = ImageSize.Size16X16;
            InsertRowAboveCommand = CommonCommands.CreateInsertRowAboveCommand(RichTextBoxCommands.InsertRowAboveCommand);
            InsertRowAboveCommand.ImageSize = ImageSize.Size16X16;
            InsertColumnLeftCommand = CommonCommands.CreateInsertColumnLeftCommand(RichTextBoxCommands.InsertColumnLeftCommand);
            InsertColumnLeftCommand.ImageSize = ImageSize.Size16X16;
            InsertColumnRightCommand = CommonCommands.CreateInsertColumnRightCommand(RichTextBoxCommands.InsertColumnRightCommand);
            InsertColumnRightCommand.ImageSize = ImageSize.Size16X16;
            DeleteRowCommand = CommonCommands.CreateDeleteRowCommand(RichTextBoxCommands.DeleteRowCommand);
            DeleteRowCommand.ImageSize = ImageSize.Size16X16;
            DeleteColumnCommand = CommonCommands.CreateDeleteColumnCommand(RichTextBoxCommands.DeleteColumnCommand);
            DeleteColumnCommand.ImageSize = ImageSize.Size16X16;
            DeleteTableCommand = CommonCommands.CreateDeleteTableCommand(RichTextBoxCommands.DeleteTableCommand);
            DeleteTableCommand.ImageSize = ImageSize.Size16X16;

            PropertiesCommand = CommonCommands.CreatePropertiesCommand(RichTextBoxCommands.EditPropertiesCommand);
            RegisterCommand(PropertiesCommand);

            _collectionViewModel = new BildCollectionViewModel(businessService, messageService, bildEditViewModel);

            _modalBildReferenceEditor = new ModalReferenceEditor(_collectionViewModel)
                                        {
                                            Title = _collectionViewModel.DisplayName,
                                            Icon = InsertPictureCommand.ImageSource,
                                            DialogResizeMode = ResizeMode.CanResizeWithGrip
                                        };

            //ContextStyles.Filter=new Predicate<object>(p=>true);

            var produktionsmethoden = new List<EnumViewModel<int>>
                               {
                                   new EnumViewModel<int> {Enum = BusinessLogic.Produktionsmethode.Einstufig},
                                   new EnumViewModel<int> {Enum = BusinessLogic.Produktionsmethode.Mehrstufig}
                               };

            produktionsmethoden.Sort((x, y) => string.Compare(x.Name, y.Name, StringComparison.CurrentCulture));

            Produktionsmethoden = new ObservableCollection<EnumViewModel<int>>(produktionsmethoden);
            Produktionsmethode = produktionsmethoden[0];

            AddProzessmodulCommand = CommonCommands.CreateAddNewCommand(new RelayCommand(AddProzessmodul));
            AddProzessmodulCommand.ImageSize = ImageSize.Size16X16;
            AddProzessmodulCommand.TextVisibility = Visibility.Hidden;

            _prozessmodulEditViewModel = prozessmodulEditViewModel;
            _modalProzessmodulReferenceEditor = new ModalEntityEditor<Prozessmodul>(businessService, messageService, prozessmodulEditViewModel) { Title = AddProzessmodulCommand.DisplayName, Icon = AddProzessmodulCommand.ImageSource };

            TextChanged=new RelayCommand(DocumentTextChanged);

            PropertyChanged += AnweisungEditViewModelPropertyChanged;
        }

        FlowDocument CreateEmptyDocument()
        {
            var run = new Run(string.Empty);
            run.SetResourceReference(FrameworkContentElement.StyleProperty, "Normal");
            var para = new Paragraph(run);
            return new FlowDocument(para);
        }

        void AnweisungEditViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == ExpressionHelper.GetPropertyPath(() => Model) && Model != null)
            {
                UpdateDocument();
            }
        }

        /// <summary>
        /// <see cref="IAnweisungEditViewModel.ProzessmodulEditViewModel"/>
        /// </summary>
        public IModalDialogViewModel ProzessmodulEditViewModel
        {
            get { return _modalProzessmodulReferenceEditor.EditViewModel; }
        }

        /// <summary>
        /// <see cref="IAnweisungEditViewModel.AddProzessmodulCommand"/>
        /// </summary>
        public ICommandViewModel AddProzessmodulCommand { get; private set; }

        private void AddProzessmodul()
        {
            Prozessmodul = null;

            _prozessmodulEditViewModel.Model = _businessService.Crud<Prozessmodul>().Create();
            ProzessmodulEditViewModel.IsOpen = true;

            if (ProzessmodulEditViewModel.DialogResult.HasValue && ProzessmodulEditViewModel.DialogResult.Value && _prozessmodulEditViewModel.IsChanged)
            {
                try
                {
                    using (new WaitCursor())
                    {
                        _businessService.Crud<Prozessmodul>().Save(_prozessmodulEditViewModel.Model);
                        Prozessmodule.Add(_prozessmodulEditViewModel.Model);
                        Prozessmodule.Sort(new EntityComparer<Prozessmodul>(x => x.Bezeichnung));
                        Prozessmodul = _prozessmodulEditViewModel.Model;
                    }
                }
                catch (Exception ex)
                {
                    Logger.Write(new ExceptionLogEntry(ex));
                    MessageService.ShowError(ex.Message);
                }
            }
        }

        /// <summary>
        /// <see cref="IAnweisungEditViewModel.Prozessmodule"/>
        /// </summary>
        public TrackableCollection<Prozessmodul> Prozessmodule
        {
            get
            {
                if (_prozessmodule == null)
                {
                    _prozessmodule = new TrackableCollection<Prozessmodul>();
                    foreach (var prozessmodul in from a in _businessService.Crud<Prozessmodul>().LoadAll() orderby a.Bezeichnung select a)
                        _prozessmodule.Add(prozessmodul);
                }
                return _prozessmodule;
            }
            set
            {
                if (_prozessmodule == value)
                    return;

                _prozessmodule = value;
                RaisePropertyChanged(() => Prozessmodule);
            }
        }

        /// <summary>
        /// <see cref="IAnweisungEditViewModel.Prozessmodul"/>
        /// </summary>
        public Prozessmodul Prozessmodul
        {
            get
            {
                return (from p in Prozessmodule
                        where p.Id == Model.ProzessmodulId
                        select p).SingleOrDefault();
            }
            set
            {
                if (Model.Prozessmodul == value)
                    return;

                Model.Prozessmodul = value;
                RaisePropertyChanged(() => Prozessmodul);
            }
        }

        /// <summary>
        /// <see cref="IAnweisungEditViewModel.Anweisungstypen"/>
        /// </summary>
        public TrackableCollection<Anweisungstyp> Anweisungstypen
        {
            get
            {
                if (_anweisungstypen == null)
                {
                    _anweisungstypen = new TrackableCollection<Anweisungstyp>();
                    foreach (var anweisungstyp in from a in _businessService.Crud<Anweisungstyp>().LoadAll() orderby a.Bezeichnung select a)
                        _anweisungstypen.Add(anweisungstyp);
                }
                return _anweisungstypen;
            }
            set
            {
                if (_anweisungstypen == value)
                    return;

                _anweisungstypen = value;
                RaisePropertyChanged(() => Anweisungstypen);
            }
        }

        /// <summary>
        /// <see cref="IAnweisungEditViewModel.Anweisungstyp"/>
        /// </summary>
        public Anweisungstyp Anweisungstyp
        {
            get
            {
                return (from p in Anweisungstypen
                        where p.Id == Model.AnweisungstypId
                        select p).SingleOrDefault();
            }
            set
            {
                if (Model.Anweisungstyp == value)
                    return;

                Model.Anweisungstyp = value;
                RaisePropertyChanged(() => Anweisungstyp);
            }
        }

        /// <summary>
        /// <see cref="IAnweisungEditViewModel.Produktionsmethoden"/>
        /// </summary>
        public ObservableCollection<EnumViewModel<int>> Produktionsmethoden { get; private set; }

        /// <summary>
        /// <see cref="IAnweisungEditViewModel.Produktionsmethode"/>
        /// </summary>
        public EnumViewModel<int> Produktionsmethode
        {
            get
            {
                return _produktionsmethode;
            }
            set
            {
                if (_produktionsmethode == value)
                    return;

                _produktionsmethode = value;
                RaisePropertyChanged(() => Produktionsmethode);

                if (Model != null)
                    Model.Produktionsmethode = Produktionsmethode.Value;
            }
        }

        /*
        private void Save()
        {
            using (var fs = File.OpenWrite("style.xaml"))
            {
                XamlWriter.Save(new List<StyleInfo>(Styles).ToArray(), fs);
                fs.SetLength(fs.Position);
            }

            using (var fs = File.OpenWrite("doc.xaml"))
            {
                XamlWriter.Save(Document, fs);
                fs.SetLength(fs.Position);
            }
        }*/

        /// <summary>
        /// <see cref="IAnweisungEditViewModel.ProduktversionId"/>
        /// </summary>
        public long ProduktversionId
        {
            get
            {
                return _produktversionId;
            }
            set
            {
                if (_produktversionId == value)
                    return;

                _produktversionId = value;
                RaisePropertyChanged(() => ProduktversionId);
            }
        }

        /// <summary>
        /// <see cref="MasterDataEditViewModel{T}.OnModelPropertyChanged"/>
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected override void OnModelPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            base.OnModelPropertyChanged(sender, e);

            if (Model != null)
            {
                if (ProduktversionId == 0)
                    ProduktversionId = Model.ProduktversionId;
                else
                    Model.ProduktversionId = ProduktversionId;
            }
        }

        /// <summary>
        /// The <see cref="IViewModel"/> for selecting a <see cref="Bild"/>.
        /// </summary>
        public IModalDialogViewModel BildSelectViewModel
        {
            get { return _modalBildReferenceEditor.EditViewModel; }
        }

        private void CanInsertTableOrPicture(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = RichTextBoxCommands.InsertPictureCommand.CanExecute(sender);
        }

        private void InsertPicture(object sender, ExecutedRoutedEventArgs e)
        {
            var richTextBox = (BindableRichTextBox)sender;

            TextPointer textPosition = richTextBox.Selection.Start;

            if (null != RichTextBoxHelper.GetImageAncestor(textPosition))
            {
                //EditPictureProperties(richTextBox, executedRoutedEventArgs);
                return;
            }

            if (!richTextBox.Selection.IsEmpty)
            {
                richTextBox.Selection.Text = string.Empty;
            }

            TextPointer insertionPosition = richTextBox.Selection.Start;

            _modalBildReferenceEditor.EditViewModel.IsOpen = true;
            if (_modalBildReferenceEditor.EditViewModel.DialogResult.HasValue && _modalBildReferenceEditor.EditViewModel.DialogResult.Value
                && _modalBildReferenceEditor.EditViewModel.IsValid)
            {
                var imageSource = new DbImageSource { Identifier = _collectionViewModel.SelectedItem.Bezeichnung };

                // Split current paragraph at insertion position
                insertionPosition = insertionPosition.InsertParagraphBreak();
                Paragraph paragraph = insertionPosition.Paragraph;

                Debug.Assert(paragraph != null);
                paragraph.Inlines.Add(new Image { Source = imageSource, Stretch = Stretch.None });
            }

        }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for copying content to the clipboard.
        /// </summary>
        public ICommandViewModel CopyCommand { get; private set; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for clipboard paste.
        /// </summary>
        public ICommandViewModel PasteCommand { get; private set; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for cutting content.
        /// </summary>
        public ICommandViewModel CutCommand { get; private set; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for deleting content.
        /// </summary>
        public ICommandViewModel DeleteCommand { get; private set; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for inserting pictures.
        /// </summary>
        public ICommandViewModel InsertPictureCommand { get; private set; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for inserting tables.
        /// </summary>
        public ICommandViewModel InsertTableCommand { get; private set; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for inserting horizontal lines.
        /// </summary>
        public ICommandViewModel InsertLineCommand { get; private set; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for undo changes.
        /// </summary>
        public ICommandViewModel UndoCommand { get; private set; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for redo changes.
        /// </summary>
        public ICommandViewModel RedoCommand { get; private set; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for numbering lists.
        /// </summary>
        public ICommandViewModel NumberingCommand { get; private set; }
        
        /// <summary>
        /// <see cref="ICommandViewModel"/> for bulleted lists.
        /// </summary>
        public ICommandViewModel BulletsCommand { get; private set; }

        /// <summary>
        /// The <see cref="ICommandViewModel"/> inserts a <see cref="TableRow"/> below the current row.
        /// </summary>
        public ICommandViewModel InsertRowBelowCommand { get; private set; }

        /// <summary>
        /// The <see cref="ICommandViewModel"/> inserts a <see cref="TableRow"/> above the current row.
        /// </summary>
        public ICommandViewModel InsertRowAboveCommand { get; private set; }

        /// <summary>
        /// The <see cref="ICommandViewModel"/> inserts a <see cref="TableColumn"/> left to the current column.
        /// </summary>
        public ICommandViewModel InsertColumnLeftCommand { get; private set; }

        /// <summary>
        /// The <see cref="ICommandViewModel"/> inserts a <see cref="TableColumn"/> right to the current column.
        /// </summary>
        public ICommandViewModel InsertColumnRightCommand { get; private set; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for deleting <see cref="TableRow"/>.
        /// </summary>
        public ICommandViewModel DeleteRowCommand { get; private set; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for deleting <see cref="TableColumn"/>.
        /// </summary>
        public ICommandViewModel DeleteColumnCommand { get; private set; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for deleting <see cref="Table"/>.
        /// </summary>
        public ICommandViewModel DeleteTableCommand { get; private set; }

        /// <summary>
        /// The <see cref="ICommandViewModel"/> shows a properties dialog for <see cref="Table"/> or <see cref="Image"/>.
        /// </summary>
        public ICommandViewModel PropertiesCommand { get; private set; }

        /// <summary>
        /// The <see cref="ObservableCollection{StyleInfo}"/> of available <see cref="StyleInfo"/>.
        /// </summary>
        public ObservableCollection<StyleInfo> Styles
        {
            get
            {
                return _styles;
            }
            set
            {
                if (_styles == value)
                    return;

                _styles = value;
                RaisePropertyChanged(() => Styles);
            }
        }

        /// <summary>
        /// The <see cref="ICollectionView"/> for the styles shown in the ribbon gallery.
        /// </summary>
        public ICollectionView ContextStyles
        {
            get
            {
                return _contextStyles;
            }
            private set
            {
                if (_contextStyles == value)
                    return;

                _contextStyles = value;
                RaisePropertyChanged(() => ContextStyles);
            }
        }

        /// <summary>
        /// Gets or sets the selected <see cref="StyleInfo"/> in the ribbon gallery.
        /// </summary>
        public StyleInfo SelectedStyle
        {
            get
            {
                return _selectedStyle;
            }
            set
            {
                if (_selectedStyle == value)
                    return;

                _selectedStyle = value;
                RaisePropertyChanged(() => SelectedStyle);
                OnSelectedStyleChanged();
            }
        }

        /// <summary>
        /// Gets or sets the edited <see cref="FlowDocument"/>.
        /// </summary>
        public FlowDocument Document
        {
            get
            {
                return _document;
            }
            set
            {
                if (_document == value)
                    return;

                _document = value;
                RaisePropertyChanged(() => Document);
            }
        }

        /// <summary>
        /// <see cref="IAnweisungEditViewModel.TextChanged"/>
        /// </summary>
        public ICommand TextChanged { get; private set; }

        private void DocumentTextChanged()
        {
            UpdateText();
        }

        void UpdateText()
        {
            using (var stream = new MemoryStream())
            {
                XamlWriter.Save(Document, stream);

                if (Model!=null)
                    Model.Text = Encoding.Default.GetString(stream.ToArray());
            }
        }

        void UpdateDocument()
        {
            if (string.IsNullOrEmpty(Model.Text))
                Document = CreateEmptyDocument();
            else
            {
                using (var stream = new MemoryStream(Encoding.Default.GetBytes(Model.Text)))
                {
                    Document = (FlowDocument)XamlReader.Load(stream);
                }
            }
        }

        /// <summary>
        /// Gets or sets the current <see cref="TextSelection"/>.
        /// </summary>
        public TextSelection Selection
        {
            get
            {
                return _selection;
            }
            set
            {
                if (_selection == value)
                    return;

                _selection = value;
                RaisePropertyChanged(() => Selection);
            }
        }

        /// <summary>
        /// Gets or sets the current caret position.
        /// </summary>
        public TextPointer CaretPosition
        {
            get
            {
                return _caretPosition;
            }
            set
            {
                if (_caretPosition == value)
                    return;

                _caretPosition = value;
                RaisePropertyChanged(()=>CaretPosition);
                OnCarentPositionChanged();
            }
        }

        /// <summary>
        /// Called when the <see cref="CaretPosition"/> property has been changed.
        /// </summary>
        protected virtual void OnCarentPositionChanged()
        {
            if (!_selectedStyleChanging && Selection.Start.Parent is Run)
            {
                _caretPositionChanging = true;
                var run = (Run) Selection.Start.Parent;
                var value=run.GetValue(FrameworkContentElement.StyleProperty);

                SelectedStyle = (from s in Styles where s.Style==value select s).First();
                _caretPositionChanging = false;
            }
        }

        /// <summary>
        /// Called when the <see cref="SelectedStyle"/> property has been changed.
        /// </summary>
        protected virtual void OnSelectedStyleChanged()
        {
            if (!_caretPositionChanging && Selection != null && Selection.Start.Parent is Run)
            {
                _selectedStyleChanging = true;

                var text = Selection.Text;
                Selection.Text = "";
                Selection.Text = text;
                Selection.ClearAllProperties();

                var run = (Run)Selection.Start.Parent;
                run.SetResourceReference(FrameworkContentElement.StyleProperty, SelectedStyle.Name);

                _selectedStyleChanging = false;

                UpdateText();
            }
        }
    }
}
