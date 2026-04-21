using System.ComponentModel.Composition;
using EplusE.Inspire.BusinessLogic;
using EplusE.Inspire.Controls;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;
using EplusE.Inspire.Variantenmanagement.Properties;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for editing <see cref="Produktmerkmal"/> collections.
    /// </summary>
    [Export(typeof(IWorkspaceViewModel))]
    [Export(typeof(IMasterDataCollectionViewModel<Produktmerkmal>))]
    [Export(typeof(IProduktmerkmalCollectionViewModel))]
    public class ProduktmerkmalCollectionViewModel : EntityWithBezeichnungCollectionViewModel<Produktmerkmal>, IProduktmerkmalCollectionViewModel
    {
        private readonly EntityView<Produktmerkmal> _view;
        private readonly IProduktmerkmalEditViewModel _entityEditViewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProduktmerkmalCollectionViewModel"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        /// <param name="messageService"></param>
        /// <param name="entityEditViewModel"></param>
        [ImportingConstructor]
        public ProduktmerkmalCollectionViewModel(IBusinessService businessService, IMessageService messageService, IProduktmerkmalEditViewModel entityEditViewModel)
            : base(businessService, messageService, entityEditViewModel, Resources.ProduktmerkmalCollectionViewModel_DisplayName, int.Parse(Resources.ProduktmerkmalCollectionViewModel_DisplayIndex))
        {
            _entityEditViewModel = entityEditViewModel;

            Columns.Add(new LocalizedColumnDescriptor<Produktmerkmal>(x => x.Merkmalsgruppe));
            Columns.Add(new LocalizedColumnDescriptor<Produktmerkmal>(x => x.Laenge));

            _view = new EntityView<Produktmerkmal>(e => e.Merkmalsgruppe, e => e.Auspraegungen);
        }

        /// <summary>
        /// <see cref="MasterDataCollectionViewModel{T}.View"/>
        /// </summary>
        protected override EntityView<Produktmerkmal> View
        {
            get { return _view; }
        }

        /// <summary>
        /// <see cref="MasterDataCollectionViewModel{T}.Save"/>
        /// </summary>
        /// <param name="entity"></param>
        protected override void Save(Produktmerkmal entity)
        {
            base.Save(entity);

            _entityEditViewModel.AuspraegungCollectionViewModel.SaveChangedEntitiesNow();
        }
    }
}
