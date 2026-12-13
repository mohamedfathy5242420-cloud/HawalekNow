using HawalekNow.Api.Shared.Diagnostics;
using HawalekNow.Api.Shared.Security;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace HawalekNow.Api.Shared.OpenApi;

public sealed class ApiDocumentTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.Info.Title = "HawalekNow API";
        document.Info.Version = "v1";
        document.Info.Description = "api/v1 is a fixed controller route prefix, not request version negotiation. " +
            "Identity registration, email confirmation, password reset, sessions and account recovery use HTTPS cookies, CSRF protection and per-peer request quotas. " +
            "Fetch identity/csrf with the current cookie jar before every mutation. Access/refresh tokens are never returned in response bodies. " +
            "Customer and Merchant accounts are separate; specify accountType for login and recovery. Confirmed Pending merchants can prepare their account but cannot publish. " +
            "Self-delete requires password reauthentication and is forbidden for Admin. AccountRecovery OTP restores before the exact30-day deadline without reviving sessions. " +
            "Public Catalog options expose active paths only and use bounded pages with ar/en display names. Admin Catalog writes require AdminOnly, HTTPS, CSRF, quotas and a rowVersion for updates/deletes; conflicting tree moves or references return 409. " +
            "Locations options use governorate/city parent filters and hide inactive ancestor paths; their administration uses the same protections. " +
            "Public Search is anonymous: supply either latitude/longitude for a fixed inclusive1000m geography radius without expansion, or areaId without distance/Nearest. " +
            "GET search returns separately paged Products/Stores/Categories tabs (kind=All by default); search/products returns the product page. Page size defaults20, maximum50 per tab. " +
            "Product listings remain separate per branch with live price/availability. Unavailable appears last; old updates and closed branches are not hidden. " +
            "Relevance, Nearest, PriceAscending and PriceDescending are supported; price orders Products, while other tabs use relevance in All. Explicit Stores/Categories reject price sort. " +
            "AdminOnly GET/PUT admin/search/settings controls showUnavailable (default true), with CSRF, current rowVersion, required reason and atomic audit. The setting filters listings before pagination; there is no search result/settings cache. " +
            "Search synonym groups are AdminOnly reference data, with bilingual group names, original terms and atomic rowVersion updates. Search normalizes original free text only in its projection and expands active administrative synonyms without raw query syntax. " +
            "VerifiedCustomer GET/PUT/DELETE me/favorites/products and me/favorites/stores use the session owner, idempotent writes and independent pages (default20, maximum50). Hidden or deleted targets remain unavailable references without private content. " +
            "VerifiedCustomer POST reports/products/{id} accepts multipart reason (WrongPrice, WrongAvailability, MisleadingContent, ProhibitedProduct, Other), optional note up to2000 characters and one optional JPEG/PNG image up to2MiB/2048px. Images are reencoded without metadata and remain private; receipts omit reporter identity, notes and storage keys. Reports never automatically hide or suspend content. " +
            "VerifiedCustomer POST reports/pickup-points/{id} reuses the private report contract and accepts WrongLocation, MissingLocation, UnsafeLocation, UnusedLocation, RequestAlternativeLocation or Other. The target must be a public PickupPoint belonging to its server-resolved store; ordinary branches and product identifiers are rejected. " +
            "AdminOnly GET admin/reports and admin/reports/{id} provide bounded review data without reporter identity, decision actor/reason or storage keys. GET admin/reports/{id}/attachment streams private PNG only to Admin. PUT admin/reports/{id}/review requires status, current rowVersion and reason; Open moves to UnderReview or Dismissed, UnderReview to Resolved or Dismissed; terminal states cannot reopen. State and audit commit atomically, and report decisions never automatically change content visibility. " +
            "A Resolved manual report review persists one encrypted notification intention and its idempotency ledger in the same SQL transaction as the decision/audit. The existing Hangfire Outbox worker delivers minimal merchant email with retries; the 200 decision response is not external delivery confirmation. SMTP acceptance and SQL are separate and a lost acknowledgement can duplicate email; no exactly-once or inbox guarantee. Reporter identity, private notes, admin reason and report attachments are excluded from notification content. " +
            "SQL/email readiness is not checked. " +
            "Unmatched routes return 404 and unsupported methods return 405 as application/problem+json " +
            "with type, title, status, code and correlationId; no request path or internal diagnostics.";
        foreach (var path in document.Paths.Values)
            foreach (var entry in path.Operations ?? [])
            {
                var operation = entry.Value;
                operation.Parameters ??= [];
                if (entry.Key == HttpMethod.Post || entry.Key == HttpMethod.Put || entry.Key == HttpMethod.Patch || entry.Key == HttpMethod.Delete)
                {
                    operation.Parameters.Add(new OpenApiParameter
                    {
                        Name = BrowserSecurity.CsrfHeader,
                        In = ParameterLocation.Header,
                        Required = true,
                        Description = "Fetch identity/csrf over HTTPS using the current cookies and send its requestToken here. Refresh it after changing principal; this is not an access/refresh token.",
                        Schema = new OpenApiSchema { Type = JsonSchemaType.String, MinLength = 1 }
                    });
                    operation.Responses ??= new OpenApiResponses();
                    foreach (var (status, description) in new[] { ("400", "Invalid CSRF token or request input."), ("403", "HTTPS is required or access is forbidden."), ("429", "Request quota exceeded; honor Retry-After.") })
                        operation.Responses.TryAdd(status, new OpenApiResponse
                        {
                            Description = description,
                            Content = new Dictionary<string, OpenApiMediaType> { ["application/problem+json"] = new() { Schema = SafeProblemSchema() } }
                        });
                }
                operation.Parameters.Add(new OpenApiParameter
                {
                    Name = CorrelationIdMiddleware.HeaderName,
                    In = ParameterLocation.Header,
                    Required = false,
                    Description = "Optional untrusted correlation metadata. Invalid or multiple values are replaced with a generated ID.",
                    Schema = new OpenApiSchema { Type = JsonSchemaType.String, MinLength = 1, MaxLength = 64, Pattern = "^[A-Za-z0-9_-]+$" }
                });
                foreach (var response in operation.Responses?.Values.OfType<OpenApiResponse>() ?? [])
                {
                    if (response.Content?.TryGetValue("image/png", out var image) == true)
                        image.Schema = new OpenApiSchema { Type = JsonSchemaType.String, Format = "binary" };
                    response.Headers ??= new Dictionary<string, IOpenApiHeader>();
                    response.Headers[CorrelationIdMiddleware.HeaderName] = new OpenApiHeader
                    {
                        Description = "The effective correlation ID for this response.",
                        Schema = new OpenApiSchema { Type = JsonSchemaType.String, MinLength = 1, MaxLength = 64, Pattern = "^[A-Za-z0-9_-]+$" }
                    };
                }
                if (operation.Responses?.TryGetValue("500", out var error) == true && error is OpenApiResponse errorResponse)
                {
                    errorResponse.Content = new Dictionary<string, OpenApiMediaType>
                    {
                        ["application/problem+json"] = new()
                        {
                            Schema = SafeProblemSchema()
                        }
                    };
                }
            }
        return Task.CompletedTask;
    }
    private static OpenApiSchema SafeProblemSchema() => new()
    {
        Type = JsonSchemaType.Object,
        AdditionalPropertiesAllowed = false,
        Required = new HashSet<string> { "type", "title", "status", "code", "correlationId" },
        Properties = new Dictionary<string, IOpenApiSchema>
        {
            ["type"] = new OpenApiSchema { Type = JsonSchemaType.String },
            ["title"] = new OpenApiSchema { Type = JsonSchemaType.String },
            ["status"] = new OpenApiSchema { Type = JsonSchemaType.Integer },
            ["code"] = new OpenApiSchema { Type = JsonSchemaType.String },
            ["correlationId"] = new OpenApiSchema { Type = JsonSchemaType.String }
        }
    };
}
