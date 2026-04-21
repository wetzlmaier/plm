using System.ComponentModel.Composition;
using EplusE.Inspire.BusinessLogic;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;
using EplusE.Inspire.Variantenmanagement.Properties;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for editing <see cref="Baugruppe"/> collections.
    /// </summary>
    [Export(typeof(IWorkspaceViewModel))]
    [Export(typeof(IMasterDataCollectionViewModel<Baugruppe>))]
    [Export(typeof(IBaugruppeCollectionViewModel))]
    public class BaugruppeCollectionViewModel : EntityWithBezeichnungCollectionViewModel<Baugruppe>, IBaugruppeCollectionViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaugruppeCollectionViewModel"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        /// <param name="messageService"></param>
        /// <param name="entityEditViewModel"></param>
        [ImportingConstructor]
        public BaugruppeCollectionViewModel(IBusinessService businessService, IMessageService messageService, IBaugruppeEditViewModel entityEditViewModel)
            : base(businessService, messageService, entityEditViewModel, Resources.BaugruppeCollectionViewModel_DisplayName, int.Parse(Resources.BaugruppeCollectionViewModel_DisplayIndex))
        {
        }
    }
}
