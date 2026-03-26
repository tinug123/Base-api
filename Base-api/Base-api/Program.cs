using Serilog;
using Serilog.Events;
using Serilog.Sinks.MSSqlServer;
using Serilog.Extensions.Logging;
using System.Configuration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.OpenApi.Models;
using Helpers;
using js_autocast_msp_api.Modules.Login;
using Model;



var builder = WebApplication.CreateBuilder(args);

// Configure Serilog with SQL Server Sink



var connectionString = builder.Configuration.GetConnectionString("LogConnectionString");
builder.Services.Configure<ConfigSettingsSectionModel>(builder.Configuration.GetSection("ConnectionStrings"));
Log.Logger = new LoggerConfiguration()
    .WriteTo.MSSqlServer(
        connectionString, // Connection string to your SQL Server
        new MSSqlServerSinkOptions
        {
            TableName = "ErrorLogs", // Table name to store logs
            SchemaName = "dbo", // Schema for the table
            AutoCreateSqlTable = true // Automatically create the table if it doesn't exist
        })
    .CreateLogger();
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// Integrate Serilog with the logging system
builder.Services.AddLogging(loggingBuilder =>
{
    loggingBuilder.ClearProviders(); // Clear default logging providers
    loggingBuilder.AddSerilog();     // Add Serilog as the logging provider
});


// Add services to the container
builder.Services.AddControllers();


// Configure JWT Authentication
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
            // Make sure your secret key is at least 32 bytes (256 bits)
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]))
        };
    });

builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();
builder.Services.AddSwaggerGen(c =>
{
c.SwaggerDoc("v1", new OpenApiInfo
{
    Title = "Base API Net Core 8",
    Version = "v1"
});
c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
{
    Name = "Authorization",
    Type = SecuritySchemeType.ApiKey,
    Scheme = "Bearer",
    BearerFormat = "JWT",
    In = ParameterLocation.Header,
    Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 1safsfsdfdfd\"",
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
            new string[] { }
        }
    });
});



// Register services
builder.Services.AddSingleton<ISqlDBHelper, SqlDBHelper>();
builder.Services.AddTransient<ILoginService, LoginService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Use authentication and authorization middleware
app.UseAuthentication();  // Must come before UseAuthorization
app.UseAuthorization();
app.MapControllers();

app.Run();
