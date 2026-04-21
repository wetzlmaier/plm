using System;
using System.Globalization;
using System.Reflection;
using EplusE.Inspire.Common.ComponentModel;

namespace EplusE.Inspire.Common.Globalization
{
    public static class Translator
    {
        public static string Translate(Type type)
        {
            if (type == null)
                throw new ArgumentNullException("type");

            var attributes = type.GetCustomAttributes(typeof(LocalizedDisplayNameAttribute), true);

            if (attributes.Length == 0)
            {
                if (type.IsGenericType && (type.GetGenericArguments().Length == 1))
                    return Translate(type.GetGenericArguments()[0]);

                return null;
            }

            return ((LocalizedDisplayNameAttribute)attributes[0]).DisplayName;
        }

        public static string Translate(PropertyInfo propertyInfo)
        {
            if (propertyInfo == null)
                throw new ArgumentNullException("propertyInfo");

            var attributes = propertyInfo.GetCustomAttributes(typeof(LocalizedDisplayNameAttribute), true);

            return attributes.Length == 0 ? Translate(propertyInfo.PropertyType) : ((LocalizedDisplayNameAttribute)attributes[0]).DisplayName;
        }

        public static string Translate(Type type, string property)
        {
            if (type == null)
                throw new ArgumentNullException("type");

            if (property == null)
                throw new ArgumentNullException("property");

            PropertyInfo propertyInfo = type.GetProperty(property);

            if (propertyInfo == null)
            {
                throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, "Type '{0}' does not have property '{1}'", type.FullName, property));
            }

            return Translate(propertyInfo);
        }

        public static string Translate(Enum e)
        {
            var type = e.GetType();
            var memberInfo = type.GetMember(Enum.GetName(e.GetType(), e));
            var attributes = memberInfo[0].GetCustomAttributes(typeof(LocalizedDisplayNameAttribute), false);
            return attributes.Length == 0 ? null : ((LocalizedDisplayNameAttribute)attributes[0]).DisplayName;
        }
    }
}
