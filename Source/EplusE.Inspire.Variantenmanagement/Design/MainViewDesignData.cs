using EplusE.Inspire.Mvvm.ViewModel;
using EplusE.Inspire.Variantenmanagement.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.Design
{
    internal class MainViewDesignData : MainViewModel
    {
        public MainViewDesignData()
        {
            ViewModels = new IWorkspaceViewModel[] {new AnweisungstypCollectionDesignData()};

            foreach (IWorkspaceViewModel vm in ViewModels)
                Workspaces.Add(vm);
        }
    }
}
