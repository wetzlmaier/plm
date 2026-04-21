using System.ComponentModel.Composition;
using EplusE.Inspire.BusinessLogic;
using EplusE.Inspire.Controls;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;
using EplusE.Inspire.Variantenmanagement.Properties;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for editing <see cref="Produkt"/> collections.
    /// </summary>
    [Export(typeof(IWorkspaceViewModel))]
    [Export(typeof(IMasterDataCollectionViewModel<Produkt>))]
    [Export(typeof(IProduktCollectionViewModel))]
    public class ProduktCollectionViewModel : EntityWithBezeichnungCollectionViewModel<Produkt>, IProduktCollectionViewModel
    {
        private readonly EntityView<Produkt> _view;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProduktCollectionViewModel"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        /// <param name="messageService"></param>
        /// <param name="entityEditViewModel"></param>
        [ImportingConstructor]
        public ProduktCollectionViewModel(IBusinessService businessService, IMessageService messageService, IProduktEditViewModel entityEditViewModel)
            : base(businessService, messageService, entityEditViewModel, Resources.ProduktCollectionViewModel_DisplayName, int.Parse(Resources.ProduktCollectionViewModel_DisplayIndex))
        {
            Columns.Add(new LocalizedColumnDescriptor<Produkt>(x => x.Produktgruppe));
            Columns.Add(new LocalizedColumnDescriptor<Produkt>(x => x.Nummer));
            Columns.Add(new LocalizedColumnDescriptor<Produkt>(x => x.Grundpreis));
            _view = new EntityView<Produkt>(e => e.Produktgruppe, e => e.Produktversionen);
        }

        /// <summary>
        /// <see cref="MasterDataCollectionViewModel{T}.View"/>
        /// </summary>
        protected override EntityView<Produkt> View
        {
            get { return _view; }
        }

        /// <summary>
        /// <see cref="MasterDataCollectionViewModel{T}.Create"/>
        /// </summary>
        /// <returns></returns>
        protected override Produkt Create()
        {
            return BusinessService.Produkt().CreateProdukt();
        }

        /// <summary>
        /// <see cref="MasterDataCollectionViewModel{T}.Save"/>
        /// </summary>
        /// <param name="entity"></param>
        protected override void Save(Produkt entity)
        {
            if (entity.ChangeTracker.State != ObjectState.Unchanged)
                BusinessService.Crud<Produktversion>().Save(entity.Produktversionen[0]);
            //base.Save(entity);
        }
    }
}
