using System.ComponentModel;
using EplusE.Inspire.BusinessLogic;
using EplusE.Inspire.Common.Linq.Expressions;
using EplusE.Inspire.Controls;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> base class for editing <see cref="EntityWithBezeichnung"/> derived types.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class EntityWithBezeichnungCollectionViewModel<T> : MasterDataCollectionViewModel<T> where T : EntityWithBezeichnung, new()
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EntityWithBezeichnungCollectionViewModel{T}"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        /// <param name="messageService"></param>
        /// <param name="entityEditViewModel"></param>
        /// <param name="displayName"></param>
        /// <param name="displayIndex"></param>
        protected EntityWithBezeichnungCollectionViewModel(IBusinessService businessService, IMessageService messageService, IMasterDataEditViewModel<T> entityEditViewModel, string displayName, int displayIndex)
            : base(businessService, messageService, entityEditViewModel, displayName, displayIndex)
        {
            Columns.Add(new LocalizedColumnDescriptor<EntityWithBezeichnung>(x => x.Bezeichnung));
            DefaultOrder = new SortDescription(ExpressionHelper.GetPropertyPath<EntityWithBezeichnung>(x => x.Bezeichnung), ListSortDirection.Ascending);
        }
    }
}
