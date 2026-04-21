using System.ComponentModel.Composition;
using System.Windows;
using EplusE.Inspire.BusinessLogic;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;
using EplusE.Inspire.Variantenmanagement.Properties;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for editing <see cref="Bild"/> collections.
    /// </summary>
    [Export(typeof(IWorkspaceViewModel))]
    [Export(typeof(IMasterDataCollectionViewModel<Bild>))]
    [Export(typeof(IBildCollectionViewModel))]
    public class BildCollectionViewModel : BildProviderCollectionViewModel<Bild>, IBildCollectionViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BildCollectionViewModel"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        /// <param name="messageService"></param>
        /// <param name="entityEditViewModel"></param>
        [ImportingConstructor]
        public BildCollectionViewModel(IBusinessService businessService, IMessageService messageService, IBildEditViewModel entityEditViewModel)
            : base(businessService, messageService, entityEditViewModel, Resources.BildCollectionViewModel_DisplayName, int.Parse(Resources.BildCollectionViewModel_DisplayIndex))
        {
            DialogResizeMode = ResizeMode.CanResizeWithGrip;
        }
    }
}
