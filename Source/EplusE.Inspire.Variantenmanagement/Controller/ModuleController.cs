using System.ComponentModel;
using System.ComponentModel.Composition;
using EplusE.Inspire.Mvvm.Controller;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.View;
using EplusE.Inspire.Variantenmanagement.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.Controller
{
    /// <summary>
    /// Responsible for the module lifecycle.
    /// </summary>
    [Export(typeof(IModuleController)), Export]
    internal class ModuleController : IModuleController
    {
        private readonly IMessageService _messageService;
        private readonly IMainView _mainView;

        /// <summary>
        /// Initializes a new instance of the <see cref="ModuleController"/> class.
        /// </summary>
        /// <param name="messageService">The <see cref="IMessageService"/>.</param>
        /// <param name="mainView">The <see cref="IMainView"/>.</param>
        /// <param name="mainViewModel">The <see cref="IMainViewModel"/>.</param>
        [ImportingConstructor]
        public ModuleController(IMessageService messageService, IMainView mainView, IMainViewModel mainViewModel)
        {
            mainView.DataContext = mainViewModel;
            //presentationService.InitializeCultures();
            _mainView = mainView;
            _messageService = messageService;

            //shellService.ShellView = shellViewModel.View;

            //this.shellViewModel.Closing += ShellViewModelClosing;
        }

        /// <summary>
        /// <see cref="IModuleController.Initialize"/>
        /// </summary>
        public void Initialize()
        {
            //shellViewModel.ExitCommand = exitCommand;

            //entityController.Initialize();
            //bookController.Initialize();
            //personController.Initialize();
        }

        /// <summary>
        /// <see cref="IModuleController.Run"/>
        /// </summary>
        public void Run()
        {
            _mainView.Show();
        }

        /// <summary>
        /// <see cref="IModuleController.Shutdown"/>
        /// </summary>
        public void Shutdown()
        {
            //entityController.Shutdown();

            //try
            //{
            //    Settings.Default.Save();
            //}
            //catch (Exception)
            //{
            //    // When more application instances are closed at the same time then an exception occurs.
            //}
        }

        private void ShellViewModelClosing(object sender, CancelEventArgs e)
        {
            //if (entityController.HasChanges)
            //{
            //    if (entityController.CanSave())
            //    {
            //        bool? result = messageService.ShowQuestion(shellService.ShellView, Resources.SaveChangesQuestion);
            //        if (result == true)
            //        {
            //            if (!entityController.Save())
            //            {
            //                e.Cancel = true;
            //            }
            //        }
            //        else if (result == null)
            //        {
            //            e.Cancel = true;
            //        }
            //    }
            //    else
            //    {
            //        e.Cancel = !messageService.ShowYesNoQuestion(shellService.ShellView, Resources.LoseChangesQuestion);
            //    }
            //}
        }

        private void Close()
        {
            _mainView.Close();
        }
    }
}
