using MediatrExtentsion.Package2026.Models;
using System.Reflection;

namespace MediatrExtentsion.Package2026.Extensions;

public static class Enums
{
    public static IEnumerable<NameValue<T>> ToNameValues<T>() where T : Enum
    {
        return typeof(T)
            .GetFields(BindingFlags.Static | BindingFlags.Public)
            .Select(x => new NameValue<T>
            {
                Name = x.Name,
                Value = (T)x.GetValue(null)
            });
    }
}
