using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using EplusE.Inspire.Common.Windows.Media.Imaging;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic
{
    /// <summary>
    /// <see cref="BitmapSource"/> that loads the image from the database.
    /// </summary>
    public class DbImageSource : BitmapSourceBase
    {
        /// <summary>
        /// Identifies the <see cref="Identifier"/> dependency property.
        /// </summary>
        public static readonly DependencyProperty IdentifierProperty = DependencyProperty.Register("Identifier", typeof(string), typeof(DbImageSource),
            new PropertyMetadata(null, IdentifierPropertyChanged, CoerceIdentifier), ValidateIdentifier);

        private static bool ValidateIdentifier(object value)
        {
            return true;
        }

        private static object CoerceIdentifier(DependencyObject d, object basevalue)
        {
            return basevalue;
        }

        private void UpdateBitmapImage(Stream stream)
        {
            BitmapSource = new BitmapImage();
            BitmapSource.BeginInit();
            BitmapSource.CacheOption = BitmapCacheOption.OnLoad;
            BitmapSource.StreamSource = stream;
            BitmapSource.EndInit();
            BitmapSource.Freeze();
        }

        /// <summary>
        /// Refreshes the the image if the <see cref="Identifier"/> property has been changed.
        /// </summary>
        /// <param name="e"></param>
        protected virtual void OnIdentifierPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            try
            {
                var bild = BusinessService.Id<Bild>().LoadById((string)e.NewValue);

                using (var stream = new MemoryStream(bild.Daten))
                {
                    UpdateBitmapImage(stream);
                }
            }
            catch (Exception)
            {
                var image = new Bitmap(Properties.Resources.InvalidImage);
                using (var g = Graphics.FromImage(image))
                {
                    g.DrawString((string)e.NewValue, new Font("Arial", 14), new SolidBrush(Color.Black), 10, 10);
                }

                using (var stream = new MemoryStream())
                {
                    image.Save(stream, ImageFormat.Bmp);
                    stream.Seek(0, SeekOrigin.Begin);
                    UpdateBitmapImage(stream);
                }
            }
        }

        private static void IdentifierPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var imageSource = (DbImageSource)d;
            imageSource.OnIdentifierPropertyChanged(e);
        }

        /// <summary>
        /// The identifier of the image.
        /// </summary>
        public string Identifier
        {
            get
            {
                return (string)GetValue(IdentifierProperty);
            }
            set
            {
                SetValue(IdentifierProperty, value);
            }
        }

        internal static IBusinessService BusinessService { get; set; }
    }
}
