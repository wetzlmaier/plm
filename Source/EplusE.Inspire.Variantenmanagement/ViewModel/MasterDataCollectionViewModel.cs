using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using EplusE.Inspire.BusinessLogic;
using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.Common.Windows;
using EplusE.Inspire.Controls;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.Logging;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;
using GalaSoft.MvvmLight.Command;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> base class for editing <see cref="Entity"/> derived types collections.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class MasterDataCollectionViewModel<T> : MasterDataViewModel, IMasterDataCollectionViewModel<T> where T : Entity, new()
    {
        private T _selectedItem;
        private TrackableCollection<T> _items;
        private readonly IMasterDataEditViewModel<T> _entityEditViewModel;
        private readonly ModalEntityEditor<T> _modalReferenceEditor;
        private readonly IMessageService _messageService;
        private bool _isPreviewAvailable;
        private SortDescription _defaultOrder;
        private readonly IList<T> _entitiesToSaveDelayed;
        private bool _saveDelayed;

        /// <summary>
        /// Initializes a new instance of the <see cref="MasterDataCollectionViewModel{T}"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        /// <param name="messageService"></param>
        /// <param name="entityEditViewModel"></param>
        /// <param name="displayName"></param>
        /// <param name="displayIndex"></param>
        protected MasterDataCollectionViewModel(IBusinessService businessService, IMessageService messageService, IMasterDataEditViewModel<T> entityEditViewModel, string displayName, int displayIndex)
            : base(displayName, displayIndex)
        {
            BusinessService = businessService;
            _messageService = messageService;

            Columns = new ObservableCollection<ColumnDescriptor>();
            _entitiesToSaveDelayed = new List<T>();

            EditCommand = CommonCommands.CreateEditCommand(new RelayCommand(Edit, CanEdit));
            Commands = new ObservableCollection<ICommandViewModel>
                        {
                            CommonCommands.CreateRefreshCommand(new RelayCommand(Refresh)),
                            CommonCommands.CreateSeparatorCommand(),
                            EditCommand,
                            CommonCommands.CreateSeparatorCommand(),
                            CommonCommands.CreateAddNewCommand(new RelayCommand(Add, CanAdd)),
                            CommonCommands.CreateDeleteCommand(new RelayCommand(Delete, CanDelete))
                        };

            RegisterCommands(Commands);

            _entityEditViewModel = entityEditViewModel;
            _modalReferenceEditor = new ModalEntityEditor<T>(businessService, messageService, entityEditViewModel) { Title = EditCommand.DisplayName, Icon = EditCommand.ImageSource };
            LoadedCommand = new RelayCommand(Loaded);
        }

        private void Loaded()
        {
            SelectedItem = Items.FirstOrDefault();
        }

        /// <summary>
        /// <see cref="IMasterDataCollectionViewModel{T}.LoadedCommand"/>
        /// </summary>
        public ICommand LoadedCommand { get; private set; }

        /// <summary>
        /// <see cref="IMasterDataCollectionViewModel{T}.EditCommand"/>
        /// </summary>
        public ICommandViewModel EditCommand { get; private set; }

        /// <summary>
        /// Gets the <see cref="IBusinessService"/>.
        /// </summary>
        protected IBusinessService BusinessService { get; private set; }

        /// <summary>
        /// <see cref="IMasterDataCollectionViewModel{T}.IsPreviewAvailable"/>
        /// </summary>
        public bool IsPreviewAvailable
        {
            get
            {
                return _isPreviewAvailable;
            }
            protected set
            {
                if (_isPreviewAvailable == value)
                    return;
                _isPreviewAvailable = value;
                RaisePropertyChanged(() => IsPreviewAvailable);
            }
        }

        /// <summary>
        /// <see cref="IMasterDataCollectionViewModel{T}.ManualSortingEnabled"/>
        /// </summary>
        public bool ManualSortingEnabled
        {
            get;
            protected set;
        }

        /// <summary>
        /// Refreshes the list of entities.
        /// </summary>
        protected virtual void Refresh()
        {
            using (new WaitCursor())
            {
                Items = null;
            }
        }

        /// <summary>
        /// Returns true, if the selected entity can be removed
        /// </summary>
        protected virtual bool CanDelete()
        {
            return SelectedItem != null;
        }

        /// <summary>
        /// Removes the selected entity.
        /// </summary>
        protected virtual void Delete()
        {
            var summary = BusinessService.Validation().ValidateDelete(SelectedItem);

            if (!summary.IsValid)
            {
                _messageService.ShowError(summary.ToString());
                return;
            }

            try
            {
                using (new WaitCursor())
                {
                    BusinessService.Crud<T>().Delete(SelectedItem);
                    Items.Remove(SelectedItem);
                    IsChanged = true;
                    UpdateValid();
                }
            }
            catch (Exception ex)
            {
                Logger.Write(new ExceptionLogEntry(ex));
                _messageService.ShowError(ex.Message);
            }
        }

        /// <summary>
        /// Creates and returns a new entity.
        /// </summary>
        /// <returns>A new entity.</returns>
        protected virtual T Create()
        {
            return BusinessService.Crud<T>().Create();
        }

        /// <summary>
        /// Returns true, if an entity can be added.
        /// </summary>
        /// <returns></returns>
        protected virtual bool CanAdd()
        {
            return true;
        }

        private void Add()
        {
            var newEntity = Create();
            _entityEditViewModel.Model = newEntity;
            _modalReferenceEditor.EditViewModel.IsOpen = true;

            if (_modalReferenceEditor.EditViewModel.DialogResult.HasValue && _modalReferenceEditor.EditViewModel.DialogResult.Value && _entityEditViewModel.IsChanged)
            {
                try
                {
                    using (new WaitCursor())
                    {
                        if (SaveDelayed)
                            _entitiesToSaveDelayed.Add(newEntity);
                        else
                            Save(newEntity);

                        IsChanged = true;
                        UpdateValid();
                        Items.Add(newEntity);
                        SelectedItem = newEntity;
                    }
                }
                catch (Exception ex)
                {
                    Logger.Write(new ExceptionLogEntry(ex));
                    _messageService.ShowError(ex.Message);
                }
            }
        }

        /// <summary>
        /// Saves the entity.
        /// </summary>
        /// <param name="entity"></param>
        protected virtual void Save(T entity)
        {
            var changeTracker = entity.ChangeTracker;
            if (changeTracker.State != ObjectState.Unchanged || changeTracker.ObjectsAddedToCollectionProperties.Count > 0 || changeTracker.ObjectsRemovedFromCollectionProperties.Count > 0)
                BusinessService.Crud<T>().Save(entity);
        }

        /// <summary>
        /// <see cref="IMasterDataCollectionViewModel{T}.SaveDelayed"/>
        /// </summary>
        public bool SaveDelayed
        {
            get
            {
                return _saveDelayed;
            }
            set
            {
                if (_entitiesToSaveDelayed.Count > 0)
                    throw new InvalidOperationException("Changing the property value is not allowed while save operations are pending.");

                if (SaveDelayed == value)
                    return;

                _saveDelayed = value;

                RaisePropertyChanged(() => SaveDelayed);
            }
        }

        /// <summary>
        /// <see cref="IMasterDataCollectionViewModel{T}.SaveChangedEntitiesNow"/>
        /// </summary>
        public void SaveChangedEntitiesNow()
        {
            if (!SaveDelayed)
                throw new InvalidOperationException("Delayed saving is disabled.");

            foreach (T entity in new List<T>(_entitiesToSaveDelayed))
            {
                Save(entity);
                _entitiesToSaveDelayed.Remove(entity);
            }
        }

        /// <summary>
        /// Returns true, if the selected entity can be edited.
        /// </summary>
        /// <returns></returns>
        protected virtual bool CanEdit()
        {
            return SelectedItem != null;
        }

        private void Edit()
        {
            var clone = BusinessService.Crud<T>().LoadById(SelectedItem.Id, View);

            _entityEditViewModel.Model = clone;
            _modalReferenceEditor.EditViewModel.IsOpen = true;

            if (_modalReferenceEditor.EditViewModel.DialogResult.HasValue && _modalReferenceEditor.EditViewModel.DialogResult.Value && _entityEditViewModel.IsChanged)
            {
                try
                {
                    using (new WaitCursor())
                    {
                        // replace the original with the changed entity
                        Items[Items.IndexOf(SelectedItem)] = clone;
                        SelectedItem = clone;

                        foreach (var entity in _entityEditViewModel.RemovedEntities)
                            entity.MarkAsDeleted();

                        if (SaveDelayed)
                            _entitiesToSaveDelayed.Add(SelectedItem);
                        else
                            Save(SelectedItem);

                        IsChanged = true;
                        UpdateValid();
                    }
                }
                catch (Exception ex)
                {
                    Logger.Write(new ExceptionLogEntry(ex));
                    _messageService.ShowError(ex.Message);
                }
            }
        }

        /// <summary>
        /// Resizes the images.
        /// </summary>
        /// <param name="args"></param>
        protected override void OnImageSizeChanged(EventArgs args)
        {
            base.OnImageSizeChanged(args);

            foreach (ICommandViewModel command in Commands)
            {
                command.ImageSize = ImageSize;
            }
        }

        /// <summary>
        /// <see cref="IMasterDataCollectionViewModel{T}.SelectedItem"/>
        /// </summary>
        [Required]
        public T SelectedItem
        {
            get
            {
                return _selectedItem;
            }
            set
            {
                if (value == _selectedItem)
                    return;

                _selectedItem = value;
                RaisePropertyChanged(() => SelectedItem);
            }
        }

        /// <summary>
        /// <see cref="EntityView{TEntity}"/> for loading entities.
        /// </summary>
        protected virtual EntityView<T> View
        {
            get { return null; }
        }

        /// <summary>
        /// <see cref="IMasterDataCollectionViewModel{T}.Items"/>
        /// </summary>
        public TrackableCollection<T> Items
        {
            get
            {
                return _items ?? (_items = new TrackableCollection<T>(LoadAll().OrderBy(x => x, new SortDescriptionComparer<T>(new[] { DefaultOrder }))));
            }
            private set
            {
                if (_items == value)
                    return;
                _items = value;
                RaisePropertyChanged(() => Items);
            }
        }

        /// <summary>
        /// Loads all entities.
        /// </summary>
        /// <returns></returns>
        protected virtual IList<T> LoadAll()
        {
            return BusinessService.Crud<T>().LoadAll(View);
        }

        /// <summary>
        /// <see cref="IMasterDataCollectionViewModel{T}.DefaultOrder"/>
        /// </summary>
        /// <summary>
        /// <see cref="MasterDataCollectionViewModel{T}.DefaultOrder"/>
        /// </summary>
        public SortDescription DefaultOrder
        {
            get
            {
                return _defaultOrder;
            }
            set
            {
                if (_defaultOrder == value)
                    return;

                _defaultOrder = value;
                RaisePropertyChanged(() => DefaultOrder);
            }
        }

        /// <summary>
        /// <see cref="IMasterDataCollectionViewModel{T}.Columns"/>
        /// </summary>
        public ObservableCollection<ColumnDescriptor> Columns { get; private set; }

        /// <summary>
        /// <see cref="IMasterDataCollectionViewModel{T}.Commands"/>
        /// </summary>
        public ObservableCollection<ICommandViewModel> Commands { get; private set; }

        /// <summary>
        /// <see cref="IMasterDataCollectionViewModel{T}.EditViewModel"/>
        /// </summary>
        public IModalDialogViewModel EditViewModel
        {
            get { return _modalReferenceEditor.EditViewModel; }
        }

        /// <summary>
        /// <see cref="ResizeMode"/> for the edit window.
        /// </summary>
        protected ResizeMode DialogResizeMode
        {
            get { return _modalReferenceEditor.DialogResizeMode; }
            set { _modalReferenceEditor.DialogResizeMode = value; }
        }
    }
}
