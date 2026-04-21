using System;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for editing <see cref="ProduktmerkmalZuordnung"/>.
    /// </summary>
    public class ProduktmerkmalZuordnungViewModel : MasterDataEditViewModel<ProduktmerkmalZuordnung>, IProduktmerkmalZuordnungViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ProduktmerkmalZuordnung"/> class.
        /// </summary>
        /// <param name="messageService"> </param>
        public ProduktmerkmalZuordnungViewModel(IMessageService messageService)
            : base(String.Empty, messageService)
        {
        }
    }
}
