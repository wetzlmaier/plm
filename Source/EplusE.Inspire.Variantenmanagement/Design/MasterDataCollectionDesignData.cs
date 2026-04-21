using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using EplusE.Inspire.Controls;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.Mvvm.Design;
using EplusE.Inspire.Mvvm.ViewModel;
using EplusE.Inspire.Variantenmanagement.ViewModel;
using GalaSoft.MvvmLight.Command;

namespace EplusE.Inspire.Variantenmanagement.Design
{
    internal abstract class MasterDataCollectionDesignData<T> : WorkspaceViewModel, IMasterDataCollectionViewModel<T> where T : Entity
    {
        private readonly ModalDialogViewModelDesignData _editViewModel;

        protected MasterDataCollectionDesignData(string displayName)
            : base(displayName, 0)
        {
            _editViewModel = new ModalDialogViewModelDesignData
                                 {
                                     CancelCommand = CommonCommands.CreateCancelCommand(new RelayCommand(Dummy)),
                                     OkCommand = CommonCommands.CreateOkCommand(new RelayCommand(Dummy)),
                                     Content = null,
                                     Icon = CommonCommands.CreateEditCommand(new RelayCommand(Dummy)).ImageSource,
                                     Title = displayName
                                 };

            Items = new TrackableCollection<T>();

            Columns = new ObservableCollection<ColumnDescriptor>();

            EditCommand = CommonCommands.CreateEditCommand(new RelayCommand(Dummy));

            Commands = new ObservableCollection<ICommandViewModel> 
                { 
                    CommonCommands.CreateRefreshCommand(new RelayCommand(Dummy)),
                    CommonCommands.CreateSeparatorCommand(),
                    EditCommand,
                    CommonCommands.CreateSeparatorCommand(),
                    CommonCommands.CreateAddNewCommand(new RelayCommand(Dummy)),
                    CommonCommands.CreateDeleteCommand(new RelayCommand(Dummy))
                };

            ManualSortingEnabled = true;
            LoadedCommand = new RelayCommand(Loaded);
        }

        private void Loaded()
        {
            if (Items.Count > 0)
                SelectedItem = Items[0];
        }

        public ICommand LoadedCommand { get; private set; }

        public bool IsPreviewAvailable { get; set; }

        public bool ManualSortingEnabled { get; private set; }

        public bool SaveDelayed { get; set; }

        public void SaveChangedEntitiesNow()
        {
            throw new NotSupportedException();
        }

        public ICommandViewModel EditCommand { get; private set; }

        public T SelectedItem
        {
            get { return null; }
            set { }
        }

        public TrackableCollection<T> Items { get; private set; }

        public SortDescription DefaultOrder { get; set; }

        public ObservableCollection<ColumnDescriptor> Columns { get; private set; }

        public ObservableCollection<ICommandViewModel> Commands { get; set; }

        public IModalDialogViewModel EditViewModel
        {
            get { return _editViewModel; }
        }

        void Dummy()
        {
        }

        public bool IsChanged { get; set; }
    }
}
