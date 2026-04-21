using System.Collections.Generic;
using System.Windows.Media;
using EplusE.Inspire.Mvvm.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// Interface extension for <see cref="IViewModel"/> for the main view.
    /// </summary>
    public interface IMainViewModel : IViewModel
    {
        /// <summary>
        /// Returns a read-only list of commands that the UI can display and execute.
        /// </summary>
        IList<ICommandViewModel> Commands { get; }

        /// <summary>
        /// Gets or sets the array of <see cref="IWorkspaceViewModel"/>.
        /// </summary>
        IWorkspaceViewModel[] ViewModels { get; set; }

        /// <summary>
        /// Returns the collection of available workspaces to display.  A 'workspace' is a ViewModel that can request to be closed.
        /// </summary>
        IList<IWorkspaceViewModel> Workspaces { get; }

        /// <summary>
        /// Gets the Icon for the main window.
        /// </summary>
        ImageSource Icon { get; }
    }
}