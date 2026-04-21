using System.ComponentModel.Composition;
using EplusE.Inspire.BusinessLogic;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;
using EplusE.Inspire.Variantenmanagement.Properties;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for editing <see cref="Merkmalsgruppe"/> collections.
    /// </summary>
    [Export(typeof(IWorkspaceViewModel))]
    [Export(typeof(IMasterDataCollectionViewModel<Merkmalsgruppe>))]
    [Export(typeof(IMerkmalsgruppeCollectionViewModel))]
    public class MerkmalsgruppeCollectionViewModel : EntityWithBezeichnungCollectionViewModel<Merkmalsgruppe>, IMerkmalsgruppeCollectionViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MerkmalsgruppeCollectionViewModel"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        /// <param name="messageService"></param>
        /// <param name="entityEditViewModel"></param>
        [ImportingConstructor]
        public MerkmalsgruppeCollectionViewModel(IBusinessService businessService, IMessageService messageService, IMerkmalsgruppeEditViewModel entityEditViewModel)
            : base(businessService, messageService, entityEditViewModel, Resources.MerkmalsgruppeCollectionViewModel_DisplayName, int.Parse(Resources.MerkmalsgruppeCollectionViewModel_DisplayIndex))
        {
        }
    }
}
