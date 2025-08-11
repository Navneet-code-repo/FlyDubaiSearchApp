using System.ComponentModel;
using System.Reflection;

namespace FlyDubaiSearchApp.Application.Common.Extensions
{
    public static class EnumExtensions
    {
        public static string GetDescription(this object enumValue)
        {
            if (enumValue == null) return string.Empty;

            var type = enumValue.GetType();
            if (!type.IsEnum) return enumValue.ToString();

            var field = type.GetField(enumValue.ToString());
            var attribute = field?.GetCustomAttribute<DescriptionAttribute>();
            return attribute?.Description ?? enumValue.ToString();
        }
    }
}
