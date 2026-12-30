using HawalekNow.Api.Shared.Diagnostics;
using HawalekNow.Api.Shared.Security;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace HawalekNow.Api.Shared.OpenApi;

public sealed class ApiDocumentTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["SessionCookie"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.ApiKey,
            In = ParameterLocation.Cookie,
            Name = "__Host-HawalekNow.Access",
            Description = "HTTPS-only HttpOnly session cookie set by login. Keep the current cookie jar; do not paste access tokens or use an Authorization header. Mutations also require the current-principal CSRF request token."
        };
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
            "Each product result carries imageId for products/{id}/images/{imageId}/thumbnail. Anonymous GET stores/{id}/products lists that store's public products with prices per branch (default20, maximum50). " +
            "GET products and GET stores list only the identifiers of currently public pages for a site map (maximum1000 per page, within the search quota). " +
            "AdminOnly GET/PUT admin/search/settings controls showUnavailable (default true), with CSRF, current rowVersion, required reason and atomic audit. The setting filters listings before pagination; there is no search result/settings cache. " +
            "Search synonym groups are AdminOnly reference data, with bilingual group names, original terms and atomic rowVersion updates. Search normalizes original free text only in its projection and expands active administrative synonyms without raw query syntax. " +
            "ActiveCustomer GET/PUT/DELETE me/favorites/products and me/favorites/stores use the session owner, idempotent writes and independent pages (default20, maximum50). Hidden or deleted targets remain unavailable references without private content. " +
            "ActiveCustomer POST reports/products/{id} accepts multipart reason (WrongPrice, WrongAvailability, MisleadingContent, ProhibitedProduct, Other), optional note up to2000 characters and one optional JPEG/PNG image up to2MiB/2048px. Images are reencoded without metadata and remain private; receipts omit reporter identity, notes and storage keys. Reports never automatically hide or suspend content. " +
            "ActiveCustomer POST reports/pickup-points/{id} reuses the private report contract and accepts WrongLocation, MissingLocation, UnsafeLocation, UnusedLocation, RequestAlternativeLocation or Other. The target must be a public PickupPoint belonging to its server-resolved store; ordinary branches and product identifiers are rejected. " +
            "AdminOnly GET admin/reports and admin/reports/{id} provide bounded review data without reporter identity, decision actor/reason or storage keys. GET admin/reports/{id}/attachment streams private PNG only to Admin. PUT admin/reports/{id}/review requires status, current rowVersion and reason; Open moves to UnderReview or Dismissed, UnderReview to Resolved or Dismissed; terminal states cannot reopen. State and audit commit atomically, and report decisions never automatically change content visibility. " +
            "A Resolved manual report review persists one encrypted notification intention and its idempotency ledger in the same SQL transaction as the decision/audit. The existing Hangfire Outbox worker delivers minimal merchant email with retries; the 200 decision response is not external delivery confirmation. SMTP acceptance and SQL are separate and a lost acknowledgement can duplicate email; no exactly-once or inbox guarantee. Reporter identity, private notes, admin reason and report attachments are excluded from notification content. " +
            "Analytics GET analytics/visitor initializes a protected HttpOnly Secure SameSite=Strict anonymous cookie over HTTPS before tracking; POST analytics/events accepts only eventId/eventType/targetType/targetId with CSRF. " +
            "SearchImpression and ProductView target Product; StoreView targets Store; Phone/WhatsApp target either. Client save events, Directions, account/merchant/visitor identifiers and timestamps are rejected. Public GET/search never proves an on-screen impression and does not capture one automatically. " +
            "Account identity and target ownership come from the trusted session and live module contracts. Login deletes the anonymous cookie without linking or merging its historical activity; even event receipts use separate actor scopes. No IP or fingerprint is stored, and signed-in merchant self activity is excluded. " +
            "ProductView/StoreView use a durable rolling30-minute window; Phone/WhatsApp use10 seconds. At the exact boundary a new event counts; suppressed reports do not extend the anchor. Replaying the same eventId creates no additional row even after restart/window expiry; a distinct search exposure uses a new id. Favorite saves are captured only on actual state additions in the favorite transaction. " +
            "VerifiedMerchantSetup GET me/analytics/stores/{storeId} and /products recheck current account/profile/ownership inside data access. Totals read committed SQL directly without daily jobs/cache. Product pages default20/max50 include owned draft/hidden/trash; purged products leave the page while store event totals remain. No individual visitor/activity identifiers are returned. " +
            "Counts include accepted impressions/views/clicks/saves and separately suppressed reports; repeated identical HTTP receipts are not suppressed-report rows. Current favorites can include pre-P08 saves without invented history, while save totals are cumulative since capture began. Store contact totals include store and product targets. AsOf is read completion time, not a transaction-wide snapshot across tables. " +
            "AdminOnly GET admin/operations exposes account/report/message/job counts. GET admin/operations/outbox supports Pending/Processing/Sent/Suppressed/Failed and bounded pages, safe known kinds/failure codes, metadata and rowVersion only. No subject, payload, OTP, private report data, job arguments or raw exceptions. Job reads never initialize/upgrade Hangfire schema; Initialized=false means absent schema. " +
            "POST admin/operations/outbox/{id}/retry requires current active confirmed Admin, CSRF, rowVersion and reason. Only eligible Failed messages from opted-in handlers may reset attempts, up to3 recovery cycles, with atomic audit/concurrency. SupportsRecovery describes the handler capability, not current eligibility. Expired/locked/consumed/replaced OTPs and accepted/suppressed notifications cannot replay. Missing CSRF is400; stale/ineligible state is409. Hangfire Dashboard is not exposed. " +
            "Validated correlation metadata follows new outbox intentions into worker logs, which contain message id/attempt/bounded outcome/code/duration only. Historical null correlations use a safe fallback without historical request attribution. Basic liveness does not check SQL/email readiness. " +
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
                    if (response.Content?.TryGetValue("application/problem+json", out var problem) == true)
                        problem.Schema = SafeProblemSchema();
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
