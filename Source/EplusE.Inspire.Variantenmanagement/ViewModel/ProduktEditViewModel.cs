using System;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using EplusE.Inspire.BusinessLogic;
using EplusE.Inspire.Common.Drawing;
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
    /// The <see cref="IViewModel"/> for editing <see cref="Produkt"/>.
    /// </summary>
    [Export(typeof(IMasterDataEditViewModel<Produkt>))]
    [Export(typeof(IProduktEditViewModel))]
    public class ProduktEditViewModel : MasterDataEditViewModel<Produkt>, IProduktEditViewModel
    {
        private readonly IMasterDataEditViewModel<Produktgruppe> _entityEditViewModel;
        private readonly IBusinessService _businessService;
        private readonly ModalEntityEditor<Produktgruppe> _modalReferenceEditor;
        private TrackableCollection<Produktgruppe> _produktgruppen;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProduktEditViewModel"/> class. 
        /// </summary>
        /// <param name="entityEditViewModel"> </param>
        /// <param name="messageService"></param>
        /// <param name="businessService"> </param>
        [ImportingConstructor]
        public ProduktEditViewModel(IBusinessService businessService, IProduktgruppeEditViewModel entityEditViewModel, IMessageService messageService)
            : base(Properties.Resources.ProduktEditViewModel_DisplayName, messageService)
        {
            _businessService = businessService;

            AddProduktgruppeCommand = CommonCommands.CreateAddNewCommand(new RelayCommand(AddProduktgruppe));
            AddProduktgruppeCommand.ImageSize = ImageSize.Size16X16;
            AddProduktgruppeCommand.TextVisibility = Visibility.Hidden;

            _entityEditViewModel = entityEditViewModel;
            _modalReferenceEditor = new ModalEntityEditor<Produktgruppe>(businessService, messageService, entityEditViewModel) { Title = AddProduktgruppeCommand.DisplayName, Icon = AddProduktgruppeCommand.ImageSource };
        }

        private void AddProduktgruppe()
        {
            Produktgruppe = null;

            _entityEditViewModel.Model = _businessService.Crud<Produktgruppe>().Create();
            EditViewModel.IsOpen = true;

            if (EditViewModel.DialogResult.HasValue && EditViewModel.DialogResult.Value && _entityEditViewModel.IsChanged)
            {
                try
                {
                    using (new WaitCursor())
                    {
                        _businessService.Crud<Produktgruppe>().Save(_entityEditViewModel.Model);
                        Produktgruppen.Add(_entityEditViewModel.Model);
                        Produktgruppen.Sort(new EntityComparer<Produktgruppe>(x => x.Bezeichnung));
                        Produktgruppe = _entityEditViewModel.Model;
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
        /// <see cref="IProduktEditViewModel.AddProduktgruppeCommand"/>
        /// </summary>
        public ICommandViewModel AddProduktgruppeCommand { get; private set; }

        /// <summary>
        /// <see cref="IProduktEditViewModel.Produktgruppen"/>
        /// </summary>
        public TrackableCollection<Produktgruppe> Produktgruppen
        {
            get
            {
                if (_produktgruppen == null)
                {
                    _produktgruppen = new TrackableCollection<Produktgruppe>();
                    foreach (var produktgruppe in from a in _businessService.Crud<Produktgruppe>().LoadAll() orderby a.Bezeichnung select a)
                        _produktgruppen.Add(produktgruppe);
                }
                return _produktgruppen;
            }
            set
            {
                if (_produktgruppen == value)
                    return;

                _produktgruppen = value;
                RaisePropertyChanged(() => Produktgruppen);
            }
        }

        /// <summary>
        /// <see cref="IProduktEditViewModel.EditViewModel"/>
        /// </summary>
        public IModalDialogViewModel EditViewModel
        {
            get { return _modalReferenceEditor.EditViewModel; }
        }

        /// <summary>
        /// <see cref="IProduktEditViewModel.Produktgruppe"/>
        /// </summary>
        public Produktgruppe Produktgruppe
        {
            get
            {
                var result = (from a in Produktgruppen
                              where a.Id == Model.ProduktgruppeId
                              select a).SingleOrDefault();

                return result;
            }
            set
            {
                if (Model.Produktgruppe == value)
                    return;

                Model.Produktgruppe = value;
                RaisePropertyChanged(() => Produktgruppe);
            }
        }
    }
}
