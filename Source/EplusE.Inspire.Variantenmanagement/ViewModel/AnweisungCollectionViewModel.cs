using System.Collections.Generic;
using System.ComponentModel.Composition;
using EplusE.Inspire.BusinessLogic;
using EplusE.Inspire.Common;
using EplusE.Inspire.Controls;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;
using EplusE.Inspire.Variantenmanagement.Properties;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for editing <see cref="Anweisung"/> collections.
    /// </summary>
    [Export(typeof(IWorkspaceViewModel))]
    [Export(typeof(IMasterDataCollectionViewModel<Anweisung>))]
    [Export(typeof(IAnweisungCollectionViewModel))]
    public class AnweisungCollectionViewModel : EntityWithBezeichnungCollectionViewModel<Anweisung>, IAnweisungCollectionViewModel
    {
        private readonly EntityView<Anweisung> _view;
        private long _produktversionId;
        private readonly IAnweisungEditViewModel _entityEditViewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="AnweisungCollectionViewModel"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        /// <param name="messageService"></param>
        /// <param name="entityEditViewModel"></param>
        [ImportingConstructor]
        public AnweisungCollectionViewModel(IBusinessService businessService, IMessageService messageService, IAnweisungEditViewModel entityEditViewModel)
            : base(businessService, messageService, entityEditViewModel, Resources.AnweisungCollectionViewModel_DisplayName, int.Parse(Resources.AnweisungCollectionViewModel_DisplayIndex))
        {
            _entityEditViewModel = entityEditViewModel;

            Columns.Add(new LocalizedColumnDescriptor<Anweisung>(x => x.Anweisungstyp, x => x.Anweisungstyp.Bezeichnung));
            Columns.Add(new LocalizedColumnDescriptor<Anweisung>(x => x.Prozessmodul, x => x.Prozessmodul.Bezeichnung));
            Columns.Add(new LocalizedColumnDescriptor<Anweisung>(x => x.Kosten));
            Columns.Add(new LocalizedColumnDescriptor<Anweisung>(x => x.Dauer));
            Columns.Add(new LocalizedColumnDescriptor<Anweisung>(x => x.Produktionsmethode, new EnumValueToStringConverter<int>(typeof(Produktionsmethode))));

            _view = new EntityView<Anweisung>(e => e.Anweisungstyp, e => e.Prozessmodul);
            SaveDelayed = true;
        }

        /// <summary>
        /// <see cref="MasterDataCollectionViewModel{T}.View"/>
        /// </summary>
        protected override EntityView<Anweisung> View
        {
            get { return _view; }
        }

        /// <summary>
        /// <see cref="IAnweisungCollectionViewModel.ProduktversionId"/>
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

                _entityEditViewModel.ProduktversionId = ProduktversionId;
                Refresh();
            }
        }

        /// <summary>
        /// <see cref="MasterDataCollectionViewModel{T}.LoadAll"/>
        /// </summary>
        /// <returns></returns>
        protected override IList<Anweisung> LoadAll()
        {
            return BusinessService.Produkt().LoadAllAnweisungen(ProduktversionId, View);
        }
    }
}
