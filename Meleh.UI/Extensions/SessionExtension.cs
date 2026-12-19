using System.Text.Json;

namespace Meleh.UI.Extensions;

public static class SessionExtension
{
    public static void Set<T>(this ISession session, string key, T item)
        => session.SetString(key, JsonSerializer.Serialize(item));

    public static T Get<T>(this ISession session, string key) where T : new()
    {
        var value = session.GetString(key);
        return value == null ? new T() : JsonSerializer.Deserialize<T>(value) ?? new T();
    }
}
