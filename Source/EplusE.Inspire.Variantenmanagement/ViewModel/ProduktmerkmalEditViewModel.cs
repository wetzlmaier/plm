using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using EplusE.Inspire.BusinessLogic;
using EplusE.Inspire.Common.Drawing;
using EplusE.Inspire.Common.Linq.Expressions;
using EplusE.Inspire.Common.Windows;
using EplusE.Inspire.Controls;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Logging;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;
using GalaSoft.MvvmLight.Command;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for editing <see cref="Produktmerkmal"/>.
    /// </summary>
    [Export(typeof(IMasterDataEditViewModel<Produktmerkmal>))]
    [Export(typeof(IProduktmerkmalEditViewModel))]
    public class ProduktmerkmalEditViewModel : MasterDataEditViewModel<Produktmerkmal>, IProduktmerkmalEditViewModel
    {
        private readonly IMasterDataEditViewModel<Merkmalsgruppe> _entityEditViewModel;
        private readonly IBusinessService _businessService;
        private readonly ModalEntityEditor<Merkmalsgruppe> _modalReferenceEditor;
        private TrackableCollection<Merkmalsgruppe> _merkmalsgruppen;
        private IAuspraegungCollectionViewModel _auspraegungCollectionViewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProduktmerkmalEditViewModel"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        /// <param name="entityEditViewModel"></param>
        /// <param name="auspraegungEditViewModel"> </param>
        /// <param name="messageService"></param>
        [ImportingConstructor]
        public ProduktmerkmalEditViewModel(IBusinessService businessService, IMerkmalsgruppeEditViewModel entityEditViewModel, IAuspraegungEditViewModel auspraegungEditViewModel, IMessageService messageService)
            : base(Properties.Resources.ProduktmerkmalEditViewModel_DisplayName, messageService)
        {
            _businessService = businessService;

            AddMerkmalsgruppeCommand = CommonCommands.CreateAddNewCommand(new RelayCommand(AddMerkmalsgruppe));
            AddMerkmalsgruppeCommand.ImageSize = ImageSize.Size16X16;
            AddMerkmalsgruppeCommand.TextVisibility = Visibility.Hidden;

            _entityEditViewModel = entityEditViewModel;
            _modalReferenceEditor = new ModalEntityEditor<Merkmalsgruppe>(businessService, messageService, entityEditViewModel) { Title = AddMerkmalsgruppeCommand.DisplayName, Icon = AddMerkmalsgruppeCommand.ImageSource };

            PropertyChanged += ProduktmerkmalEditViewModelPropertyChanged;
        }

        void AuspraegungCollectionViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == IsChangedPropertyName)
            {
                IsChanged |= AuspraegungCollectionViewModel.IsChanged;
                UpdateValid();
            }
        }

        private void ProduktmerkmalEditViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == ExpressionHelper.GetPropertyPath(() => Model))
            {
                AuspraegungCollectionViewModel.ProduktmerkmalId = Model.Id;
            }
        }

        private void AddMerkmalsgruppe()
        {
            Merkmalsgruppe = null;

            _entityEditViewModel.Model = _businessService.Crud<Merkmalsgruppe>().Create();
            EditViewModel.IsOpen = true;

            if (EditViewModel.DialogResult.HasValue && EditViewModel.DialogResult.Value && _entityEditViewModel.IsChanged)
            {
                try
                {
                    using (new WaitCursor())
                    {
                        _businessService.Crud<Merkmalsgruppe>().Save(_entityEditViewModel.Model);
                        Merkmalsgruppen.Add(_entityEditViewModel.Model);
                        Merkmalsgruppen.Sort(new EntityComparer<Merkmalsgruppe>(x => x.Bezeichnung));
                        Merkmalsgruppe = _entityEditViewModel.Model;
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
        /// <see cref="IProduktmerkmalEditViewModel.Merkmalsgruppen"/>
        /// </summary>
        public TrackableCollection<Merkmalsgruppe> Merkmalsgruppen
        {
            get
            {
                if (_merkmalsgruppen == null)
                {
                    _merkmalsgruppen = new TrackableCollection<Merkmalsgruppe>();
                    foreach (var merkmalsgruppe in from a in _businessService.Crud<Merkmalsgruppe>().LoadAll() orderby a.Bezeichnung select a)
                        _merkmalsgruppen.Add(merkmalsgruppe);
                }
                return _merkmalsgruppen;
            }
            set
            {
                if (_merkmalsgruppen == value)
                    return;

                _merkmalsgruppen = value;
                RaisePropertyChanged(() => Merkmalsgruppen);
            }
        }

        /// <summary>
        /// <see cref="IProduktmerkmalEditViewModel.AddMerkmalsgruppeCommand"/>
        /// </summary>
        public ICommandViewModel AddMerkmalsgruppeCommand { get; private set; }

        /// <summary>
        /// <see cref="IProduktmerkmalEditViewModel.EditViewModel"/>
        /// </summary>
        public IModalDialogViewModel EditViewModel
        {
            get { return _modalReferenceEditor.EditViewModel; }
        }

        /// <summary>
        /// <see cref="IProduktmerkmalEditViewModel.Merkmalsgruppe"/>
        /// </summary>
        public Merkmalsgruppe Merkmalsgruppe
        {
            get
            {
                return (from a in Merkmalsgruppen
                        where a.Id == Model.MerkmalsgruppeId
                        select a).SingleOrDefault();
            }
            set
            {
                if (Model.Merkmalsgruppe == value)
                    return;

                Model.Merkmalsgruppe = value;
                RaisePropertyChanged(() => Merkmalsgruppe);
            }
        }

        /// <summary>
        /// <see cref="IProduktmerkmalEditViewModel.AuspraegungCollectionViewModel"/>
        /// </summary>
        [Import]
        public IAuspraegungCollectionViewModel AuspraegungCollectionViewModel
        {
            get
            {
                return _auspraegungCollectionViewModel;
            }
            set
            {
                if (AuspraegungCollectionViewModel == value)
                    return;

                if (AuspraegungCollectionViewModel != null)
                    AuspraegungCollectionViewModel.PropertyChanged -= AuspraegungCollectionViewModelPropertyChanged;
                _auspraegungCollectionViewModel = value;
                if (AuspraegungCollectionViewModel != null)
                    AuspraegungCollectionViewModel.PropertyChanged += AuspraegungCollectionViewModelPropertyChanged;

                RaisePropertyChanged(() => AuspraegungCollectionViewModel);
            }
        }
    }
}
