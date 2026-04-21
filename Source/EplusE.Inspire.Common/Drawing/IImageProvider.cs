using System.Drawing;

namespace EplusE.Inspire.Common.Drawing
{
    public interface IImageProvider
    {
        Image Image { get; }
        ImageSize ImageSize { get; set; }
    }
}
