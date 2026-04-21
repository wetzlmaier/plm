using System;
using EplusE.Inspire.Common.Drawing;

namespace EplusE.Inspire.Mvvm.ViewModel
{
    /// <summary>
    /// Interface for workspace <see cref="IViewModel"/>
    /// </summary>
    public interface IWorkspaceViewModel : IViewModel
    {
        /// <summary>
        /// Returns the command that, when invoked, attempts to remove this workspace from the user interface.
        /// </summary>
        ICommandViewModel CloseCommand { get; }

        /// <summary>
        /// Returns the command that, when invoked, refreshes the workspace.
        /// </summary>
        ICommandViewModel RefreshCommand { get; }

        /// <summary>
        /// Raised when this workspace should be removed from the UI.
        /// </summary>
        event EventHandler RequestClose;

        /// <summary>
        /// Size of the image.
        /// </summary>
        ImageSize ImageSize { get; }
    }
}
