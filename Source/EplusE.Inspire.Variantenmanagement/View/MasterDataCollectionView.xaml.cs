using System.ComponentModel.Composition;
using System.Windows.Controls;

namespace EplusE.Inspire.Variantenmanagement.View
{
    /// <summary>
    /// Interaction logic for AnweisungstypCollectionView.xaml
    /// </summary>
    [Export]
    public partial class MasterDataCollectionView : UserControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MasterDataCollectionView"/> class.
        /// </summary>
        public MasterDataCollectionView()
        {
            InitializeComponent();
        }
    }
}
