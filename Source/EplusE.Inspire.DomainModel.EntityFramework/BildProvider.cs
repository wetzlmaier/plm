using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Drawing;
using System.Windows.Media.Imaging;
using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.Common.Windows.Media.Imaging;
using EplusE.Inspire.DomainModel.EntityFramework.Properties;

namespace EplusE.Inspire.DomainModel.EntityFramework
{
    public abstract class BildProvider : EntityWithBezeichnung, IBildProvider
    {
        private byte[] _daten;

        [Column(TypeName = "varbinary(max)")]
        [LocalizedDisplayName(typeof(BildProvider), "Daten", typeof(Resources))]
        [Required(ErrorMessageResourceName = "BildProviderDatenRequired", ErrorMessageResourceType = typeof(Resources))]
        public byte[] Daten
        {
            get
            {
                return _daten;
            }
            set
            {
                if (_daten == value)
                    return;

                _daten = value;

                RaisePropertyChanged(() => Daten);
            }
        }

        [NotMapped]
        [LocalizedDisplayName(typeof(BildProvider), "Image", typeof(Resources))]
        [Required(ErrorMessageResourceName = "BildProviderImageRequired", ErrorMessageResourceType = typeof(Resources))]
        public BitmapSource Image
        {
            get
            {
                if (IsSerializing)
                    return null;

                if (Daten == null)
                    return null;

                TypeConverter tc = TypeDescriptor.GetConverter(typeof(Bitmap));

                Bitmap image;
                try
                {
                    image = (Bitmap)tc.ConvertFrom(Daten);
                }
                catch (Exception)
                {
                    image = new Bitmap(Resources.InvalidImage);
                }

                return BitmapSourceHelper.LoadBitmap(image);
            }
            set
            {
                if (IsDeserializing)
                    return;

                TypeConverter tc = TypeDescriptor.GetConverter(typeof(Bitmap));
                Daten = (byte[])tc.ConvertTo(BitmapSourceHelper.SaveBitmap(value), typeof(byte[]));

                RaisePropertyChanged(() => Image);
            }
        }
    }
}
