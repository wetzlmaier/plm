using System.ComponentModel.Composition;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for editing <see cref="Merkmalsgruppe"/>.
    /// </summary>
    [Export(typeof(IMasterDataEditViewModel<Merkmalsgruppe>))]
    [Export(typeof(IMerkmalsgruppeEditViewModel))]
    public class MerkmalsgruppeEditViewModel : MasterDataEditViewModel<Merkmalsgruppe>, IMerkmalsgruppeEditViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MerkmalsgruppeEditViewModel"/> class.
        /// </summary>
        /// <param name="messageService"></param>
        [ImportingConstructor]
        public MerkmalsgruppeEditViewModel(IMessageService messageService)
            : base(Properties.Resources.MerkmalsgruppeEditViewModel_DisplayName, messageService)
        {
        }
    }
}
