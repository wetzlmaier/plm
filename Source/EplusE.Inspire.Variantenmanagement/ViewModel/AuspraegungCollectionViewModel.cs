using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Windows;
using EplusE.Inspire.BusinessLogic;
using EplusE.Inspire.Controls;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;
using EplusE.Inspire.Variantenmanagement.Properties;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for editing <see cref="Auspraegung"/> collections.
    /// </summary>
    [Export(typeof(IWorkspaceViewModel))]
    [Export(typeof(IMasterDataCollectionViewModel<Auspraegung>))]
    [Export(typeof(IAuspraegungCollectionViewModel))]
    public class AuspraegungCollectionViewModel : BildProviderCollectionViewModel<Auspraegung>, IAuspraegungCollectionViewModel
    {
        private long _produktmerkmalId;
        private readonly IAuspraegungEditViewModel _entityEditViewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuspraegungCollectionViewModel"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        /// <param name="messageService"></param>
        /// <param name="entityEditViewModel"></param>
        [ImportingConstructor]
        public AuspraegungCollectionViewModel(IBusinessService businessService, IMessageService messageService, IAuspraegungEditViewModel entityEditViewModel)
            : base(businessService, messageService, entityEditViewModel, Resources.AuspraegungCollectionViewModel_DisplayName, int.Parse(Resources.AuspraegungCollectionViewModel_DisplayIndex))
        {
            _entityEditViewModel = entityEditViewModel;
            DialogResizeMode = ResizeMode.CanResizeWithGrip;

            Columns.Add(new LocalizedColumnDescriptor<Auspraegung>(x => x.Bestellcode));
            SaveDelayed = true;
        }

        /// <summary>
        /// <see cref="IAuspraegungCollectionViewModel.ProduktmerkmalId"/>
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

                _entityEditViewModel.ProduktmerkmalId = ProduktmerkmalId;
                Refresh();
            }
        }

        /// <summary>
        /// <see cref="MasterDataCollectionViewModel{T}.LoadAll"/>
        /// </summary>
        /// <returns></returns>
        protected override IList<Auspraegung> LoadAll()
        {
            return BusinessService.Variante().LoadAllAuspraegungen(ProduktmerkmalId);
        }
    }
}
