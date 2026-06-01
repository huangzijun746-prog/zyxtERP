using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SmartCollaboration.API.Middlewares;
using SmartCollaboration.Application.Interfaces;
using SmartCollaboration.Application.Mapping;
using SmartCollaboration.Application.Services;
using SmartCollaboration.Application.Validators;
using SmartCollaboration.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// JWT Authentication
var jwtSection = builder.Configuration.GetSection("Jwt");
var secretKey = jwtSection["SecretKey"]!;
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSection["Issuer"],
        ValidAudience = jwtSection["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ClockSkew = TimeSpan.Zero
    };
});

// CORS
var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? ["http://localhost:5173"];
builder.Services.AddCors(options =>
{
    options.AddPolicy("Default", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Services
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IApprovalService, ApprovalService>();
builder.Services.AddScoped<INoticeService, NoticeService>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<ILogService, LogService>();
builder.Services.AddScoped<IStatisticsService, StatisticsService>();
builder.Services.AddScoped<IAttendanceService, AttendanceService>();
builder.Services.AddScoped<IMessageService, MessageService>();
builder.Services.AddScoped<SmartCollaboration.Infrastructure.Services.IFileStorageService, SmartCollaboration.Infrastructure.Services.FileStorageService>();
builder.Services.AddSingleton<SmartCollaboration.Infrastructure.Services.IOperationLogQueue, SmartCollaboration.Infrastructure.Services.OperationLogQueue>();
builder.Services.AddScoped<SmartCollaboration.Infrastructure.Services.IRolePermissionInitializer, SmartCollaboration.Infrastructure.Services.RolePermissionInitializer>();
builder.Services.AddScoped<SmartCollaboration.Infrastructure.Services.IDemoDataSeeder, SmartCollaboration.Infrastructure.Services.DemoDataSeeder>();

// Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "SmartCollaboration API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Bearer Token. Example: Bearer {token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });
});

// SignalR
builder.Services.AddSignalR();

var app = builder.Build();

// Middleware pipeline
app.UseExceptionMiddleware();
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("Default");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<SmartCollaboration.API.Hubs.NotificationHub>("/hubs/notification");
app.MapHub<SmartCollaboration.API.Hubs.ChatHub>("/hubs/chat");

// Initialize role permissions, menus and demo data
await using (var scope = app.Services.CreateAsyncScope())
{
    var initializer = scope.ServiceProvider.GetRequiredService<SmartCollaboration.Infrastructure.Services.IRolePermissionInitializer>();
    await initializer.InitializeAsync();

    var demoSeeder = scope.ServiceProvider.GetRequiredService<SmartCollaboration.Infrastructure.Services.IDemoDataSeeder>();
    await demoSeeder.SeedAsync();
}

// Start operation log queue processor
var logQueue = app.Services.GetRequiredService<SmartCollaboration.Infrastructure.Services.IOperationLogQueue>();
var lifetime = app.Services.GetRequiredService<IHostApplicationLifetime>();
Task.Run(() => logQueue.ProcessQueueAsync(lifetime.ApplicationStopping));

app.Run();
