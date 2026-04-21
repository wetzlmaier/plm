using System;
using System.Collections.ObjectModel;
using EplusE.Inspire.Mvvm.ViewModel;

namespace EplusE.Inspire.Prototype
{
    public class MainViewModel : ViewModelBase
    {
        private Func<IWorkspaceViewModel> Factory;

        public MainViewModel()
            : base("Main")
        {
            Pages = new ObservableCollection<ViewModelBase>
                        {new Page1ViewModel(), new Page2ViewModel(), new Page3ViewModel()};

            Factory=new Func<IWorkspaceViewModel>(test);

            LazyPages=new ObservableCollection<Lazy<IWorkspaceViewModel>>();
            LazyPages.Add(new Lazy<IWorkspaceViewModel>(Factory));
        }

        private IWorkspaceViewModel test()
        {
            return null;
        }

        public ObservableCollection<ViewModelBase> Pages { get; set; }

        public ObservableCollection<Lazy<IWorkspaceViewModel>> LazyPages { get; set; }
    }
}
