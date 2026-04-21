using System.ComponentModel.Composition;
using EplusE.Inspire.BusinessLogic;
using EplusE.Inspire.Controls;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;
using EplusE.Inspire.Variantenmanagement.Properties;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for editing <see cref="Prozessmodul"/> collections.
    /// </summary>
    [Export(typeof(IWorkspaceViewModel))]
    [Export(typeof(IMasterDataCollectionViewModel<Prozessmodul>))]
    [Export(typeof(IProzessmodulCollectionViewModel))]
    public class ProzessmodulCollectionViewModel : EntityWithBezeichnungCollectionViewModel<Prozessmodul>, IProzessmodulCollectionViewModel
    {
        private readonly EntityView<Prozessmodul> _view;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProzessmodulCollectionViewModel"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        /// <param name="messageService"></param>
        /// <param name="entityEditViewModel"></param>
        [ImportingConstructor]
        public ProzessmodulCollectionViewModel(IBusinessService businessService, IMessageService messageService, IProzessmodulEditViewModel entityEditViewModel)
            : base(businessService, messageService, entityEditViewModel, Resources.ProzessmodulCollectionViewModel_DisplayName, int.Parse(Resources.ProzessmodulCollectionViewModel_DisplayIndex))
        {
            Columns.Add(new LocalizedColumnDescriptor<Prozessmodul>(x => x.Arbeitsplatzgruppe));
            _view = new EntityView<Prozessmodul>(e => e.Arbeitsplatzgruppe);
        }

        /// <summary>
        /// <see cref="MasterDataCollectionViewModel{T}.View"/>
        /// </summary>
        protected override EntityView<Prozessmodul> View
        {
            get { return _view; }
        }
    }
}
