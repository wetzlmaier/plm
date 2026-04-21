using System.ComponentModel.Composition;
using EplusE.Inspire.BusinessLogic;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;
using EplusE.Inspire.Variantenmanagement.Properties;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for editing <see cref="Produktgruppe"/> collection.
    /// </summary>
    [Export(typeof(IWorkspaceViewModel))]
    [Export(typeof(IMasterDataCollectionViewModel<Produktgruppe>))]
    [Export(typeof(IProduktgruppeCollectionViewModel))]
    public class ProduktgruppeCollectionViewModel : EntityWithBezeichnungCollectionViewModel<Produktgruppe>, IProduktgruppeCollectionViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ProduktgruppeCollectionViewModel"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        /// <param name="messageService"></param>
        /// <param name="entityEditViewModel"></param>
        [ImportingConstructor]
        public ProduktgruppeCollectionViewModel(IBusinessService businessService, IMessageService messageService, IProduktgruppeEditViewModel entityEditViewModel)
            : base(businessService, messageService, entityEditViewModel, Resources.ProduktgruppeCollectionViewModel_DisplayName, int.Parse(Resources.ProduktgruppeCollectionViewModel_DisplayIndex))
        {
        }
    }
}
