using CleanArchitectureApp.Infrastructure.Persistence; // Kalıcı depolama için  
using CleanArchitectureApp.Application.Interfaces.Persistence; // Veri kalıcılığı arayüzleri
using Microsoft.EntityFrameworkCore; // Entity Framework Core
using CleanArchitectureApp.Application.Interfaces.Authentication; // Kimlik doğrulama arayüzleri
using CleanArchitectureApp.Infrastructure.Services.Authentication; // Kimlik doğrulama hizmetleri
using Microsoft.AspNetCore.Authentication.JwtBearer; // JWT kimlik doğrulama
using Microsoft.IdentityModel.Tokens; // JWT token 
using System.Text; // String islemleri için 
using Microsoft.OpenApi.Models; // Swagger UI için
using MediatR; // CQRS pattern için
using CleanArchitectureApp.Application.Behaviors; // Davranışlar için
using FluentValidation; // Doğrulama için
using CleanArchitectureApp.WebAPI.Middlewares; // Ara katmanlar için

var builder = WebApplication.CreateBuilder(args);

// CORS ayarları    
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policyBuilder => 
        policyBuilder.AllowAnyOrigin()
                     .AllowAnyMethod()
                     .AllowAnyHeader());
});


// Swagger UI için  
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "CleanArchitectureApp API", Version = "v1" });
    
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Lütfen 'Bearer' kelimesini YAZMADAN sadece Token'ı buraya yapıştırın."
    });
    
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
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
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IApplicationDbContext, ApplicationDbContext>();

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(JwtSettings.SectionName));
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
        ValidAudience = builder.Configuration["JwtSettings:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:Secret"]!))
    });

builder.Services.AddControllers();

builder.Services.AddValidatorsFromAssembly(typeof(CleanArchitectureApp.Application.Features.Auth.Register.RegisterRequest).Assembly);

builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(typeof(CleanArchitectureApp.Application.Features.Auth.Register.RegisterRequest).Assembly);
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
});

builder.Services.AddHostedService<CleanArchitectureApp.WebAPI.HostedServices.DailyNotificationService>();

var app = builder.Build();

// HTTP request pipeline'ini yapılandır. 
app.UseSwagger();
app.UseSwaggerUI();

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseCors("AllowAll"); // CORS (Cross-Origin Resource Sharing) 

app.UseAuthentication(); // kimlik dogrulama 
app.UseAuthorization(); // yetkilendirme 

app.MapControllers(); // controller'ları haritalandır

app.Run();

