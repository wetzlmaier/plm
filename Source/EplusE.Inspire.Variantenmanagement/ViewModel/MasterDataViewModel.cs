using EplusE.Inspire.Mvvm.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// Base <see cref="IViewModel"/> for editing.
    /// </summary>
    public abstract class MasterDataViewModel : WorkspaceViewModel, IMasterDataViewModel
    {
        /// <summary>
        /// Name of the <see cref="IsChanged"/> property.
        /// </summary>
        public const string IsChangedPropertyName = "IsChanged";

        private bool _isChanged;

        /// <summary>
        /// Initializes a new instance of the <see cref="MasterDataViewModel"/> class.
        /// </summary>
        /// <param name="displayName"></param>
        /// <param name="displayIndex"></param>
        protected MasterDataViewModel(string displayName, int displayIndex) : base(displayName, displayIndex)
        {
        }

        /// <summary>
        /// Gets or sets the changed flag.
        /// </summary>
        public bool IsChanged
        {
            get
            {
                return _isChanged;
            }
            protected set
            {
                if (_isChanged == value)
                    return;

                _isChanged = value;
                RaisePropertyChanged(() => IsChanged);
            }
        }
    }
}
