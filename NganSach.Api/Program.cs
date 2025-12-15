using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using NganSach.Api.Filters;
using NganSach.Api.Mappings;
using NganSach.Core.Interfaces.Usecases;
using NganSach.Core.Services;
using NganSach.Core.Validators;
using NganSach.Infrastructure;
using NganSach.Infrastructure.Persistence;
using NganSach.Infrastructure.Settings;


var builder = WebApplication.CreateBuilder(args);

// Add DI + Infrastructure
builder.Services.AddInfrastructure(builder.Configuration);

// Controllers + JSON
builder.Services.AddControllers().AddNewtonsoftJson();

// FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<ChiTietThuChiValidator>();


// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));
//Auth
builder.Services.AddScoped<IAuthService, AuthService>();
// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database settings
builder.Services.Configure<DatabaseSettings>(
    builder.Configuration.GetSection("DatabaseSettings")
);
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    });


// CORS – cho MAUI gọi API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});
builder.Services.AddDbContext<BudgetDbContext>(options =>
{
    options
        .UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
        .EnableSensitiveDataLogging()
        .EnableDetailedErrors();
});

var app = builder.Build();

// Swagger
app.UseSwagger();
app.UseSwaggerUI();

// Exception middleware (global)
app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();

// CORS
app.UseCors("AllowAll");

// Authorization (bỏ nếu không dùng)
app.UseAuthorization();

app.MapControllers();

app.Run();
