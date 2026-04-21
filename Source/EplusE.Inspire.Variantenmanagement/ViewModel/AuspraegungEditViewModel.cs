using System.ComponentModel;
using System.ComponentModel.Composition;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;
using IMessageService = EplusE.Inspire.Mvvm.Service.IMessageService;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for editing <see cref="Auspraegung"/>.
    /// </summary>
    [Export(typeof(IMasterDataEditViewModel<Auspraegung>))]
    [Export(typeof(IAuspraegungEditViewModel))]
    public class AuspraegungEditViewModel : BildProviderEditViewModel<Auspraegung>, IAuspraegungEditViewModel
    {
        private long _produktmerkmalId;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuspraegungEditViewModel"/> class. 
        /// </summary>
        /// <param name="messageService">The <see cref="IMessageService"/>.</param>
        /// <param name="fileDialogService">The <see cref="IFileDialogService"/>.</param>
        [ImportingConstructor]
        public AuspraegungEditViewModel(IMessageService messageService, IFileDialogService fileDialogService)
            : base(messageService, fileDialogService, Properties.Resources.AuspraegungEditViewModel_DisplayName)
        {
        }

        /// <summary>
        /// <see cref="IAuspraegungEditViewModel.ProduktmerkmalId"/>
        /// </summary>
        public long ProduktmerkmalId
        {
            get
            {
                return _produktmerkmalId;
            }
            set
            {
                if (_produktmerkmalId == value)
                    return;

                _produktmerkmalId = value;
                RaisePropertyChanged(() => ProduktmerkmalId);
            }
        }

        /// <summary>
        /// <see cref="MasterDataEditViewModel{T}.OnModelPropertyChanged"/>
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected override void OnModelPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            base.OnModelPropertyChanged(sender, e);

            if (Model != null)
            {
                /*if (Produktmerkmal == null)
                    Produktmerkmal = Model.Produktmerkmal;
                else
                    Model.Produktmerkmal = Produktmerkmal;*/

                if (ProduktmerkmalId == 0)
                    ProduktmerkmalId = Model.ProduktmerkmalId;
                else
                    Model.ProduktmerkmalId = ProduktmerkmalId;
            }
        }
    }
}
