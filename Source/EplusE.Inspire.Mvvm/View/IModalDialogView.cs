using System.Windows;

namespace EplusE.Inspire.Mvvm.View
{
    public interface IModalDialogView : IDialogView
    {
        Window Owner { get; }
    }
}
