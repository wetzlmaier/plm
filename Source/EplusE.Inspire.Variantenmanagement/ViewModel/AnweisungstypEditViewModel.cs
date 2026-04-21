using System.ComponentModel.Composition;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;
using EplusE.Inspire.Variantenmanagement.Properties;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for editing <see cref="Anweisungstyp"/>.
    /// </summary>
    [Export(typeof(IMasterDataEditViewModel<Anweisungstyp>))]
    [Export(typeof(IAnweisungstypEditViewModel))]
    public class AnweisungstypEditViewModel : MasterDataEditViewModel<Anweisungstyp>, IAnweisungstypEditViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AnweisungstypEditViewModel"/> class.
        /// </summary>
        /// <param name="messageService"></param>
        [ImportingConstructor]
        public AnweisungstypEditViewModel(IMessageService messageService)
            : base(Resources.AnweisungstypEditViewModel_DisplayName, messageService)
        {
        }
    }
}
