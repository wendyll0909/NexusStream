using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using DotNetEnv;
using NexusStream.API.Data;
using NexusStream.API.Helpers;
using Microsoft.OpenApi.Models;
using NexusStream.API.Middleware;
using NexusStream.API.Filters;
using NexusStream.API.Services;

// Load .env file from project root
Env.Load();

var builder = WebApplication.CreateBuilder(args);

// ========== SECURE: Build Connection String from Environment ==========
var dbServer = Environment.GetEnvironmentVariable("DB_SERVER") ?? "PC\\SQLEXPRESS";
var dbName = Environment.GetEnvironmentVariable("DB_NAME") ?? "NexusStreamDB";
var useTrusted = Environment.GetEnvironmentVariable("DB_TRUSTED_CONNECTION") ?? "true";

string connectionString;
if (useTrusted.ToLower() == "true")
{
    connectionString = $"Server={dbServer};Database={dbName};Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;Connection Timeout=30";
}
else
{
    var dbUser = Environment.GetEnvironmentVariable("DB_USER") ?? "";
    var dbPassword = Environment.GetEnvironmentVariable("DB_PASSWORD") ?? "";
    connectionString = $"Server={dbServer};Database={dbName};User Id={dbUser};Password={dbPassword};MultipleActiveResultSets=true;TrustServerCertificate=True;Connection Timeout=30";
}

// ========== SECURE: JWT Secret from Environment ==========
var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET") ?? 
                throw new Exception("JWT_SECRET environment variable is required! Check your .env file.");

if (jwtSecret.Length < 32)
{
    throw new Exception("JWT_SECRET must be at least 32 characters long for security!");
}

var jwtIssuer = builder.Configuration["JwtSettings:Issuer"] ?? "NexusStreamAPI";
var jwtAudience = builder.Configuration["JwtSettings:Audience"] ?? "NexusStreamClient";

// Database Connection
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions =>
        sqlOptions.CommandTimeout(60)));

// Add JWT Authentication
var key = Encoding.ASCII.GetBytes(jwtSecret);
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // Set to true in production
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

// ========== FIXED: SECURE CORS CONFIGURATION ==========
var allowedOrigins = Environment.GetEnvironmentVariable("ALLOWED_ORIGINS") ?? 
                     (builder.Environment.IsDevelopment() ? "http://localhost:5230,http://localhost:5242" : "");

builder.Services.AddCors(options =>
{
    // Production CORS policy
    options.AddPolicy("Production", policy =>
    {
        if (!string.IsNullOrEmpty(allowedOrigins))
        {
            var origins = allowedOrigins.Split(',', StringSplitOptions.RemoveEmptyEntries);
            policy.WithOrigins(origins)
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .AllowCredentials();
        }
        else
        {
            // Default to localhost only for safety
            policy.WithOrigins("http://localhost:5230", "http://localhost:5242")
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .AllowCredentials();
        }
    });
    
    // Development only - permissive
    if (builder.Environment.IsDevelopment())
    {
        options.AddPolicy("Development", policy =>
        {
            policy.SetIsOriginAllowed(origin => true)
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .AllowCredentials();
        });
    }
});

// Register Services
builder.Services.AddScoped<JwtHelper>();
builder.Services.AddScoped<AuditService>();
builder.Services.AddScoped<EncryptionService>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddSingleton<OtpService>();
builder.Services.AddScoped<CaptchaService>();
builder.Services.AddHttpClient<CaptchaService>();
builder.Services.AddScoped<SanitizationService>();

// Add Controllers with validation filter
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = null;
});

// Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "NexusStream ISCMS API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Add global exception handling middleware
app.UseMiddleware<GlobalExceptionMiddleware>();

// Force HTTPS in production
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
    app.UseHsts();
}

// Configure Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ========== FIXED: Use appropriate CORS policy ==========
if (app.Environment.IsDevelopment())
{
    app.UseCors("Development");
}
else
{
    app.UseCors("Production");
}

// Add Content Security Policy headers
if (!app.Environment.IsDevelopment())
{
    app.Use(async (context, next) =>
    {
        context.Response.Headers.Add("Content-Security-Policy", 
            "default-src 'self'; " +
            "script-src 'self' 'unsafe-inline' 'unsafe-eval' https://cdn.tailwindcss.com https://cdn.jsdelivr.net https://cdnjs.cloudflare.com https://www.google.com https://www.gstatic.com https://www.recaptcha.net; " +
            "style-src 'self' 'unsafe-inline' https://cdn.tailwindcss.com https://fonts.googleapis.com https://cdn.jsdelivr.net; " +
            "font-src 'self' https://fonts.gstatic.com https://cdn.jsdelivr.net data:; " +
            "img-src 'self' data: https: http:; " +
            "connect-src 'self' http://localhost:5230 http://localhost:5242 https://www.google.com https://www.recaptcha.net https://cdnjs.cloudflare.com; " +
            "frame-src 'self' https://www.google.com https://www.recaptcha.net; " +
            "frame-ancestors 'self';");
        
        await next();
    });
}
else
{
    // Development: Permissive CSP
    app.Use(async (context, next) =>
    {
        context.Response.Headers.Add("Content-Security-Policy", 
            "default-src * 'unsafe-inline' 'unsafe-eval' data: blob:; " +
            "script-src * 'unsafe-inline' 'unsafe-eval' data: blob:; " +
            "style-src * 'unsafe-inline'; " +
            "connect-src * 'unsafe-inline' 'unsafe-eval' data: blob:; " +
            "frame-src *;");
        
        await next();
    });
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Serve static files (for frontend)
app.UseDefaultFiles();
app.UseStaticFiles();

// Database connection test
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    try
    {
        var canConnect = dbContext.Database.CanConnect();
        if (canConnect)
        {
            Console.WriteLine("✓ Database connection successful!");
            Console.WriteLine($"  Server: {dbServer}");
            Console.WriteLine($"  Database: {dbName}");
            
            // Apply pending migrations automatically
            var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();
            if (pendingMigrations.Any())
            {
                Console.WriteLine($"Applying {pendingMigrations.Count()} pending migrations...");
                await dbContext.Database.MigrateAsync();
                Console.WriteLine("✓ Migrations applied successfully!");
            }
        }
        else
        {
            Console.WriteLine("⚠ Database connection failed. Please check your .env configuration.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"⚠ Database connection error: {ex.Message}");
        Console.WriteLine("Make sure your database exists in SSMS and connection string is correct.");
    }
}

app.Run();