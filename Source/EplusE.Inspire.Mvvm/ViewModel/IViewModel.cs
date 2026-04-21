using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using GalaSoft.MvvmLight;

namespace EplusE.Inspire.Mvvm.ViewModel
{
    /// <summary>
    /// Interface for viewmodels.
    /// </summary>
    public interface IViewModel : INotifyPropertyChanged, ICleanup
    {
        /// <summary>
        /// The name to display.
        /// </summary>
        string DisplayName { get; }

        /// <summary>
        /// The index for display.
        /// </summary>
        int DisplayIndex { get; }

        /// <summary>
        /// The <see cref="InputBinding"/> for <see cref="UIElement.InputBindings"/>.
        /// </summary>
        InputBindingCollection InputBindings { get; }
    }
}
