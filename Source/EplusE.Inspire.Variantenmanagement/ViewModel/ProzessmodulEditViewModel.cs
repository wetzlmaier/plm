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
    /// The <see cref="IViewModel"/> for editing <see cref="Prozessmodul"/>.
    /// </summary>
    [Export(typeof(IMasterDataEditViewModel<Prozessmodul>))]
    [Export(typeof(IProzessmodulEditViewModel))]
    public class ProzessmodulEditViewModel : MasterDataEditViewModel<Prozessmodul>, IProzessmodulEditViewModel
    {
        private readonly IMasterDataEditViewModel<Arbeitsplatzgruppe> _entityEditViewModel;
        private readonly IBusinessService _businessService;
        private readonly Arbeitsplatzgruppe _nullArbeitsplatzgruppe;
        private readonly ModalEntityEditor<Arbeitsplatzgruppe> _modalReferenceEditor;
        private TrackableCollection<Arbeitsplatzgruppe> _arbeitsplatzgruppen;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProzessmodulEditViewModel"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        /// <param name="entityEditViewModel"></param>
        /// <param name="messageService"></param>
        [ImportingConstructor]
        public ProzessmodulEditViewModel(IBusinessService businessService, IArbeitsplatzgruppeEditViewModel entityEditViewModel, IMessageService messageService)
            : base(Properties.Resources.ProzessmodulEditViewModel_DisplayName, messageService)
        {
            _businessService = businessService;

            AddArbeitsplatzgruppeCommand = CommonCommands.CreateAddNewCommand(new RelayCommand(AddArbeitsplatzgruppe));
            AddArbeitsplatzgruppeCommand.ImageSize = ImageSize.Size16X16;
            AddArbeitsplatzgruppeCommand.TextVisibility = Visibility.Hidden;

            _entityEditViewModel = entityEditViewModel;
            _modalReferenceEditor = new ModalEntityEditor<Arbeitsplatzgruppe>(businessService, messageService, entityEditViewModel) { Title = AddArbeitsplatzgruppeCommand.DisplayName, Icon = AddArbeitsplatzgruppeCommand.ImageSource };

            _nullArbeitsplatzgruppe = new Arbeitsplatzgruppe { Bezeichnung = Properties.Resources.Null_DisplayName };
        }

        private void AddArbeitsplatzgruppe()
        {
            Arbeitsplatzgruppe = null;

            _entityEditViewModel.Model = _businessService.Crud<Arbeitsplatzgruppe>().Create();
            EditViewModel.IsOpen = true;

            if (EditViewModel.DialogResult.HasValue && EditViewModel.DialogResult.Value && _entityEditViewModel.IsChanged)
            {
                try
                {
                    using (new WaitCursor())
                    {
                        _businessService.Crud<Arbeitsplatzgruppe>().Save(_entityEditViewModel.Model);
                        Arbeitsplatzgruppen.Add(_entityEditViewModel.Model);
                        Arbeitsplatzgruppen.Sort(new EntityComparer<Arbeitsplatzgruppe>(x => x.Bezeichnung));
                        Arbeitsplatzgruppe = _entityEditViewModel.Model;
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
        /// <see cref="IProzessmodulEditViewModel.Arbeitsplatzgruppen"/>
        /// </summary>
        public TrackableCollection<Arbeitsplatzgruppe> Arbeitsplatzgruppen
        {
            get
            {
                if (_arbeitsplatzgruppen == null)
                {
                    _arbeitsplatzgruppen = new TrackableCollection<Arbeitsplatzgruppe> { _nullArbeitsplatzgruppe };
                    foreach (var arbeitsplatzgruppe in from a in _businessService.Crud<Arbeitsplatzgruppe>().LoadAll() orderby a.Bezeichnung select a)
                        _arbeitsplatzgruppen.Add(arbeitsplatzgruppe);
                }
                return _arbeitsplatzgruppen;
            }
            set
            {
                if (_arbeitsplatzgruppen == value)
                    return;

                _arbeitsplatzgruppen = value;
                RaisePropertyChanged(() => Arbeitsplatzgruppen);
            }
        }

        /// <summary>
        /// <see cref="IProzessmodulEditViewModel.AddArbeitsplatzgruppeCommand"/>
        /// </summary>
        public ICommandViewModel AddArbeitsplatzgruppeCommand { get; private set; }

        /// <summary>
        /// <see cref="IProzessmodulEditViewModel.EditViewModel"/>
        /// </summary>
        public IModalDialogViewModel EditViewModel
        {
            get { return _modalReferenceEditor.EditViewModel; }
        }

        /// <summary>
        /// <see cref="IProzessmodulEditViewModel.Arbeitsplatzgruppe"/>
        /// </summary>
        public Arbeitsplatzgruppe Arbeitsplatzgruppe
        {
            get
            {
                var result = (from a in Arbeitsplatzgruppen
                              where a.Id == Model.ArbeitsplatzgruppeId
                              select a).SingleOrDefault();

                return result ?? _nullArbeitsplatzgruppe;
            }
            set
            {
                var newValue = (value == _nullArbeitsplatzgruppe) ? null : value;

                if (Model.Arbeitsplatzgruppe == newValue)
                    return;

                Model.Arbeitsplatzgruppe = newValue;
                RaisePropertyChanged(() => Arbeitsplatzgruppe);
            }
        }
    }
}
