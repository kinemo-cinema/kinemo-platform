using Microsoft.OpenApi;

namespace KinemoPlatform.API.Iam.Infrastructure.Documentation;

public static class IamOpenApiTransformer
{
    public static void Apply(OpenApiDocument document)
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Sign in at POST /api/v1/tokens and use the returned token. Manager manages commercial resources and accounts; Technician operates rooms, seats, execution and maintenance. A valid token without the required permission receives 403."
        };
        foreach (var (path, item) in document.Paths)
        {
            if (item.Operations is null) continue;
            foreach (var (method, operation) in item.Operations)
            {
                var anonymous = path == "/health" ||
                    method == HttpMethod.Post && path is "/api/v1/users" or "/api/v1/tokens" or "/api/v1/users/manager-password";
                operation.Security = anonymous ? [] :
                    [new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                    }];
                if (!anonymous)
                {
                    operation.Responses ??= new OpenApiResponses();
                    operation.Responses.TryAdd("403", new OpenApiResponse
                    {
                        Description = "The signed-in account does not have the required cinema role."
                    });
                }
            }
        }
    }
}
