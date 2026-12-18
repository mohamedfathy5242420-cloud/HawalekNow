using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace HawalekNow.Api.Shared.OpenApi;

public sealed class ApiSecurityOperationTransformer : IOpenApiOperationTransformer
{
    public Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
    {
        var metadata = context.Description.ActionDescriptor.EndpointMetadata;
        var authorization = metadata.OfType<IAuthorizeData>().ToArray();
        if (metadata.OfType<IAllowAnonymous>().Any() || authorization.Length == 0)
            return Task.CompletedTask;

        operation.Security ??= [];
        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("SessionCookie", context.Document)] = []
        });
        var policies = authorization.Select(value => value.Policy).OfType<string>()
            .Where(value => value.Length > 0).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        var requirement = policies.Length == 0 ? "authenticated session" : string.Join(", ", policies);
        operation.Description = "Requires " + requirement + " over an HTTPS session cookie. " +
            "The browser/cookie jar manages HttpOnly credentials; use login and current-principal CSRF tokens. " + operation.Description;
        return Task.CompletedTask;
    }
}
