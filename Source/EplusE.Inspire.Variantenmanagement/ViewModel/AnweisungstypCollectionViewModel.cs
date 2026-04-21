using System.ComponentModel.Composition;
using EplusE.Inspire.BusinessLogic;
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
    [Export(typeof(IMasterDataCollectionViewModel<Anweisungstyp>))]
    [Export(typeof(IAnweisungstypCollectionViewModel))]
    public class AnweisungstypCollectionViewModel : EntityWithBezeichnungCollectionViewModel<Anweisungstyp>, IAnweisungstypCollectionViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AnweisungstypCollectionViewModel"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        /// <param name="messageService"></param>
        /// <param name="entityEditViewModel"></param>
        [ImportingConstructor]
        public AnweisungstypCollectionViewModel(IBusinessService businessService, IMessageService messageService, IAnweisungstypEditViewModel entityEditViewModel)
            : base(businessService, messageService, entityEditViewModel, Resources.AnweisungstypCollectionViewModel_DisplayName, int.Parse(Resources.AnweisungstypCollectionViewModel_DisplayIndex))
        {
        }
    }
}
