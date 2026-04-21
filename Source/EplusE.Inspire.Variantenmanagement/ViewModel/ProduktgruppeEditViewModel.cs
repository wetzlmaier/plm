using System.ComponentModel.Composition;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for editing <see cref="Produktgruppe"/>.
    /// </summary>
    [Export(typeof(IMasterDataEditViewModel<Produktgruppe>))]
    [Export(typeof(IProduktgruppeEditViewModel))]
    public class ProduktgruppeEditViewModel : MasterDataEditViewModel<Produktgruppe>, IProduktgruppeEditViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ProduktgruppeEditViewModel"/> class.
        /// </summary>
        /// <param name="messageService"></param>
        [ImportingConstructor]
        public ProduktgruppeEditViewModel(IMessageService messageService)
            : base(Properties.Resources.ProduktgruppeEditViewModel_DisplayName, messageService)
        {
        }
    }
}
