using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using EplusE.Inspire.BusinessLogic;
using EplusE.Inspire.Common;
using EplusE.Inspire.Common.Linq.Expressions;
using EplusE.Inspire.Controls;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;
using EplusE.Inspire.Variantenmanagement.Properties;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for editing <see cref="Beschraenkung"/> collections.
    /// </summary>
    [Export(typeof(IWorkspaceViewModel))]
    [Export(typeof(IMasterDataCollectionViewModel<Beschraenkung>))]
    [Export(typeof(IBeschraenkungCollectionViewModel))]
    public class BeschraenkungCollectionViewModel : MasterDataCollectionViewModel<Beschraenkung>, IBeschraenkungCollectionViewModel
    {
        private long _produktversionId;
        private readonly IBeschraenkungEditViewModel _entityEditViewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="BeschraenkungCollectionViewModel"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        /// <param name="messageService"></param>
        /// <param name="entityEditViewModel"></param>
        [ImportingConstructor]
        public BeschraenkungCollectionViewModel(IBusinessService businessService, IMessageService messageService, IBeschraenkungEditViewModel entityEditViewModel)
            : base(businessService, messageService, entityEditViewModel, Resources.BeschraenkungCollectionViewModel_DisplayName, int.Parse(Resources.BeschraenkungCollectionViewModel_DisplayIndex))
        {
            _entityEditViewModel = entityEditViewModel;

            Columns.Add(new LocalizedColumnDescriptor<Beschraenkung>(x => x.Wenn));
            Columns.Add(new LocalizedColumnDescriptor<Beschraenkung>(x => x.Verknuepfung, new EnumValueToStringConverter<int>(typeof(Verknuepfung))));
            Columns.Add(new LocalizedColumnDescriptor<Beschraenkung>(x => x.Dann));

            DefaultOrder = new SortDescription(ExpressionHelper.GetPropertyPath<Beschraenkung>(x => x.Wenn), ListSortDirection.Ascending);
            SaveDelayed = true;
        }

        /// <summary>
        /// <see cref="IBeschraenkungCollectionViewModel.ProduktversionId"/>
        /// </summary>
        public long ProduktversionId
        {
            get
            {
                return _produktversionId;
            }
            set
            {
                if (_produktversionId == value)
                    return;

                _produktversionId = value;
                RaisePropertyChanged(() => ProduktversionId);

                _entityEditViewModel.ProduktversionId = ProduktversionId;
                Refresh();
            }
        }

        /// <summary>
        /// <see cref="MasterDataCollectionViewModel{T}.LoadAll"/>
        /// </summary>
        /// <returns></returns>
        protected override IList<Beschraenkung> LoadAll()
        {
            return BusinessService.Produkt().LoadAllBeschraenkungen(ProduktversionId);
        }
    }
}
