using System.Windows;
using System.Windows.Input;
using EplusE.Inspire.Common.Windows.Media.Imaging;

namespace EplusE.Inspire.Mvvm.ViewModel
{
    /// <summary>
    /// Interface for command based viewmodels
    /// </summary>
    public interface ICommandViewModel : IImageSourceProvider
    {
        /// <summary>
        /// The tooltip
        /// </summary>
        string ToolTip { get; }

        /// <summary>
        /// <see cref="Visibility"/> of the <see cref="DisplayName"/>.
        /// </summary>
        Visibility TextVisibility { get; set; }
        ICommand Command { get; set; }

        /// <summary>
        /// The name to display.
        /// </summary>
        string DisplayName { get; }

        /// <summary>
        /// The shortcut.
        /// </summary>
        KeyGesture Shortcut { get; }
    }
}
