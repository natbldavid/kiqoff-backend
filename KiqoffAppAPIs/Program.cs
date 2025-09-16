using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using KiqoffAppAPIs.Models; // your namespace with KiqOffDbContext

var builder = WebApplication.CreateBuilder(args);

// --- Services ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add PasswordHasher for AuthUser
builder.Services.AddScoped<IPasswordHasher<AuthUser>, PasswordHasher<AuthUser>>();

// CORS - allow frontend app to call API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()    // Change to specific origin in production
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Get connection string from configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Connection string 'DefaultConnection' not found. " +
        "Set it in appsettings.json, user-secrets, or Azure App Service → Configuration → Connection strings.");
}

// Wire up EF Core with SQL Server
builder.Services.AddDbContext<KiqOffDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

var app = builder.Build();

// --- Pipeline ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Add CORS middleware
app.UseCors("AllowAll");

app.UseAuthorization();
app.MapControllers();

// Optional: apply EF Core migrations automatically at startup (dev/test)
using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<KiqOffDbContext>();
        db.Database.Migrate();
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Error applying database migrations on startup.");
    }
}

// Optional: quick health check
app.MapGet("/db-health", async (KiqOffDbContext db) =>
{
    var ok = await db.Database.CanConnectAsync();
    return ok ? Results.Ok("DB OK") : Results.Problem("DB unreachable");
});

app.Run();
