using System;
using EplusE.Inspire.BusinessLogic;
using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.Controls.ViewModel;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.Mvvm.Service;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// Wraps an <see cref="IMasterDataEditViewModel{T}"/> to be shown as modal.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ModalEntityEditor<T> : ModalReferenceEditor where T : Entity
    {
        private readonly IMasterDataEditViewModel<T> _entityEditViewModel;
        private readonly IBusinessService _businessService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ModalEntityEditor{T}"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        /// <param name="messageService"></param>
        /// <param name="entityEditViewModel"></param>
        public ModalEntityEditor(IBusinessService businessService, IMessageService messageService, IMasterDataEditViewModel<T> entityEditViewModel)
            : base(entityEditViewModel)
        {
            MessageService = messageService;
            _entityEditViewModel = entityEditViewModel;
            _businessService = businessService;
        }

        /// <summary>
        /// The <see cref="IMessageService"/>
        /// </summary>
        protected IMessageService MessageService { get; private set; }

        /// <summary>
        /// <see cref="ModalReferenceEditor.CanOk"/>
        /// </summary>
        /// <returns></returns>
        protected override bool CanOk()
        {
            return base.CanOk() && _entityEditViewModel.IsChanged && _entityEditViewModel.IsValid;
        }

        /// <summary>
        /// <see cref="ModalReferenceEditor.Ok"/>
        /// </summary>
        protected override void Ok()
        {
            if (!_entityEditViewModel.IsChanged)
                return;

            ValidationSummary summary = _businessService.Validation().Validate(_entityEditViewModel.Model);
            if (!summary.IsValid)
            {
                MessageService.ShowError(ValidationException.MessageText + Environment.NewLine + summary.ErrorMessages, Title);
                return;
            }

            base.Ok();
        }
    }
}
