using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// Interface extension for <see cref="IViewModel"/> for editing <see cref="BildProvider"/>.
    /// </summary>
    public interface IBildProviderEditViewModel<T> : IMasterDataEditViewModel<T> where T : BildProvider
    {
        /// <summary>
        /// <see cref="ICommandViewModel"/> for paste image.
        /// </summary>
        ICommandViewModel PasteImageCommand { get; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for open image.
        /// </summary>
        ICommandViewModel OpenImageCommand { get; }
    }
}