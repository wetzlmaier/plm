using System;
using System.Globalization;
using System.Windows.Data;
using EplusE.Inspire.Common.Globalization;

namespace EplusE.Inspire.Common
{
    public class EnumValueToStringConverter<T> : IValueConverter
    {
        private readonly Type _enumType;

        public EnumValueToStringConverter(Type enumType)
        {
            _enumType = enumType;
        }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (Equals(value, null))
                throw new ArgumentNullException();

            if (value.GetType() != typeof(T))
                throw new ArgumentOutOfRangeException("value");

            if (targetType != typeof(string))
                throw new ArgumentOutOfRangeException("targetType");

            foreach (Enum enumValue in Enum.GetValues(_enumType))
            {
                if (Equals((T)((object)enumValue), (T)value))
                {
                    var localized = Translator.Translate(enumValue);
                    return localized ?? Enum.GetName(value.GetType(), value);
                }
            }

            throw new NotSupportedException();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is string))
                throw new ArgumentOutOfRangeException("value");

            if (targetType!=typeof(T))
                throw new ArgumentOutOfRangeException("targetType");

            foreach (Enum enumValue in Enum.GetValues(_enumType))
            {
                var localized = Translator.Translate(enumValue);
                if (Equals(localized ?? Enum.GetName(_enumType, enumValue), (string)value))
                {
                    return (T)(object)enumValue;
                }
            }

            throw new NotSupportedException();
        }
    }
}
