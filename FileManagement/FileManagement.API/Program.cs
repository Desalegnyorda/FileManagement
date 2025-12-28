using FileManagement.Application;
using FileManagement.Infrastructure;
using FileManagement.Infrastructure.Persistence;
using FileManagement.Core.Entities;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

using System.Text;

var builder = WebApplication.CreateBuilder(args);

// --------------------------------------------------
// 🧩 Add Services
// --------------------------------------------------

// Controllers
builder.Services.AddControllers();

// Configure API behavior options
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "File Management API", Version = "v1" });
});

// Application & Infrastructure Layers
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// --------------------------------------------------
// ✅ DbContext (MUST be before Identity)
// --------------------------------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// --------------------------------------------------
// ✅ Identity (Authentication)
// --------------------------------------------------
builder.Services.AddIdentity<User, IdentityRole<Guid>>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// --------------------------------------------------
// ✅ JWT Authentication
// --------------------------------------------------
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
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
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is not configured")))
    };
});

// --------------------------------------------------
// ✅ Group-Based Authorization Policies
// --------------------------------------------------
builder.Services.AddAuthorization(options =>
{
    // Admin group has full access
    options.AddPolicy("AdminGroupPolicy", policy =>
        policy.RequireClaim("Group", "AdminGroup"));

    // HR group has HR-specific access
    options.AddPolicy("HRGroupPolicy", policy =>
        policy.RequireClaim("Group", "HRGroup"));

    // Employee group has basic access
    options.AddPolicy("EmployeeGroupPolicy", policy =>
        policy.RequireClaim("Group", "EmployeeGroup"));

    // File read access for all authenticated users
    options.AddPolicy("FileReadPolicy", policy =>
        policy.RequireAuthenticatedUser());

    // File write/modify access for Admin and HR
    options.AddPolicy("FileWritePolicy", policy =>
        policy.RequireClaim("Group", "AdminGroup", "HRGroup"));

    // Admin-only operations
    options.AddPolicy("AdminOnlyPolicy", policy =>
        policy.RequireClaim("Group", "AdminGroup"));
});

// --------------------------------------------------
// CORS
// --------------------------------------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularDevServer",
        builder => builder
            .WithOrigins("http://localhost:4200")
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials()
            .WithExposedHeaders("Content-Disposition"));
});

var app = builder.Build();

// --------------------------------------------------
// 🚀 Auto Apply Migrations on Startup
// --------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    var logger = services.GetRequiredService<ILogger<Program>>();

    try
    {
        context.Database.Migrate();
        logger.LogInformation("✅ Database migration applied successfully.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "❌ Error applying database migrations.");
    }
}

// --------------------------------------------------
// 🌐 Configure Middleware
// --------------------------------------------------

// Swagger
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "File Management API v1");
    c.RoutePrefix = string.Empty;
});

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseCors("AllowAngularDevServer");

// 🔐 Auth
app.UseAuthentication();
app.UseAuthorization();

// Controllers
app.MapControllers();

// --------------------------------------------------
// ▶️ Run the App
// --------------------------------------------------
app.Run();
