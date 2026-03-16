using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Hotelmanagement.Common.Extensions
{
    public static class EnumExtension
    {
        public static List<KeyValuePair<string, string>> GetEnumDisplayValues<T>() where T : Enum
        {
            return Enum.GetValues(typeof(T))
                .Cast<T>()
                .Select(e =>
                {
                    var displayAttr = e.GetType()
                        .GetField(e.ToString())
                        ?.GetCustomAttribute<DisplayAttribute>();

                    var displayName = displayAttr?.Name ?? e.ToString();

                    return new KeyValuePair<string, string>(e.ToString(), displayName);
                }).ToList();
        }
        public static List<KeyValuePair<int, string>> GetEnumValuesAndDisplayNames<T>() where T : Enum
        {
            return Enum.GetValues(typeof(T))
                .Cast<T>()
                .Select(e =>
                {
                    var field = e.GetType().GetField(e.ToString());
                    var displayAttr = field?.GetCustomAttribute<DisplayAttribute>();

                    return new KeyValuePair<int, string>(
                        Convert.ToInt32(e),
                        displayAttr?.Name ?? e.ToString()  // Use Display.Name if available
                    );
                })
                .ToList();
        }
        public static string GetDisplayName(this Enum enumValue)
        {
            var attribute = enumValue.GetType()
                .GetField(enumValue.ToString())
                ?.GetCustomAttributes(typeof(DisplayAttribute), false)
                .FirstOrDefault() as DisplayAttribute;

            return attribute?.Name ?? enumValue.ToString();
        }
    }
}
