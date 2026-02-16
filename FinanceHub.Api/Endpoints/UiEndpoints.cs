using FinanceHub.Application.Services.Ui;
using FinanceHub.Contracts.Common;

namespace FinanceHub.Api.Endpoints;

public static class UiEndpoints
{
    public static IEndpointRouteBuilder MapUiEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/v1/ui");

        g.MapGet("/menu", async (UiLocalizationOperations ops, CancellationToken ct) =>
        {
            var menu = await ops.GetMenuAsync(ct);
            return Results.Ok(ApiResult.Ok(menu));
        });

        g.MapGet("/forms/{formKey}", async (string formKey, UiLocalizationOperations ops, CancellationToken ct) =>
        {
            var form = await ops.GetFormAsync(formKey, ct);
            return Results.Ok(ApiResult.Ok(form));
        });

        return app;
    }
}
