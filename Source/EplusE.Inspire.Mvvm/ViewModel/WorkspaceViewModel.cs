using System;
using EplusE.Inspire.Common.Drawing;
using GalaSoft.MvvmLight.Command;

namespace EplusE.Inspire.Mvvm.ViewModel
{
    /// <summary>
    /// This <see cref="ViewModelBase"/> subclass requests to be removed  from the UI when its CloseCommand executes. 
    /// </summary>
    public abstract class WorkspaceViewModel : ViewModelBase, IWorkspaceViewModel
    {
        private ICommandViewModel _closeCommand;
        private ImageSize _imageSize;

        protected WorkspaceViewModel(string displayName, int displayIndex)
            : base(displayName, displayIndex)
        {
        }

        /// <summary>
        /// <see cref="IWorkspaceViewModel.CloseCommand"/>
        /// </summary>
        public ICommandViewModel CloseCommand
        {
            get
            {
                return _closeCommand ?? (_closeCommand = new CommandViewModel(Properties.Resources.WorkspaceViewModel_Close_DisplayName,
                    Properties.Resources.WorkspaceViewModel_Close_ToolTip, new RelayCommand((OnRequestClose))));
            }
        }

        /// <summary>
        /// <see cref="IWorkspaceViewModel.RefreshCommand"/>
        /// </summary>
        public ICommandViewModel RefreshCommand { get; protected set; }

        /// <summary>
        /// <see cref="IWorkspaceViewModel.ImageSize"/>
        /// </summary>
        public ImageSize ImageSize
        {
            get
            {
                return _imageSize;
            }
            set
            {
                if (_imageSize == value)
                    return;

                _imageSize = value;
                RaisePropertyChanged(() => ImageSize);
                OnImageSizeChanged(EventArgs.Empty);
            }
        }

        protected virtual void OnImageSizeChanged(EventArgs args)
        {
            CloseCommand.ImageSize = ImageSize;
        }

        /// <summary>
        /// Raised when this workspace should be removed from the UI.
        /// </summary>
        public event EventHandler RequestClose;

        private void OnRequestClose()
        {
            EventHandler handler = RequestClose;
            if (handler != null)
                handler(this, EventArgs.Empty);
        }
    }
}
