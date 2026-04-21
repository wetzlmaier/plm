using System.ComponentModel.Composition;
using System.Windows.Controls;

namespace EplusE.Inspire.Variantenmanagement.View
{
    /// <summary>
    /// Interaction logic for AnweisungstypView.xaml
    /// </summary>
    [Export]
    public partial class EntityWithBezeichnungEditView : UserControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EntityWithBezeichnungEditView"/> class.
        /// </summary>
        public EntityWithBezeichnungEditView()
        {
            InitializeComponent();
        }
    }
}
