using System.Text;
using Billetsystem_Backend.Data;
using Billetsystem_Backend.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("BilletDb")
    ?? throw new InvalidOperationException("Connection string 'BilletDb' mangler i appsettings.json'");

// Tilføj vores MariaDb
builder.Services.AddDbContext<BilletDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Tilføj autentificering og controllers til backend
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Tilføj CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("BackendPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Tilføj backend sundhed check
builder.Services.AddHealthChecks();

// Registrer Services
builder.Services.AddScoped<IForestillingService, ForestillingService>();
builder.Services.AddScoped<IBilletbestillingService, BilletbestillingService>();
builder.Services.AddScoped<IOpsummeringService, OpsummeringService>();
builder.Services.AddScoped<IBestillingService, BestillingService>();
builder.Services.AddScoped<IOpfoerelseService, OpfoerelseService>();

// Lav appen
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BilletDbContext>();
    
    db.Database.Migrate();
    Console.WriteLine($"Database: {db.Database.GetDbConnection().Database}");

    Console.WriteLine("Alle migrationer:");
    foreach(var migration in db.Database.GetMigrations())
        Console.WriteLine(migration);
    Console.WriteLine("Anvendte migrations:");
    foreach(var migration in db.Database.GetAppliedMigrations())
        Console.WriteLine(migration);
    Console.WriteLine("Tabeller:");
    var tables1 = db.Model.GetEntityTypes();
    foreach(var table in tables1)
        Console.WriteLine(table.GetTableName());
    
    var tables = db.Database.GetAppliedMigrations();
    Console.WriteLine("Applied migrations:");

    foreach (var migration in tables)
        Console.WriteLine(migration);
    SeedData.Initialize(db);
}

app.UseCors("BackendPolicy");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

// Tilføj autentificering
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();