using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddDbContext<Testapi.Data.AppDbContext>(opt =>
    opt.UseInMemoryDatabase("EmployeeDb"));

// JWT settings
var jwtSettings = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSettings["Key"]
             ?? throw new InvalidOperationException("JWT Key is missing in configuration");
var key = Encoding.ASCII.GetBytes(jwtKey);

// Configure Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"]
                     ?? throw new InvalidOperationException("JWT Issuer missing"),
        ValidAudience = jwtSettings["Audience"]
                     ?? throw new InvalidOperationException("JWT Audience missing"),
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

// Authorization
builder.Services.AddAuthorization();

var app = builder.Build();

// Middleware
app.UseHttpsRedirection();

app.UseAuthentication(); // MUST come first
app.UseAuthorization();

app.MapControllers();

app.Run();
