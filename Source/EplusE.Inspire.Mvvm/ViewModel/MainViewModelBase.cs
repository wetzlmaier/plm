using System.Reflection;
using System.Windows.Media;
using EplusE.Inspire.Common.Reflecton;
using EplusE.Inspire.Common.Windows.Media.Imaging;

namespace EplusE.Inspire.Mvvm.ViewModel
{
    public class MainViewModelBase : ViewModelBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MainViewModelBase"/> class.
        /// </summary>
        public MainViewModelBase()
            : base(CreateTitle())
        {
            var icon = AssemblyHelper.LoadApplicationIcon();

            if (icon != null)
                Icon = BitmapSourceHelper.LoadBitmap(icon.ToBitmap());
        }

        private static string CreateTitle()
        {
            var assembly = Assembly.GetEntryAssembly();

            if (assembly == null)
                return string.Empty;

            return AssemblyHelper.GetAssemblyProduct(assembly) + " - " + AssemblyHelper.GetAssemblyCompany(assembly);
        }

        /// <summary>
        /// The icon.
        /// </summary>
        public ImageSource Icon { get; private set; }
    }
}
