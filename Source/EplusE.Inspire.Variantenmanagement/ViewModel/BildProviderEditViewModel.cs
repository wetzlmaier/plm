using System;
using System.Windows;
using EplusE.Inspire.Common.IO;
using EplusE.Inspire.Common.Windows.Media.Imaging;
using EplusE.Inspire.Controls;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.ViewModel;
using GalaSoft.MvvmLight.Command;
using IMessageService = EplusE.Inspire.Mvvm.Service.IMessageService;

namespace EplusE.Inspire.Variantenmanagement.ViewModel
{
    /// <summary>
    /// The <see cref="IViewModel"/> for editing <see cref="BildProvider"/> based entities.
    /// </summary>
    public abstract class BildProviderEditViewModel<T> : MasterDataEditViewModel<T>, IBildProviderEditViewModel<T> where T : BildProvider
    {
        private readonly IFileDialogService _fileDialogService;

        /// <summary>
        /// Initializes a new instance of the <see cref="BildProviderEditViewModel{T}"/> class. 
        /// </summary>
        /// <param name="messageService">The <see cref="Mvvm.Service.IMessageService"/>.</param>
        /// <param name="fileDialogService">The <see cref="IFileDialogService"/>.</param>
        /// <param name="displayName"> </param>
        protected BildProviderEditViewModel(IMessageService messageService, IFileDialogService fileDialogService, string displayName)
            : base(displayName, messageService)
        {
            _fileDialogService = fileDialogService;

            PasteImageCommand = CommonCommands.CreatePasteCommand(new RelayCommand(Paste, CanPaste));
            OpenImageCommand = CommonCommands.CreateOpenCommand(new RelayCommand(Open));
        }

        private void Open()
        {
            var dialogResult = _fileDialogService.ShowOpenFileDialog(
                new FileType(Properties.Resources.BildProviderEditViewModel_ImageFiles, string.Join(";", FileHelper.ImageFileTypes)));

            if (!dialogResult.IsValid)
                return;

            try
            {
                Model.Image = BitmapSourceHelper.LoadBitmap(dialogResult.FileName);
            }
            catch (Exception ex)
            {
                MessageService.ShowError(ex.Message);
            }
        }

        private bool CanPaste()
        {
            return Clipboard.ContainsImage();
        }

        private void Paste()
        {
            Model.Image = Clipboard.GetImage();
        }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for paste image.
        /// </summary>
        public ICommandViewModel PasteImageCommand { get; private set; }

        /// <summary>
        /// <see cref="ICommandViewModel"/> for open image.
        /// </summary>
        public ICommandViewModel OpenImageCommand { get; private set; }
    }
}
