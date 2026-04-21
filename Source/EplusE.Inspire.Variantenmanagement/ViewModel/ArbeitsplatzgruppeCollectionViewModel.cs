using System.ComponentModel.Composition;
using EplusE.Inspire.BusinessLogic;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;
using EplusE.Inspire.Variantenmanagement.Properties;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for editing <see cref="Arbeitsplatzgruppe"/> collections.
    /// </summary>
    [Export(typeof(IWorkspaceViewModel))]
    [Export(typeof(IMasterDataCollectionViewModel<Arbeitsplatzgruppe>))]
    [Export(typeof(IArbeitsplatzgruppeCollectionViewModel))]
    public class ArbeitsplatzgruppeCollectionViewModel : EntityWithBezeichnungCollectionViewModel<Arbeitsplatzgruppe>, IArbeitsplatzgruppeCollectionViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ArbeitsplatzgruppeCollectionViewModel"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        /// <param name="messageService"></param>
        /// <param name="entityEditViewModel"></param>
        [ImportingConstructor]
        public ArbeitsplatzgruppeCollectionViewModel(IBusinessService businessService, IMessageService messageService, IArbeitsplatzgruppeEditViewModel entityEditViewModel)
            : base(businessService, messageService, entityEditViewModel, Resources.ArbeitsplatzgruppeCollectionViewModel_DisplayName, int.Parse(Resources.ArbeitsplatzgruppeCollectionViewModel_DisplayIndex))
        {
        }
    }
}
