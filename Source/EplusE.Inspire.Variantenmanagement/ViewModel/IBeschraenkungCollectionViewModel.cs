using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// Interface extension for <see cref="IViewModel"/> for editing <see cref="Beschraenkung"/> collection.
    /// </summary>
    public interface IBeschraenkungCollectionViewModel : IMasterDataCollectionViewModel<Beschraenkung>
    {
        /// <summary>
        /// Gets or sets the assigned id of the <see cref="Produktversion"/>.
        /// </summary>
        long ProduktversionId { get; set; }
    }
}