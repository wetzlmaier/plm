using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows.Data;
using EplusE.Inspire.Common.Windows;
using EplusE.Inspire.Mvvm.ViewModel;
using GalaSoft.MvvmLight.Command;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for the main view.
    /// </summary>
    [Export(typeof(IMainViewModel))]
    public class MainViewModel : MainViewModelBase, IMainViewModel
    {
        IList<ICommandViewModel> _commands;
        ObservableCollection<IWorkspaceViewModel> _workspaces;

        /// <summary>
        /// Gets a <see cref="IList{ICommandViewModel}"/> of commands that the UI can display and execute.
        /// </summary>
        public IList<ICommandViewModel> Commands
        {
            get
            {
                return _commands ?? (_commands = (from v in ViewModels
                                                  let workspace = v
                                                  where v.DisplayIndex >= 0  // only display ViewModels having positive displayIndex
                                                  orderby v.DisplayIndex
                                                  select new CommandViewModel(workspace.DisplayName,
                                                                              new RelayCommand(() => CreateWorkspace(workspace)))).Cast<ICommandViewModel>()
                                                     .ToList().AsReadOnly());
            }
        }

        private void CreateWorkspace(IWorkspaceViewModel workspace)
        {
            using (new WaitCursor())
            {
                if (!Workspaces.Contains(workspace))
                    Workspaces.Add(workspace);

                SetActiveWorkspace(workspace);
            }
        }

        /// <summary>
        /// Gets or sets an array of <see cref="IWorkspaceViewModel"/>.
        /// </summary>
        [ImportMany]
        public IWorkspaceViewModel[] ViewModels { get; set; }

        /// <summary>
        /// Returns the collection of available workspaces to display. A 'workspace' is a ViewModel that can request to be closed.
        /// </summary>
        public IList<IWorkspaceViewModel> Workspaces
        {
            get
            {
                if (_workspaces == null)
                {
                    _workspaces = new ObservableCollection<IWorkspaceViewModel>();
                    _workspaces.CollectionChanged += OnWorkspacesChanged;
                }

                return _workspaces;
            }
        }

        void OnWorkspacesChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null && e.NewItems.Count != 0)
                foreach (WorkspaceViewModel workspace in e.NewItems)
                    workspace.RequestClose += OnWorkspaceRequestClose;

            if (e.OldItems != null && e.OldItems.Count != 0)
                foreach (WorkspaceViewModel workspace in e.OldItems)
                    workspace.RequestClose -= OnWorkspaceRequestClose;
        }

        void OnWorkspaceRequestClose(object sender, EventArgs e)
        {
            var workspace = (IWorkspaceViewModel)sender;
            Workspaces.Remove(workspace);
        }

        void SetActiveWorkspace(IWorkspaceViewModel workspace)
        {
            ICollectionView collectionView = CollectionViewSource.GetDefaultView(Workspaces);
            if (collectionView != null)
                collectionView.MoveCurrentTo(workspace);
        }
    }
}
