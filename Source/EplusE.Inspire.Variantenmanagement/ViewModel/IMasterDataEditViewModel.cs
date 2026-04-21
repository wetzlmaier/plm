using System.Collections.Generic;
using System.ComponentModel;
using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// Interface extension for <see cref="IViewModel"/> for editing master data entities.
    /// </summary>
    /// <typeparam name="T">The entity type.</typeparam>
    public interface IMasterDataEditViewModel<T> : IDataErrorInfo, IMasterDataViewModel, IDisplayNamesProvider where T : Entity
    {
        /// <summary>
        /// The entity.
        /// </summary>
        T Model { get; set; }

        /// <summary>
        /// Column width for the label column.
        /// </summary>
        int LabelColumnWidth { get; }

        /// <summary>
        /// Returns true, if the <see cref="Model"/> is valid.
        /// </summary>
        bool IsValid { get; }

        /// <summary>
        /// The <see cref="IMessageService"/>.
        /// </summary>
        IMessageService MessageService { get; }

        /// <summary>
        /// Removed <see cref="Entity"/> during editing.
        /// </summary>
        IEnumerable<Entity> RemovedEntities { get; }
    }
}
