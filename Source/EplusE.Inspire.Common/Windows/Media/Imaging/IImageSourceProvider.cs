using System.Windows.Media;
using EplusE.Inspire.Common.Drawing;

namespace EplusE.Inspire.Common.Windows.Media.Imaging
{
    public interface IImageSourceProvider
    {
        ImageSource ImageSource { get; }
        ImageSize ImageSize { get; set; }
    }
}
