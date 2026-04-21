using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// Interface extension for <see cref="IViewModel"/> for editing <see cref="Auspraegung"/> collection.
    /// </summary>
    public interface IAuspraegungCollectionViewModel : IMasterDataCollectionViewModel<Auspraegung>
    {
        /// <summary>
        /// Gets or sets the assigned <see cref="Produktmerkmal"/>
        /// </summary>
        long ProduktmerkmalId { get; set; }
    }
}