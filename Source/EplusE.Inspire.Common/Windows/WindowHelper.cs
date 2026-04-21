using System.Linq;
using System.Windows;

namespace EplusE.Inspire.Common.Windows
{
    public static class WindowHelper
    {
        public static Window GetActiveWindow()
        {
            return Application.Current.Windows.Cast<Window>().SingleOrDefault(x => x.IsActive);
        }
        /*
        public static void ShowWaitCursorWhile(Action task)
        {
            ShowWaitCursorWhile(task, null);
        }

        public static void ShowWaitCursorWhile(Action task, Action continuation)
        {
            Window activeWindow = GetActiveWindow();

            Cursor previousCursor = activeWindow.Cursor;
            activeWindow.Cursor = Cursors.Wait;

            Task.Factory.StartNew(task).ContinueWith(
                delegate
                {
                    try
                    {
                        if (continuation != null)
                            continuation.Invoke();
                    }
                    finally
                    {
                        activeWindow.Dispatcher.BeginInvoke(new Action(() => activeWindow.Cursor = previousCursor));
                    }
                });
        }*/
    }
}
