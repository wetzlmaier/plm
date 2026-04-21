using System.ComponentModel.Composition;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for editing <see cref="Arbeitsplatzgruppe"/>.
    /// </summary>
    [Export(typeof(IMasterDataEditViewModel<Arbeitsplatzgruppe>))]
    [Export(typeof(IArbeitsplatzgruppeEditViewModel))]
    public class ArbeitsplatzgruppeEditViewModel : MasterDataEditViewModel<Arbeitsplatzgruppe>, IArbeitsplatzgruppeEditViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ArbeitsplatzgruppeEditViewModel"/> class.
        /// </summary>
        /// <param name="messageService"></param>
        [ImportingConstructor]
        public ArbeitsplatzgruppeEditViewModel(IMessageService messageService)
            : base(Properties.Resources.ArbeitsplatzgruppeEditViewModel_DisplayName, messageService)
        {
        }
    }
}
