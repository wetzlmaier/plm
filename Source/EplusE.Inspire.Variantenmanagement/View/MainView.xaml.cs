using System.ComponentModel.Composition;
using System.Windows;
using EplusE.Inspire.Mvvm.View;

namespace EplusE.Inspire.Variantenmanagement.View
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    [Export(typeof(IMainView))]
    public partial class MainView : Window, IMainView
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MainView"/> class.
        /// </summary>
        public MainView()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Gets or sets the <see cref="WindowState"/> to <see cref="WindowState.Maximized"/>
        /// </summary>
        public bool IsMaximized
        {
            get { return WindowState == WindowState.Maximized; }
            set
            {
                if (value)
                {
                    WindowState = WindowState.Maximized;
                }
                else if (WindowState == WindowState.Maximized)
                {
                    WindowState = WindowState.Normal;
                }
            }
        }

        private void HyperlinkClick(object sender, RoutedEventArgs e)
        {
            Workspaces.Focus();
        }
    }
}
