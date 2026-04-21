using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;

namespace EplusE.Inspire.Common.ComponentModel
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false)]
    public class LocalizedDisplayNameAttribute : DisplayNameAttribute
    {
        private readonly string _displayNameResourceName;
        private readonly Type _displayNameResourceType;
        private string _displayName;

        public LocalizedDisplayNameAttribute(Type type, Type displayNameResourceType)
            : this(type.Name + "DisplayName", displayNameResourceType)
        {

        }

        public LocalizedDisplayNameAttribute(Type type, string propertyName, Type displayNameResourceType)
            : this(type.Name + propertyName + "DisplayName", displayNameResourceType)
        {

        }

        public LocalizedDisplayNameAttribute(string displayNameResourceName, Type displayNameResourceType)
        {
            _displayNameResourceName = displayNameResourceName;
            _displayNameResourceType = displayNameResourceType;
        }

        public override string DisplayName
        {
            get
            {
                if (string.IsNullOrEmpty(_displayName))
                    _displayName = LocalizeDisplayName(DisplayNameResourceName, DisplayNameResourceType);

                return _displayName;
            }
        }

        private static string LocalizeDisplayName(string displayNameResourceName, Type displayNameResourceType)
        {
            if ((displayNameResourceType == null) || string.IsNullOrEmpty(displayNameResourceName))
            {
                throw new InvalidOperationException("Need both resource type and resource name");
            }

            PropertyInfo property = displayNameResourceType.GetProperty(displayNameResourceName, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static);
            if (property != null)
            {
                MethodInfo getMethod = property.GetGetMethod(true);
                if ((getMethod == null) || (!getMethod.IsAssembly && !getMethod.IsPublic))
                {
                    property = null;
                }
            }

            if (property == null)
            {
                throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, "Resource type '{0}' does not have property '{1}'", displayNameResourceType.FullName, displayNameResourceName));
            }

            if (property.PropertyType != typeof(string))
            {
                throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, "Resource property '{0}' not string type '{1}'", new object[] { property.Name, displayNameResourceType.FullName }));
            }

            return (string)property.GetValue(null, null);
        }

        public string DisplayNameResourceName
        {
            get { return _displayNameResourceName; }
        }

        public Type DisplayNameResourceType
        {
            get { return _displayNameResourceType; }
        }

        public static IDictionary<string, string> CreateDictionary<T>()
        {
            return CreateDictionary(typeof(T));
        }

        public static IDictionary<string, string> CreateDictionary(Type type)
        {
            if (type == null)
                throw new ArgumentNullException("type");

            IDictionary<string, string> displayNames = new Dictionary<string, string>();
            foreach (var property in type.GetProperties())
            {
                var attributes = (LocalizedDisplayNameAttribute[])property.GetCustomAttributes(typeof(LocalizedDisplayNameAttribute), true);
                var displayName = (attributes.Length == 0) ? property.Name : attributes[0].DisplayName;
                displayNames.Add(property.Name, displayName);
            }

            return displayNames;
        }
    }
}
