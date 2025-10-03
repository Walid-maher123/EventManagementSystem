
using DomainLayer.Contract;
using DomainLayer.Models;
using DTOs.PayPalDTOs;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PersistanceLayer.Contexts;
using PersistanceLayer.HelperClassesInPersistance;
using Scalar.AspNetCore;
using ServiceAbstractionLayer.IServicesAbstraction;
using ServiceAbstractionLayer.IServicesAbstraction.IPayPal;
using ServiceImplementationLayer.Mappers;
using ServiceImplementationLayer.ServicesImplementation;
using ServiceImplementationLayer.ServicesImplementation.PayPal;
using System;
using System.Text;

namespace EventManagementSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            builder.Services.AddControllers();
            builder.Services.AddOpenApi();
            #region  Context

            builder.Services.AddDbContext<EventDbContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.
                    GetConnectionString("DefaultConnection"));
            });

            #endregion

            #region Caching

            builder.Services.AddMemoryCache(option =>
            {
                option.SizeLimit = 1024;
            });

            #endregion

            #region InjectServices
            builder.Services.AddScoped<IEventServices, EventService>();
            builder.Services.AddScoped<IRegistrationService, RegistrationService>();
            builder.Services.AddScoped<IPaymentGateway, PaymentGateway>();
            builder.Services.AddScoped<IPaymentService, PaymentService>();
            builder.Services.AddScoped<IPayPalClientFactory, PayPalClientFactory>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<ICategotyService, CategoryService>();
            builder.Services.AddScoped<IToken, Token>();

            #endregion

            #region PayPalServices
            builder.Services.Configure<PayPalOptionsDTO>
               (builder.Configuration.GetSection("PayPal"));
            #endregion

            #region Mappers
            builder.Services.AddAutoMapper(typeof(EventMapper).Assembly);
            builder.Services.AddAutoMapper(typeof(RegisterMapper).Assembly);
            #endregion

            #region IDentity
            builder.Services.AddIdentity<User, IdentityRole<int>>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;

                options.User.RequireUniqueEmail = true;

            })
               .AddEntityFrameworkStores<EventDbContext>()
               .AddDefaultTokenProviders();

            #endregion



            #region Security
            builder.Services.AddAuthentication(option =>
            {
                option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

            }).AddJwtBearer(option =>
            {
                option.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
                };
            });
            #endregion

            var app = builder.Build();

             #region MiddleWare

            app.UseMiddleware<CustomException>();

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }
            #endregion


            app.Run();
                
    }    }
}
