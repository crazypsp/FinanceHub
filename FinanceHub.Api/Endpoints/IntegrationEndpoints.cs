using FinanceHub.Application.Services.Integration;
using FinanceHub.Contracts.Common;
using FinanceHub.Contracts.Integration;

namespace FinanceHub.Api.Endpoints;

public static class IntegrationEndpoints
{
    public static IEndpointRouteBuilder MapIntegrationEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/v1/integration");

        g.MapGet("/providers", async (int? providerType, IntegrationOperations ops, CancellationToken ct) =>
        {
            var list = await ops.GetProvidersAsync(providerType, ct);
            return Results.Ok(ApiResult.Ok(list));
        });

        g.MapPost("/company-integrations", async (CreateCompanyIntegrationRequest req, IntegrationOperations ops, CancellationToken ct) =>
        {
            var created = await ops.CreateAsync(req, ct);
            return Results.Ok(ApiResult.Ok(created));
        });

        g.MapGet("/company-integrations/{integrationId:guid}/secrets", async (Guid integrationId, IntegrationOperations ops, CancellationToken ct) =>
        {
            var statuses = await ops.GetSecretStatusesAsync(integrationId, ct);
            return Results.Ok(ApiResult.Ok(statuses));
        });

        g.MapPut("/company-integrations/{integrationId:guid}/secrets", async (Guid integrationId, SetIntegrationSecretRequest req, IntegrationOperations ops, CancellationToken ct) =>
        {
            await ops.SetSecretAsync(integrationId, req, ct);
            return Results.Ok(ApiResult.Ok("OK"));
        });

        return app;
    }
}
