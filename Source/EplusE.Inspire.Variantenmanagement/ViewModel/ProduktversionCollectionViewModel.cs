using System.ComponentModel;
using System.ComponentModel.Composition;
using EplusE.Inspire.BusinessLogic;
using EplusE.Inspire.Common.Linq.Expressions;
using EplusE.Inspire.Controls;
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
    [Export(typeof(IMasterDataCollectionViewModel<Produktversion>))]
    [Export(typeof(IProduktversionCollectionViewModel))]
    public class ProduktversionCollectionViewModel : MasterDataCollectionViewModel<Produktversion>, IProduktversionCollectionViewModel
    {
        private readonly EntityView<Produktversion> _view;
        private readonly IProduktversionEditViewModel _entityEditViewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProduktversionCollectionViewModel"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        /// <param name="messageService"></param>
        /// <param name="entityEditViewModel"></param>
        [ImportingConstructor]
        public ProduktversionCollectionViewModel(IBusinessService businessService, IMessageService messageService, IProduktversionEditViewModel entityEditViewModel)
            : base(businessService, messageService, entityEditViewModel, Resources.ProduktversionCollectionViewModel_DisplayName, int.Parse(Resources.ProduktversionCollectionViewModel_DisplayIndex))
        {
            Columns.Add(new LocalizedColumnDescriptor<Produktversion>(x => x.Produkt, x => x.Produkt.Bezeichnung));
            Columns.Add(new LocalizedColumnDescriptor<Produktversion>(x => x.Nummer));

            DefaultOrder = new SortDescription(ExpressionHelper.GetPropertyPath<Produktversion>(x => x.Nummer), ListSortDirection.Ascending);
            _view = new EntityView<Produktversion>(e => e.Produkt, e => e.Auspraegungen, e => e.Beschraenkungen, e => e.Anweisungen, e => e.ProduktmerkmalZuordnungen);
            _entityEditViewModel = entityEditViewModel;
        }

        /// <summary>
        /// <see cref="MasterDataCollectionViewModel{T}.View"/>
        /// </summary>
        protected override EntityView<Produktversion> View
        {
            get { return _view; }
        }

        /// <summary>
        /// <see cref="MasterDataCollectionViewModel{T}.Create"/>
        /// </summary>
        /// <returns></returns>
        protected override Produktversion Create()
        {
            return BusinessService.Produkt().CreateProduktversion(SelectedItem.Produkt);
        }

        /// <summary>
        /// <see cref="MasterDataCollectionViewModel{T}.CanAdd"/>
        /// </summary>
        /// <returns></returns>
        protected override bool CanAdd()
        {
            return base.CanAdd() && SelectedItem != null && SelectedItem.Produkt != null;
        }

        /// <summary>
        /// <see cref="MasterDataCollectionViewModel{T}.Save"/>
        /// </summary>
        /// <param name="entity"></param>
        protected override void Save(Produktversion entity)
        {
            for (int i = 0; i < entity.ProduktmerkmalZuordnungen.Count; i++)
            {
                // renumber consecutively
                entity.ProduktmerkmalZuordnungen[i].Reihenfolge = i;
            }


            for (int i = 0; i < entity.Anweisungen.Count; i++)
            {
                // renumber consecutively
                entity.Anweisungen[i].Reihenfolge = i;
            }

            base.Save(entity);

            _entityEditViewModel.BeschraenkungCollectionViewModel.SaveChangedEntitiesNow();
            _entityEditViewModel.AnweisungCollectionViewModel.SaveChangedEntitiesNow();
        }
    }
}
