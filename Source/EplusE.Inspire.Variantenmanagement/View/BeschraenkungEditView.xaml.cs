using System.Windows;
using System.Windows.Controls;

namespace EplusE.Inspire.Variantenmanagement.View
{
    /// <summary>
    /// Interaction logic for BeschraenkungEditView.xaml
    /// </summary>
    public partial class BeschraenkungEditView : UserControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BeschraenkungEditView"/> class.
        /// </summary>
        public BeschraenkungEditView()
        {
            InitializeComponent();
        }

        /// <summary>
        /// <see cref="FrameworkElement.EndInit"/>
        /// </summary>
        public override void EndInit()
        {
            base.EndInit();

            mnuWenn.GroupStyle.Add((GroupStyle)Resources["MenuGroupStyle"]);
            mnuDann.GroupStyle.Add((GroupStyle)Resources["MenuGroupStyle"]);
        }
    }
}
