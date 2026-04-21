using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// Interface extension for <see cref="IViewModel"/> for editing <see cref="Anweisung"/> collection.
    /// </summary>
    public interface IAnweisungCollectionViewModel : IMasterDataCollectionViewModel<Anweisung>
    {
        /// <summary>
        /// Gets or sets the assigned <see cref="Produktversion"/> id.
        /// </summary>
        long ProduktversionId { get; set; }
    }
}
