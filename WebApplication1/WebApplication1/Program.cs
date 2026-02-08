using ProfessionalLogic;
using ProfessionalLogic.Module;
using Serilog;
using AutoMapper;
using ProfessionalLogic.Mapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using ProfessionalLogic.Users;

var argsList = args ?? Array.Empty<string>();

// Bootstrap logger to capture early startup logs (console).
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console()
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(argsList);

    // Use Serilog for the host; read full configuration from appsettings.json and DI services.
    builder.Host.UseSerilog((context, services, configuration) =>
    {
        configuration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext();
    });

    // Add services to the container.
    builder.Services.AddControllers();

    // 注册 AutoMapper（在需要 IMapper 的服务注册之前）
    builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

    // 注册业务层到 DI，使其能注入 ILogger<T> 与 IMapper
    builder.Services.AddScoped<BaseService>();
    builder.Services.AddScoped<IModuleBaseService, ModuleBaseService>();
    builder.Services.AddScoped<IUserBaseService, UserBaseService>();


    // 配置CORS
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAllOrigins", policyBuilder =>
        {
            policyBuilder.AllowAnyOrigin()
                         .AllowAnyMethod()
                         .AllowAnyHeader();
        });
    });

    // 配置认证（示例使用 JWT Bearer；密钥请从配置读取，不要硬编码）
    var jwtKey = builder.Configuration["Jwt:Key"] ?? "YourSuperSecretKeyHere-ChangeThis";
    var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
            ValidateIssuer = false,
            ValidateAudience = false,
            ClockSkew = TimeSpan.Zero
        };
    });

    builder.Services.AddAuthorization();

    var app = builder.Build();

    app.UseHttpsRedirection();

    // 启用CORS，注意顺序要在认证之前
    app.UseCors("AllowAllOrigins");

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();

    Log.Information("Starting web host");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Host terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
