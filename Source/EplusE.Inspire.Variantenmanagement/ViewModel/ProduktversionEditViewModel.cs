using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using EplusE.Inspire.BusinessLogic;
using EplusE.Inspire.Common.Linq.Expressions;
using EplusE.Inspire.Common.Windows;
using EplusE.Inspire.Controls;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;
using EplusE.Inspire.Variantenmanagement.Properties;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for editing <see cref="Produktversion"/>.
    /// </summary>
    [Export(typeof(IMasterDataEditViewModel<Produktversion>))]
    [Export(typeof(IProduktversionEditViewModel))]
    public class ProduktversionEditViewModel : MasterDataEditViewModel<Produktversion>, IProduktversionEditViewModel
    {
        private readonly IBusinessService _businessService;
        private TrackableCollection<Produktmerkmal> _availableProduktmerkmale;
        private TrackableCollection<Produktmerkmal> _selectedProduktmerkmale;
        private List<ProduktmerkmalZuordnung> _removedProduktmerkmale;
        private ProduktmerkmalZuordnungViewModel _zuordnungViewModel;
        private Produktmerkmal _selectedProduktmerkmal;
        private readonly IMessageService _messageService;
        private IBeschraenkungCollectionViewModel _beschraenkungCollectionViewModel;
        private IAnweisungCollectionViewModel _anweisungCollectionViewModel;
        private TrackableCollection<Auspraegung> _selectedAuspraegungen;
        private TrackableCollection<Auspraegung> _availableAuspraegungen;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProduktversionEditViewModel"/> class. 
        /// </summary>
        /// <param name="beschraenkungEditViewModel"> </param>
        /// <param name="anweisungEditViewModel"> </param>
        /// <param name="messageService"></param>
        /// <param name="businessService"> </param>
        [ImportingConstructor]
        public ProduktversionEditViewModel(IBusinessService businessService, IBeschraenkungEditViewModel beschraenkungEditViewModel,
            IAnweisungEditViewModel anweisungEditViewModel, IMessageService messageService)
            : base(Resources.ProduktversionEditViewModel_DisplayName, messageService)
        {
            ProduktmerkmalOrder = new SortDescription(ExpressionHelper.GetPropertyPath<Produktmerkmal>(x => x.Bezeichnung), ListSortDirection.Ascending);
            AuspraegungOrder = new SortDescription(ExpressionHelper.GetPropertyPath<Auspraegung>(x => x.Bezeichnung), ListSortDirection.Ascending);

            _businessService = businessService;
            _messageService = messageService;

            ProduktmerkmalColumns = new ObservableCollection<ColumnDescriptor>
                                       {
                                           new LocalizedColumnDescriptor<Produktmerkmal>(x => x.Bezeichnung),
                                           new LocalizedColumnDescriptor<Produktmerkmal>(x => x.Merkmalsgruppe, x => x.Merkmalsgruppe.Bezeichnung)
                                       };

            AuspraegungColumns = new ObservableCollection<ColumnDescriptor>
                                       {
                                           new LocalizedColumnDescriptor<Auspraegung>(x => x.Bezeichnung),
                                           new LocalizedColumnDescriptor<Auspraegung>(x => x.Bestellcode)
                                       };

            PropertyChanged += ProduktversionEditViewModelPropertyChanged;
        }

        void BeschraenkungCollectionViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == IsChangedPropertyName)
            {
                IsChanged |= BeschraenkungCollectionViewModel.IsChanged;
                UpdateValid();
            }
        }

        void AnweisungCollectionViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == IsChangedPropertyName)
            {
                IsChanged |= AnweisungCollectionViewModel.IsChanged;
                UpdateValid();
            }
        }

        private void ProduktversionEditViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == ExpressionHelper.GetPropertyPath(() => Model))
            {
                ResetSelectedProduktmerkmale();
                _removedProduktmerkmale = new List<ProduktmerkmalZuordnung>();

                BeschraenkungCollectionViewModel.ProduktversionId = Model.Id;
                AnweisungCollectionViewModel.ProduktversionId = Model.Id;
            }
        }

        private void ResetSelectedProduktmerkmale()
        {
            SelectedProduktmerkmale = new TrackableCollection<Produktmerkmal>();
            FillSelectedProduktmerkmale();
        }

        private void FillSelectedProduktmerkmale()
        {
            var collection = new TrackableCollection<Produktmerkmal>();
            var ordered = Model.ProduktmerkmalZuordnungen.OrderBy(x => x.Reihenfolge);
            foreach (var association in ordered)
            {
                var item = (from p in AvailableProduktmerkmale
                            where (Equals(p.Id, association.ProduktmerkmalId))
                            select p).Single();

                collection.Add(item);
            }

            SelectedProduktmerkmale = collection;
        }

        /// <summary>
        /// <see cref="IProduktversionEditViewModel.AvailableProduktmerkmale"/>
        /// </summary>
        public TrackableCollection<Produktmerkmal> AvailableProduktmerkmale
        {
            get
            {
                return _availableProduktmerkmale ??
                       (_availableProduktmerkmale =
                        new TrackableCollection<Produktmerkmal>(_businessService.Crud<Produktmerkmal>().LoadAll(new EntityView<Produktmerkmal>(x => x.Merkmalsgruppe))));
            }
            set
            {
                if (_availableProduktmerkmale == value)
                    return;

                _availableProduktmerkmale = value;
                RaisePropertyChanged(() => AvailableProduktmerkmale);
            }
        }

        /// <summary>
        /// <see cref="IProduktversionEditViewModel.SelectedProduktmerkmale"/>
        /// </summary>
        public TrackableCollection<Produktmerkmal> SelectedProduktmerkmale
        {
            get
            {
                if (_selectedProduktmerkmale == null)
                {
                    _selectedProduktmerkmale = new TrackableCollection<Produktmerkmal>();
                    _selectedProduktmerkmale.CollectionChanged += SelectedProduktmerkmaleCollectionChanged;
                }

                return _selectedProduktmerkmale;
            }
            set
            {
                if (_selectedProduktmerkmale == value)
                    return;

                if (SelectedProduktmerkmale != null)
                    SelectedProduktmerkmale.CollectionChanged -= SelectedProduktmerkmaleCollectionChanged;
                _selectedProduktmerkmale = value;
                if (SelectedProduktmerkmale != null)
                    SelectedProduktmerkmale.CollectionChanged += SelectedProduktmerkmaleCollectionChanged;

                RaisePropertyChanged(() => SelectedProduktmerkmale);
            }
        }

        private void SelectedProduktmerkmaleCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    for (int i = 0; i < e.NewItems.Count; i++)
                    {
                        var item = (Produktmerkmal)e.NewItems[i];

                        var association = _businessService.Crud<ProduktmerkmalZuordnung>().Create();
                        association.ProduktmerkmalId = item.Id;

                        var removedAssociation = (from p in _removedProduktmerkmale
                                                  where p.ProduktmerkmalId == item.Id
                                                  select p).SingleOrDefault();

                        // restore the optional flag from a removed association
                        if (removedAssociation != null)
                        {
                            association.Optional = removedAssociation.Optional;
                        }

                        Model.ProduktmerkmalZuordnungen.Insert(e.NewStartingIndex + i, association);
                    }
                    break;
                case NotifyCollectionChangedAction.Remove:
                    foreach (Produktmerkmal t in e.OldItems)
                    {
                        var item = (from z in Model.ProduktmerkmalZuordnungen where z.ProduktmerkmalId == t.Id select z).Single();
                        item.MarkAsDeleted();
                        _removedProduktmerkmale.Add(item);
                    }
                    break;
                case NotifyCollectionChangedAction.Replace:
                    /*for (int i = 0; i < e.NewItems.Count; i++)
                    {
                        var item = (from z in Model.ProduktmerkmalZuordnungen where (_comparer.Equals(z.Produktmerkmal, (Produktmerkmal)e.NewItems[i])) select z).Single();
                        Model.ProduktmerkmalZuordnungen[e.NewStartingIndex + i] = item;
                    }*/
                    throw new NotSupportedException();
                case NotifyCollectionChangedAction.Move:
                    throw new NotSupportedException();
                case NotifyCollectionChangedAction.Reset:
                    throw new NotSupportedException();
                default:
                    throw new ArgumentOutOfRangeException();
            }

            IsChanged = true;
            UpdateValid();

            if (SelectedProduktmerkmale.Count == 0)
                SelectedProduktmerkmal = null;
        }

        /// <summary>
        /// <see cref="IProduktversionEditViewModel.ProduktmerkmalColumns"/>
        /// </summary>
        public ObservableCollection<ColumnDescriptor> ProduktmerkmalColumns { get; private set; }

        /// <summary>
        /// <see cref="IProduktversionEditViewModel.SelectedProduktmerkmal"/>
        /// </summary>
        public Produktmerkmal SelectedProduktmerkmal
        {
            get
            {
                return _selectedProduktmerkmal;
            }
            set
            {
                if (_selectedProduktmerkmal == value)
                    return;

                _selectedProduktmerkmal = value;
                RaisePropertyChanged(() => SelectedProduktmerkmal);

                var item = (from z in Model.ProduktmerkmalZuordnungen where z.ProduktmerkmalId == SelectedProduktmerkmal.Id select z).SingleOrDefault();

                var viewModel = new ProduktmerkmalZuordnungViewModel(_messageService) { Model = item };
                ProduktmerkmalZuordnung = item != null ? viewModel : null;

                using (new WaitCursor())
                {
                    AvailableAuspraegungen = null;
                    SelectedAuspraegungen = null;
                }
            }
        }

        /// <summary>
        /// <see cref="IProduktversionEditViewModel.ProduktmerkmalZuordnung"/>
        /// </summary>
        public ProduktmerkmalZuordnungViewModel ProduktmerkmalZuordnung
        {
            get
            {
                return _zuordnungViewModel;
            }
            private set
            {
                if (_zuordnungViewModel == value)
                    return;

                _zuordnungViewModel = value;
                RaisePropertyChanged(() => ProduktmerkmalZuordnung);
            }
        }

        /// <summary>
        /// Removed entities for later deletion.
        /// </summary>
        public override IEnumerable<Entity> RemovedEntities
        {
            get
            {
                return _removedProduktmerkmale;
            }
        }

        /// <summary>
        /// <see cref="SortDescription"/> for <see cref="Produktmerkmal"/>
        /// </summary>
        public SortDescription ProduktmerkmalOrder { get; private set; }

        /// <summary>
        /// <see cref="IDataErrorInfo.Error"/>
        /// </summary>
        public override string Error
        {
            get
            {
                var error = new StringBuilder(base.Error);
                if (Model != null && Model.ProduktmerkmalZuordnungen.Count == 0)
                {
                    if (error.Length == 0)
                        error.AppendLine();
                    error.Append(Resources.ProduktversionEditViewModel_NoProduktmerkmalAssigned);
                }

                if (Model != null && Model.Anweisungen.Count == 0)
                {
                    if (error.Length == 0)
                        error.AppendLine();
                    error.Append(Resources.ProduktversionEditViewModel_NoAnweisungAssigned);
                }
                return error.ToString();
            }
        }

        /// <summary>
        /// <see cref="IDataErrorInfo.this"/>
        /// </summary>
        /// <param name="columnName"></param>
        /// <returns></returns>
        public override string this[string columnName]
        {
            get
            {
                if (columnName == ExpressionHelper.GetPropertyPath<Produktversion>(p => p.ProduktmerkmalZuordnungen) && Model.ProduktmerkmalZuordnungen.Count == 0)
                    return Resources.ProduktversionEditViewModel_NoProduktmerkmalAssigned;

                if (columnName == ExpressionHelper.GetPropertyPath<Produktversion>(p => p.Anweisungen) && Model.Anweisungen.Count == 0)
                    return Resources.ProduktversionEditViewModel_NoAnweisungAssigned;

                return base[columnName];
            }
        }

        /// <summary>
        /// <see cref="IProduktversionEditViewModel.BeschraenkungCollectionViewModel"/>
        /// </summary>
        [Import]
        public IBeschraenkungCollectionViewModel BeschraenkungCollectionViewModel
        {
            get
            {
                return _beschraenkungCollectionViewModel;
            }
            set
            {
                if (BeschraenkungCollectionViewModel == value)
                    return;

                if (BeschraenkungCollectionViewModel != null)
                    BeschraenkungCollectionViewModel.PropertyChanged -= BeschraenkungCollectionViewModelPropertyChanged;
                _beschraenkungCollectionViewModel = value;
                if (BeschraenkungCollectionViewModel != null)
                    BeschraenkungCollectionViewModel.PropertyChanged += BeschraenkungCollectionViewModelPropertyChanged;

                RaisePropertyChanged(() => BeschraenkungCollectionViewModel);
            }
        }

        /// <summary>
        /// <see cref="IProduktversionEditViewModel.AnweisungCollectionViewModel"/>
        /// </summary>
        [Import]
        public IAnweisungCollectionViewModel AnweisungCollectionViewModel
        {
            get
            {
                return _anweisungCollectionViewModel;
            }
            set
            {
                if (AnweisungCollectionViewModel == value)
                    return;

                if (AnweisungCollectionViewModel != null)
                    AnweisungCollectionViewModel.PropertyChanged -= AnweisungCollectionViewModelPropertyChanged;
                _anweisungCollectionViewModel = value;
                if (AnweisungCollectionViewModel != null)
                    AnweisungCollectionViewModel.PropertyChanged += AnweisungCollectionViewModelPropertyChanged;

                RaisePropertyChanged(() => AnweisungCollectionViewModel);
            }
        }

        /// <summary>
        /// <see cref="IProduktversionEditViewModel.AvailableAuspraegungen"/>
        /// </summary>
        public TrackableCollection<Auspraegung> AvailableAuspraegungen
        {
            get {
                return _availableAuspraegungen ??
                       (_availableAuspraegungen =
                        SelectedProduktmerkmal == null
                            ? new TrackableCollection<Auspraegung>()
                            : new TrackableCollection<Auspraegung>(_businessService.Variante().LoadAllAuspraegungen(SelectedProduktmerkmal)));
            }
            set
            {
                if (_availableAuspraegungen == value)
                    return;

                _availableAuspraegungen = value;
                RaisePropertyChanged(() => AvailableAuspraegungen);
            }
        }

        /// <summary>
        /// <see cref="IProduktversionEditViewModel.SelectedAuspraegungen"/>
        /// </summary>
        public TrackableCollection<Auspraegung> SelectedAuspraegungen
        {
            get
            {
                if (_selectedAuspraegungen == null)
                {
                    var entities = from a in AvailableAuspraegungen
                                   join m in Model.Auspraegungen on a.Id equals m.Id
                                   select a;

                    _selectedAuspraegungen = new TrackableCollection<Auspraegung>(entities);
                    _selectedAuspraegungen.CollectionChanged += SelectedAuspraegungenCollectionChanged;
                }

                return _selectedAuspraegungen;
            }
            set
            {
                if (_selectedAuspraegungen == value)
                    return;

                if (SelectedAuspraegungen != null)
                    SelectedAuspraegungen.CollectionChanged -= SelectedAuspraegungenCollectionChanged;
                _selectedAuspraegungen = value;
                if (SelectedAuspraegungen != null)
                    SelectedAuspraegungen.CollectionChanged += SelectedAuspraegungenCollectionChanged;

                RaisePropertyChanged(() => SelectedAuspraegungen);
            }
        }

        private void SelectedAuspraegungenCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    foreach (Auspraegung t in e.NewItems)
                    {
                        Model.Auspraegungen.Add(t);
                    }
                    break;
                case NotifyCollectionChangedAction.Remove:
                    foreach (Auspraegung t in e.OldItems)
                    {
                        Model.Auspraegungen.Remove((from z in Model.Auspraegungen where z.Id == t.Id select z).Single());
                    }
                    break;
                case NotifyCollectionChangedAction.Replace:
                    throw new NotSupportedException();
                case NotifyCollectionChangedAction.Move:
                    throw new NotSupportedException();
                case NotifyCollectionChangedAction.Reset:
                    throw new NotSupportedException();
                default:
                    throw new ArgumentOutOfRangeException();
            }

            IsChanged = true;
            UpdateValid();
        }

        /// <summary>
        /// <see cref="IProduktversionEditViewModel.AuspraegungColumns"/>
        /// </summary>
        public ObservableCollection<ColumnDescriptor> AuspraegungColumns { get; private set; }

        /// <summary>
        /// <see cref="IProduktversionEditViewModel.AuspraegungOrder"/>
        /// </summary>
        public SortDescription AuspraegungOrder { get; private set; }
    }
}
