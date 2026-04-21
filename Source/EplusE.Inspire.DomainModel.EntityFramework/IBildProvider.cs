using System.ComponentModel.DataAnnotations.Schema;
using System.Windows.Media.Imaging;

namespace EplusE.Inspire.DomainModel.EntityFramework
{
    public interface IBildProvider : IEntity
    {
        [Column(TypeName = "varbinary(max)")]
        byte[] Daten { get; set; }

        [NotMapped]
        BitmapSource Image { get; set; }

        string Bezeichnung { get; set; }
    }
}
