using System.ComponentModel.Composition;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;
using IMessageService = EplusE.Inspire.Mvvm.Service.IMessageService;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for editing <see cref="Bild"/>.
    /// </summary>
    [Export(typeof(IMasterDataEditViewModel<Bild>))]
    [Export(typeof(IBildEditViewModel))]
    public class BildEditViewModel : BildProviderEditViewModel<Bild>, IBildEditViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BildEditViewModel"/> class. 
        /// </summary>
        /// <param name="messageService">The <see cref="IMessageService"/>.</param>
        /// <param name="fileDialogService">The <see cref="IFileDialogService"/>.</param>
        [ImportingConstructor]
        public BildEditViewModel(IMessageService messageService, IFileDialogService fileDialogService)
            : base(messageService, fileDialogService, Properties.Resources.BildEditViewModel_DisplayName)
        {
        }
    }
}
