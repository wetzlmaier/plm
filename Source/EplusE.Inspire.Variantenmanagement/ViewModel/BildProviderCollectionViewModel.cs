using EplusE.Inspire.BusinessLogic;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for editing <see cref="BildProviderCollectionViewModel{T}"/> collections.
    /// </summary>
    public abstract class BildProviderCollectionViewModel<T> : EntityWithBezeichnungCollectionViewModel<T> where T : BildProvider, new()
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BildProviderCollectionViewModel{T}"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        /// <param name="messageService"></param>
        /// <param name="entityEditViewModel"></param>
        /// <param name="displayName"> </param>
        /// <param name="displayIndex"> </param>
        protected BildProviderCollectionViewModel(IBusinessService businessService, IMessageService messageService, IMasterDataEditViewModel<T> entityEditViewModel, 
            string displayName, int displayIndex) : base(businessService, messageService, entityEditViewModel, displayName, displayIndex)
        {
            IsPreviewAvailable = true;
        }
    }
}
