using BookingManagementService.Data;
using BookingManagementService.Middleware;
using BookingManagementService.Services;
using Microsoft.EntityFrameworkCore;
using BookingManagementService.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Validate and retrieve database connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Connection string 'DefaultConnection' was not found. " +
        "Please configure it in appsettings.Development.json, appsettings.json, or via environment variable 'ConnectionStrings__DefaultConnection'. " +
        "See appsettings.example.json for examples.");
}

// Database provider: SQL Server by default. The free online demo uses SQLite
// (Database:Provider = "Sqlite") so it can run without a paid database server.
var databaseProvider = builder.Configuration["Database:Provider"] ?? "SqlServer";
var useSqlite = string.Equals(databaseProvider, "Sqlite", StringComparison.OrdinalIgnoreCase);

builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (useSqlite)
    {
        options.UseSqlite(connectionString);
    }
    else
    {
        options.UseSqlServer(connectionString);
    }
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Service registrations
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IResourceService, ResourceService>();
builder.Services.AddScoped<IUserService, UserService>();

// Environment-specific CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("DefaultCorsPolicy", policy =>
    {
        if (builder.Environment.IsDevelopment())
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        }
        else
        {
            var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
            if (allowedOrigins.Length > 0)
            {
                policy.WithOrigins(allowedOrigins)
                      .AllowAnyHeader()
                      .AllowAnyMethod();
            }
            else
            {
                policy.SetIsOriginAllowed(_ => false);
            }
        }
    });
});

var app = builder.Build();

// Database lifecycle
if (useSqlite)
{
    // Demo database: the EF Core migrations target SQL Server, so create the
    // SQLite schema directly and add a little sample data.
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
    await DemoDataSeeder.SeedAsync(dbContext);
}
else if (app.Environment.IsDevelopment())
{
    // Apply pending migrations in Development without dropping existing data
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (dbContext.Database.IsRelational())
    {
        await dbContext.Database.MigrateAsync();
    }
}

app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("DefaultCorsPolicy");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Lightweight health check used by the hosting platform
app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }));

app.Run();