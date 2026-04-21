using System.ComponentModel.Composition;
using System.Windows;
using EplusE.Inspire.Common.Windows;

namespace EplusE.Inspire.Mvvm.Service
{
    /// <summary>
    /// This is the default implementation of the <see cref="IMessageService"/> interface. It shows messages via the MessageBox 
    /// to the user.
    /// </summary>
    /// <remarks>
    /// If the default implementation of this service doesn't serve your need then you can provide your own implementation.
    /// </remarks>
    [Export(typeof(IMessageService))]
    public class MessageService : IMessageService
    {
        /// <summary>
        /// <see cref="IMessageService.ShowMessage(Window,string,string)"/>
        /// </summary>
        /// <param name="owner"> </param>
        /// <param name="message"></param>
        /// <param name="caption"></param>
        public void ShowMessage(Window owner, string message, string caption)
        {
            MessageBox.Show(owner, message, caption, MessageBoxButton.OK, MessageBoxImage.None);
        }

        /// <summary>
        /// <see cref="IMessageService.ShowMessage(string,string)"/>
        /// </summary>
        /// <param name="message"></param>
        /// <param name="caption"></param>
        public void ShowMessage(string message, string caption)
        {
            ShowMessage(WindowHelper.GetActiveWindow(), message, caption);
        }

        /// <summary>
        /// <see cref="IMessageService.ShowWarning(Window,string,string)"/>
        /// </summary>
        /// <param name="owner"> </param>
        /// <param name="message"></param>
        /// <param name="caption"> </param>
        public void ShowWarning(Window owner, string message, string caption)
        {
            MessageBox.Show(owner, message, caption, MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        /// <summary>
        /// <see cref="IMessageService.ShowWarning(string,string)"/>
        /// </summary>
        /// <param name="message"></param>
        /// <param name="caption"> </param>
        public void ShowWarning(string message, string caption)
        {
            ShowWarning(WindowHelper.GetActiveWindow(), message, caption);
        }

        /// <summary>
        /// <see cref="IMessageService.ShowWarning(Window,string,string)"/>
        /// </summary>
        /// <param name="message"></param>
        public void ShowWarning(string message)
        {
            ShowWarning(message, Properties.Resources.MessageService_Warning);
        }

        /// <summary>
        /// <see cref="IMessageService.ShowError(Window,string,string)"/>
        /// </summary>
        /// <param name="owner"> </param>
        /// <param name="message"></param>
        /// <param name="caption"> </param>
        public void ShowError(Window owner, string message, string caption)
        {
            MessageBox.Show(owner, message, caption, MessageBoxButton.OK, MessageBoxImage.Error);
        }

        /// <summary>
        /// <see cref="IMessageService.ShowError(string,string)"/>
        /// </summary>
        /// <param name="message"></param>
        /// <param name="caption"> </param>
        public void ShowError(string message, string caption)
        {
           ShowError(WindowHelper.GetActiveWindow(), message, caption);
        }

        /// <summary>
        /// <see cref="IMessageService.ShowError(string)"/>
        /// </summary>
        /// <param name="message"></param>
        public void ShowError(string message)
        {
            ShowError(message, Properties.Resources.MessageService_Error);
        }

        /// <summary>
        /// <see cref="IMessageService.ShowYesNoCancelQuestion(Window,string,string)"/>
        /// </summary>
        /// <param name="owner"> </param>
        /// <param name="message"></param>
        /// <param name="caption"></param>
        /// <returns></returns>
        public MessageBoxResult ShowYesNoCancelQuestion(Window owner, string message, string caption)
        {
            return MessageBox.Show(owner, message, caption, MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.Cancel);
        }

        /// <summary>
        /// <see cref="IMessageService.ShowYesNoCancelQuestion(Window,string,string)"/>
        /// </summary>
        /// <param name="message"></param>
        /// <param name="caption"></param>
        /// <returns></returns>
        public MessageBoxResult ShowYesNoCancelQuestion(string message, string caption)
        {
            return ShowYesNoCancelQuestion(WindowHelper.GetActiveWindow(), message, caption);
        }

        /// <summary>
        /// <see cref="IMessageService.ShowYesNoQuestion(Window,string,string)"/>
        /// </summary>
        /// <param name="owner"> </param>
        /// <param name="message"></param>
        /// <param name="caption"></param>
        /// <returns></returns>
        public MessageBoxResult ShowYesNoQuestion(Window owner, string message, string caption)
        {
            return MessageBox.Show(owner, message, caption, MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);
        }

        /// <summary>
        /// <see cref="IMessageService.ShowYesNoQuestion(string,string)"/>
        /// </summary>
        /// <param name="message"></param>
        /// <param name="caption"></param>
        /// <returns></returns>
        public MessageBoxResult ShowYesNoQuestion(string message, string caption)
        {
            return ShowYesNoQuestion(WindowHelper.GetActiveWindow(), message, caption);
        }

        /// <summary>
        /// <see cref="IMessageService.ShowOkCancelQuestion(Window,string,string)"/>
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="message"></param>
        /// <param name="caption"></param>
        /// <returns></returns>
        public MessageBoxResult ShowOkCancelQuestion(Window owner, string message, string caption)
        {
            return MessageBox.Show(owner, message, caption, MessageBoxButton.OKCancel, MessageBoxImage.Question, MessageBoxResult.Cancel);
        }

        /// <summary>
        /// <see cref="IMessageService.ShowOkCancelQuestion(string,string)"/>
        /// </summary>
        /// <param name="message"></param>
        /// <param name="caption"></param>
        /// <returns></returns>
        public MessageBoxResult ShowOkCancelQuestion(string message, string caption)
        {
            return ShowOkCancelQuestion(WindowHelper.GetActiveWindow(), message, caption);
        }
    }
}
