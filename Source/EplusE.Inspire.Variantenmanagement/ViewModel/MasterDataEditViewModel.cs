using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> base class for editing <see cref="Entity"/> derived types.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class MasterDataEditViewModel<T> : MasterDataViewModel, IMasterDataEditViewModel<T> where T : Entity
    {
        private T _model;

        /// <summary>
        /// Initializes a new instance of the <see cref="MasterDataEditViewModel{T}"/> class.
        /// </summary>
        /// <param name="displayName"></param>
        /// <param name="messageService"></param>
        protected MasterDataEditViewModel(string displayName, IMessageService messageService)
            : base(displayName, 0)
        {
            DisplayNames = LocalizedDisplayNameAttribute.CreateDictionary<T>();
            MessageService = messageService;
            RemovedEntities = new ObservableCollection<Entity>();
        }

        /// <summary>
        /// The <see cref="MessageService"/>
        /// </summary>
        public IMessageService MessageService { get; private set; }

        /// <summary>
        /// <see cref="IMasterDataEditViewModel{T}.RemovedEntities"/>
        /// </summary>
        public virtual IEnumerable<Entity> RemovedEntities { get; private set; }

        /// <summary>
        /// <see cref="IDisplayNamesProvider.DisplayNames"/>
        /// </summary>
        public IDictionary<string, string> DisplayNames { get; private set; }

        /// <summary>
        /// The entity to be edited.
        /// </summary>
        public T Model
        {
            get
            {
                return _model;
            }
            set
            {
                if (_model == value)
                    return;

                if (Model != null)
                    Model.PropertyChanged -= OnModelPropertyChanged;

                _model = value;
                RaisePropertyChanged(() => Model);

                if (Model != null)
                    Model.PropertyChanged += OnModelPropertyChanged;
            }
        }

        /// <summary>
        /// Method is called, when the <see cref="Model"/> property has changed.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected virtual void OnModelPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            IsChanged = true;

            UpdateValid();
        }

        /// <summary>
        /// Wraps the <see cref="DataErrorInfo.Error"/> of the <see cref="Model"/>.
        /// </summary>
        public override string Error
        {
            get
            {
                if (Model != null)
                    return ((IDataErrorInfo)Model).Error;

                return base.Error;
            }
        }

        /// <summary>
        /// Wraps the <see cref="DataErrorInfo.this"/> of the <see cref="Model"/>.
        /// </summary>
        /// <param name="columnName"></param>
        /// <returns></returns>
        public override string this[string columnName]
        {
            get
            {
                if (Model != null)
                    return ((IDataErrorInfo)Model)[columnName];

                return base[columnName];
            }
        }

        /// <summary>
        /// <see cref="IMasterDataEditViewModel{T}.LabelColumnWidth"/>
        /// </summary>
        public virtual int LabelColumnWidth
        {
            get { return 120; }
        }
    }
}
