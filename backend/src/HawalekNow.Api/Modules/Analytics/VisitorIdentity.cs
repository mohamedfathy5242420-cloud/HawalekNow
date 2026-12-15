using System.Globalization;
using System.Security.Cryptography;
using HawalekNow.Api.Shared.Security;
using Microsoft.AspNetCore.DataProtection;

namespace HawalekNow.Api.Modules.Analytics;

public sealed class VisitorIdentity(IDataProtectionProvider protection, TimeProvider clock)
{
    private readonly IDataProtector protector = protection.CreateProtector("HawalekNow.Analytics.Visitor.v1");

    public Guid? Read(HttpContext context)
    {
        if (!context.Request.Cookies.TryGetValue(BrowserSecurity.AnalyticsCookie, out var cookie))
            return null;
        try
        {
            var parts = protector.Unprotect(cookie).Split('.');
            return parts.Length == 2 && Guid.TryParseExact(parts[0], "N", out var id) && id != Guid.Empty &&
                long.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var expiry) && clock.GetUtcNow().ToUnixTimeSeconds() < expiry
                ? id : null;
        }
        catch (Exception error) when (error is CryptographicException or FormatException) { return null; }
    }

    public void Initialize(HttpContext context)
    {
        if (Read(context) is not null)
            return;
        var expires = clock.GetUtcNow().AddDays(90);
        var payload = Guid.NewGuid().ToString("N") + "." + expires.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
        context.Response.Cookies.Append(BrowserSecurity.AnalyticsCookie, protector.Protect(payload), new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/",
            Expires = expires
        });
    }
}
