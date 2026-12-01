using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Tracking.Api.Data;

namespace Tracking.Api.Security;
public static class ApiKey
{
    public static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    public static async Task<TrackedDevice?> GetDeviceAsync(HttpContext context, TrackingDbContext db)
    {
        if (!context.Request.Headers.TryGetValue("X-Device-Key", out var key) || string.IsNullOrWhiteSpace(key)) return null;
        var hash = Hash(key.ToString());
        return await db.Devices.SingleOrDefaultAsync(x => x.ApiKeyHash == hash);
    }
}
