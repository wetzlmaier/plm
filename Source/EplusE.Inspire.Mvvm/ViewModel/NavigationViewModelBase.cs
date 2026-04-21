using System.Linq;
using System.Windows.Input;
using System.Collections.ObjectModel;
using System.Windows;
using GalaSoft.MvvmLight.Command;

namespace EplusE.Inspire.Mvvm.ViewModel
{
    /// <summary>
    /// ViewModel for navigating and manipulating collections
    /// </summary>
    public abstract class NavigationViewModelBase : ViewModelBase, INavigationViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NavigationViewModelBase"/> class.
        /// </summary>
        protected NavigationViewModelBase()
            : base(null, 0)
        {
            VisibleCommandText = false;
            NavigationViewModels=new ObservableCollection<ViewModelBase>();
        }

        /// <summary>
        /// Gets the viewmodels of the <see cref="NavigationViewModelBase"/>.
        /// </summary>
        /// <value>The <see cref="NavigationViewModelBase"/> viewmodels.</value>
        public ObservableCollection<ViewModelBase> NavigationViewModels { get; private set; }

        RelayCommand _addNewCommand;
        /// <summary>
        /// Gets the add command.
        /// </summary>
        /// <value>The add command.</value>
        public ICommand AddNewCommand
        {
            get { return _addNewCommand ?? (_addNewCommand = new RelayCommand(Add, () => CanAdd)); }
        }

        /// <summary>
        /// Adds an item to the collection.
        /// </summary>
        protected abstract void Add();

        /// <summary>
        /// Gets a value indicating whether this instance can add an item.
        /// </summary>
        /// <value><c>true</c> if this instance can add an item; otherwise, <c>false</c>.</value>
        protected abstract bool CanAdd { get; }

        RelayCommand _deleteCommand;
        public ICommand DeleteCommand
        {
            get { return _deleteCommand ?? (_deleteCommand = new RelayCommand(Delete, () => CanDelete)); }
        }

        protected abstract void Delete();

        protected abstract bool CanDelete { get; }

        RelayCommand _nextCommand;
        public ICommand NextCommand
        {
            get { return _nextCommand ?? (_nextCommand = new RelayCommand(Next, () => CanNext)); }
        }

        protected abstract void Next();

        protected abstract bool CanNext { get; }

        RelayCommand _previousCommand;
        public ICommand PreviousCommand
        {
            get { return _previousCommand ?? (_previousCommand = new RelayCommand(Previous, () => CanPrevious)); }
        }

        protected abstract void Previous();
        protected abstract bool CanPrevious { get; }

        RelayCommand _firstCommand;
        public ICommand FirstCommand
        {
            get { return _firstCommand ?? (_firstCommand = new RelayCommand(First, () => CanFirst)); }
        }

        protected abstract void First();
        protected abstract bool CanFirst { get; }

        RelayCommand _lastCommand;
        public ICommand LastCommand
        {
            get { return _lastCommand ?? (_lastCommand = new RelayCommand(Last, () => CanLast)); }
        }

        protected abstract void Last();
        protected abstract bool CanLast { get; }

        public abstract int Position { get; set; }

        public abstract int Count { get; }

        private bool _visibleText;
        public bool VisibleCommandText
        {
            get { return _visibleText; }
            set
            {
                _visibleText = value;
                Visibility vis = (_visibleText) ? Visibility.Visible : Visibility.Collapsed;
                foreach (ICommandViewModel cmd in NavigationViewModels.OfType<ICommandViewModel>())
                    cmd.TextVisibility = vis;
            }
        }
    }
}
