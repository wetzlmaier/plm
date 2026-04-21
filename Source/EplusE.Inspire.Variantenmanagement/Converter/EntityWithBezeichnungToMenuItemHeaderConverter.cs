using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.Variantenmanagement.Converter
{
    /// <summary>
    /// <see cref="IValueConverter"/> to convert from <see cref="EntityWithBezeichnung"/> to a <see cref="MenuItem"/> header.
    /// </summary>
    public class EntityWithBezeichnungToMenuItemHeaderConverter : IValueConverter
    {
        /// <summary>
        /// <see cref="IValueConverter.Convert"/>
        /// </summary>
        /// <param name="value"></param>
        /// <param name="targetType"></param>
        /// <param name="parameter"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var entity = value as EntityWithBezeichnung;

            if (entity == null)
                throw new ArgumentOutOfRangeException("value");

            if (entity is Auspraegung)
            {
                var auspraegung = (Auspraegung)entity;
                return string.Format("{0} ({1})", auspraegung.Bezeichnung, auspraegung.Bestellcode);
            }
            return entity.Bezeichnung;
        }

        /// <summary>
        /// <see cref="IValueConverter.ConvertBack"/>
        /// </summary>
        /// <param name="value"></param>
        /// <param name="targetType"></param>
        /// <param name="parameter"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
