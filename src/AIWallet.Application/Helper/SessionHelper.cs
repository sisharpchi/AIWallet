using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.Text;

namespace AIWallet.Application.Helper;

public static class SessionHelper
{
    public static void SetObjectJson(this ISession session, string key, object value)
    {
        session.SetString(key, JsonConvert.SerializeObject(value));
    }

    public static T? GetObjectFromJson<T>(this ISession session, string key)
    {
        var value = session.GetString(key);
        return value == null ? default : JsonConvert.DeserializeObject<T>(value);
    }

    private static void SetString(this ISession session, string key, string value)
    {
        session.Set(key, Encoding.UTF8.GetBytes(value));
    }

    private static string GetString(this ISession session, string key)
    {
        if (session.TryGetValue(key, out byte[] value))
        {
            return Encoding.UTF8.GetString(value);
        }
        return null!;
    }
}
