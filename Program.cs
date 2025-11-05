using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using CrudCloud.Configuration;
using CrudCloud.Custom;
using CrudCloud.Data;
using CrudCloud.Data.Repositories.Implementations;
using CrudCloud.Data.Repositories.Interfaces;
using CrudCloud.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

builder.Services.AddDbContext<MySqlDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 36))
    )
);
//Email sender
builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("SmtpSettings"));

//Repositorios
builder.Services.AddScoped<IUser, UserRepository>();
builder.Services.AddScoped<IPlan, PlanRepository>();

//Servicios
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<IEmailService, SmtpEmailService>();

//Utilidades
builder.Services.AddSingleton<Utilities>();

//CORS
// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigin", policy =>
    {
        policy.AllowAnyOrigin() /*WithOrigins(  //CUANDO tengamos front desplegado
                "https://tudominio.com",          // Dominio de tu frontend
                "http://localhost:5173"           // Ejemplo: Vite/React
            )*/
            .AllowAnyHeader()
            .AllowAnyMethod();
        /*.AllowCredentials();*/ //Descomentar cuando tengamos front desplegado
    });
});


//JWT
builder.Services.AddAuthentication(config =>
{
    config.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    config.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(config =>
{
    config.RequireHttpsMetadata = false;
    config.SaveToken = true;
    config.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        ValidateIssuer = false, //que apps externas puedan usar la API
        /*ValidIssuer = "https://api.tu-dominio.com"*/
        ValidateAudience = false, //Quien puede acceder, se pondrá el dominio después
        /*ValidAudience = "https://cliente-frontend.com",*/
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]!))
    };
});

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseSwagger();
app.UseSwaggerUI();


//cors
app.UseCors("AllowSpecificOrigin");

app.MapControllers();
app.UseAuthentication();
app.UseHttpsRedirection();

app.Run();