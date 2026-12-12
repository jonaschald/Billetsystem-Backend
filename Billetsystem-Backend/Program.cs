using System.Text;
using Billetsystem_Backend.Data;
using Billetsystem_Backend.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

// Opretter og konfigurerer webapplikationen
var builder = WebApplication.CreateBuilder(args);

// Henter forbindelsesoplysningerne til databasen fra appsettings.json
var connectionString = builder.Configuration.GetConnectionString("BilletDb")
    ?? throw new InvalidOperationException("Connection string 'BilletDb' mangler i appsettings.json");

// Konfigurerer forbindelsen til MariaDB-databasen
builder.Services.AddDbContext<BilletDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Konfigurerer autentifikation med JWT-token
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
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

// Tilføjer understøttelse af adgangskontrol
builder.Services.AddAuthorization();

// Registrerer applikationens controllers
builder.Services.AddControllers();

// Tilføjer OpenAPI til dokumentation af API'et
builder.Services.AddOpenApi();

// Konfigurerer CORS, så frontenden kan kommunikere med backenden
builder.Services.AddCors(options =>
{
    options.AddPolicy("BackendPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Tilføjer health check til kontrol af backendens tilstand
builder.Services.AddHealthChecks();

// Registrerer services og deres tilhørende interfaces
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IForestillingService, ForestillingService>();
builder.Services.AddScoped<IBilletbestillingService, BilletbestillingService>();
builder.Services.AddScoped<IOpsummeringService, OpsummeringService>();
builder.Services.AddScoped<IBestillingService, BestillingService>();
builder.Services.AddScoped<IOpfoerelseService, OpfoerelseService>();

// Bygger webapplikationen ud fra konfigurationen
var app = builder.Build();

// Opretter et scope til initialisering af databasen
using (var scope = app.Services.CreateScope())
{
    // Henter applikationens DbContext
    var db = scope.ServiceProvider.GetRequiredService<BilletDbContext>();

    // Anvender eventuelle migrationer på databasen
    db.Database.Migrate();

    // Initialiserer databasen med startdata
    SeedData.Initialize(db);
}

// Aktiverer den konfigurerede CORS-politik
app.UseCors("BackendPolicy");

// Gør OpenAPI og Scalar tilgængelige i udviklingsmiljøet
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// Omdirigerer HTTP-forespørgsler til HTTPS, når HTTPS er konfigureret
app.UseHttpsRedirection();

// Aktiverer autentifikation og autorisation
app.UseAuthentication();
app.UseAuthorization();

// Tilknytter API-ruterne til de tilhørende controllers
app.MapControllers();

// Tilknytter health check til endpointet /health
app.MapHealthChecks("/health");

// Starter webapplikationen
app.Run();