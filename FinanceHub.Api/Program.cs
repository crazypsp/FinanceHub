using FinanceHub.Infrastructure.Persistence;
using FinanceHub.Infrastructure.Persistence.Identity;
using FinanceHub.Infrastructure.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Sql"),
        sql => sql.MigrationsAssembly("FinanceHub.Infrastructure"));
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

// DataProtection (secret encryption)
builder.Services.AddDataProtection();
builder.Services.AddScoped<IIntegrationSecretProtector, IntegrationSecretProtector>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// ---- Auto migrate + seed (dev/prod tercihine göre koþullandýrýlabilir) ----
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DbSeeder.SeedAsync(db);
}

app.MapGet("/health", () => Results.Ok("OK"));

app.Run();
