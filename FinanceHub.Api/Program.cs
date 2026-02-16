using FinanceHub.Api.Context;
using FinanceHub.Api.Endpoints;
using FinanceHub.Application.Abstractions.Context;
using FinanceHub.Application.Abstractions.Repositories;
using FinanceHub.Application.Abstractions.Security;
using FinanceHub.Application.Services.Integration;
using FinanceHub.Application.Services.Ui;
using FinanceHub.Infrastructure.Persistence;
using FinanceHub.Infrastructure.Persistence.Identity;
using FinanceHub.Infrastructure.Persistence.Repositories;
using FinanceHub.Infrastructure.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// HttpContext (ICurrentContext için gerekli)
builder.Services.AddHttpContextAccessor();

// EF Core
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlServer(
        builder.Configuration.GetConnectionString("Sql"),
        sql => sql.MigrationsAssembly("FinanceHub.Infrastructure")
    );
});

// Identity
builder.Services
    .AddIdentity<AppUser, IdentityRole<Guid>>(opt =>
    {
        opt.Password.RequireNonAlphanumeric = false;
        opt.Password.RequireUppercase = false;
        opt.Password.RequireLowercase = false;
        opt.Password.RequireDigit = false;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// DataProtection (Integration Secrets Encryption)
builder.Services.AddDataProtection();
builder.Services.AddScoped<IIntegrationSecretProtector, IntegrationSecretProtector>();

// ===== Application Context =====
builder.Services.AddScoped<ICurrentContext, HttpCurrentContext>();

// ===== Repositories (Infrastructure implementations) =====
builder.Services.AddScoped<ICoreRepository, CoreRepository>();
builder.Services.AddScoped<IUiRepository, UiRepository>();
builder.Services.AddScoped<IIntegrationRepository, IntegrationRepository>();

// ===== Operations / Services (Application Use-cases) =====
builder.Services.AddScoped<UiLocalizationOperations>();
builder.Services.AddScoped<IntegrationOperations>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// ---- Runtime'da migrate + seed ----
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DbSeeder.SeedAsync(db);
}

// Health
app.MapGet("/health", () => Results.Ok("OK"));

// ===== Endpoint mapping =====
app.MapUiEndpoints();
app.MapIntegrationEndpoints();

app.Run();
