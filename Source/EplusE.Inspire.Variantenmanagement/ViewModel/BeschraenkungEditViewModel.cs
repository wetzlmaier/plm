using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows.Input;
using EplusE.Inspire.BusinessLogic;
using EplusE.Inspire.Common.Linq.Expressions;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;
using GalaSoft.MvvmLight.Command;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for editing <see cref="Beschraenkung"/>.
    /// </summary>
    [Export(typeof(IMasterDataEditViewModel<Beschraenkung>))]
    [Export(typeof(IBeschraenkungEditViewModel))]
    public class BeschraenkungEditViewModel : MasterDataEditViewModel<Beschraenkung>, IBeschraenkungEditViewModel
    {
        private readonly IBusinessService _businessService;
        private long _produktversionId;
        private TrackableCollection<Produktmerkmal> _produktmerkmale;
        private EnumViewModel<int> _verknuepfung;

        /// <summary>
        /// Initializes a new instance of the <see cref="BeschraenkungEditViewModel"/> class.
        /// </summary>
        /// <param name="businessService"> </param>
        /// <param name="messageService"></param>
        [ImportingConstructor]
        public BeschraenkungEditViewModel(IBusinessService businessService, IMessageService messageService)
            : base(Properties.Resources.BeschraenkungEditViewModel_DisplayName, messageService)
        {
            _businessService = businessService;

            AddWennCommand = new RelayCommand<Auspraegung>(AddWenn);
            AddDannCommand = new RelayCommand<Auspraegung>(AddDann);

            var verknuepfungen = new List<EnumViewModel<int>>
                               {
                                   new EnumViewModel<int> {Enum = BusinessLogic.Verknuepfung.DarfNicht},
                                   new EnumViewModel<int> {Enum = BusinessLogic.Verknuepfung.Muss}
                               };
            verknuepfungen.Sort((x, y) => string.Compare(x.Name, y.Name, StringComparison.CurrentCulture));

            Verknuepfungen = new ObservableCollection<EnumViewModel<int>>(verknuepfungen);
            Verknuepfung = verknuepfungen[0];

            PropertyChanged += BeschraenkungEditViewModelPropertyChanged;
        }

        void BeschraenkungEditViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == ExpressionHelper.GetPropertyPath(() => Model) && Model != null)
            {
                Verknuepfung = (from v in Verknuepfungen where v.Value == Model.Verknuepfung select v).Single();
            }
        }

        private void AddWenn(Auspraegung parameter)
        {
            string wenn = Model.Wenn;
            if (!string.IsNullOrEmpty(wenn))
                wenn += " & ";

            wenn += parameter.Bestellcode;
            Model.Wenn = wenn;
        }

        private void AddDann(Auspraegung parameter)
        {
            string dann = Model.Dann;
            if (!string.IsNullOrEmpty(dann))
                dann += " & ";

            dann += parameter.Bestellcode;
            Model.Dann = dann;
        }

        /// <summary>
        /// <see cref="IBeschraenkungEditViewModel.ProduktversionId"/>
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
                _produktmerkmale = null;

                if (ProduktversionId == 0)
                    ProduktversionId = Model.ProduktversionId;
                else
                    Model.ProduktversionId = ProduktversionId;
            }
        }

        /// <summary>
        /// <see cref="IBeschraenkungEditViewModel.Produktmerkmale"/>
        /// </summary>
        public TrackableCollection<Produktmerkmal> Produktmerkmale
        {
            get
            {
                if (_produktmerkmale == null)
                {
                    var index = _businessService.Crud<Merkmalsgruppe>().LoadAll().ToDictionary(m => m.Id, m => m);

                    var merkmale = _businessService.Crud<Produktmerkmal>().LoadAll(new EntityView<Produktmerkmal>(e => e.Auspraegungen));
                    var comparer = new EntityComparer<Auspraegung>(e => e.Bezeichnung);
                    foreach (var produktmerkmal in merkmale)
                    {
                        produktmerkmal.Merkmalsgruppe = index[produktmerkmal.MerkmalsgruppeId];
                        produktmerkmal.Auspraegungen.Sort(comparer);
                    }

                    _produktmerkmale = new TrackableCollection<Produktmerkmal>(merkmale);
                }
                return _produktmerkmale;
            }
            set
            {
                _produktmerkmale = value;
            }
        }

        /// <summary>
        /// <see cref="IBeschraenkungEditViewModel.AddWennCommand"/>
        /// </summary>
        public ICommand AddWennCommand { get; private set; }

        /// <summary>
        /// <see cref="IBeschraenkungEditViewModel.AddDannCommand"/>
        /// </summary>
        public ICommand AddDannCommand { get; private set; }

        /// <summary>
        /// <see cref="IBeschraenkungEditViewModel.Verknuepfungen"/>
        /// </summary>
        public ObservableCollection<EnumViewModel<int>> Verknuepfungen { get; private set; }

        /// <summary>
        /// <see cref="IBeschraenkungEditViewModel.Verknuepfung"/>
        /// </summary>
        public EnumViewModel<int> Verknuepfung
        {
            get
            {
                return _verknuepfung;
            }
            set
            {
                if (_verknuepfung == value)
                    return;

                _verknuepfung = value;
                RaisePropertyChanged(() => Verknuepfung);

                if (Model != null)
                    Model.Verknuepfung = Verknuepfung.Value;
            }
        }
    }
}
