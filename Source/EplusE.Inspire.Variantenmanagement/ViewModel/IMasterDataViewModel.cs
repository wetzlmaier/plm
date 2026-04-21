using EplusE.Inspire.Mvvm.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// Interface for <see cref="MasterDataViewModel"/>.
    /// </summary>
    public interface IMasterDataViewModel : IWorkspaceViewModel
    {
        /// <summary>
        /// Returns true, if the <see cref="IViewModel"/> has been changed.
        /// </summary>
        bool IsChanged { get; }
    }
}
