using EplusE.Inspire.Mvvm.ViewModel;
using GalaSoft.MvvmLight.Threading;

namespace EplusE.Inspire.Mvvm.Tests
{
    public abstract class ViewModelUnitTestBase<T> where T : ViewModelBase
    {
        public T ViewModel { get; set; }

        static ViewModelUnitTestBase()
        {
            DispatcherHelper.Initialize();
        }

        protected ViewModelUnitTestBase()
        {
            ViewModel = default(T);
        }
    }
}
