using System.ComponentModel.Composition;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for editing <see cref="Baugruppe"/>.
    /// </summary>
    [Export(typeof(IMasterDataEditViewModel<Baugruppe>))]
    [Export(typeof(IBaugruppeEditViewModel))]
    public class BaugruppeEditViewModel : MasterDataEditViewModel<Baugruppe>, IBaugruppeEditViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaugruppeEditViewModel"/> class.
        /// </summary>
        /// <param name="messageService"></param>
        [ImportingConstructor]
        public BaugruppeEditViewModel(IMessageService messageService)
            : base(Properties.Resources.BaugruppeEditViewModel_DisplayName, messageService)
        {
        }
    }
}
