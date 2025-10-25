
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.BearerToken;
using SimpleStore.Application.Common.Options;
using SimpleStore.Application.Features.Languages.Queries.GetLanguages;
using SimpleStore.Application.Interfaces;
using SimpleStore.Core.Interfaces;
using SimpleStore.Core.Interfaces.Respositories;
using SimpleStore.Infrastructure.Data;
using SimpleStore.Infrastructure.Repositories;
using SimpleStore.Infrastructure.Services;
using SimpleStore.Middlewares;
using Swashbuckle.AspNetCore.JsonMultipartFormDataSupport.Extensions;
using Swashbuckle.AspNetCore.JsonMultipartFormDataSupport.Integrations;
using System.Reflection;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using FluentValidation;
using SimpleStore.Application.Features.Brands.Commands.AddBrand;
using MediatR;
using SimpleStore.Application.Common.Behaviors;

namespace SimpleStore {
    public class Program {
        public static void Main(string[] args) {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            
            builder.Services.AddSwaggerGen(options => {
                
                #region authSwagger
                //Add JWT Bearer token support in Swagger UI
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter your valid token in the text input below.\n\nExample: `Bearer eyJhbGciOi...`"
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
                options.UseInlineDefinitionsForEnums();
                #endregion

            });

            builder.Services.AddHttpContextAccessor();

            builder.Services.AddScoped<ExceptionHandlingMiddleware>();
            builder.Services.AddScoped<RequestLogMiddleware>();

            builder.Services.AddScoped<ApplicationDbContext>();
            builder.Services.AddScoped<IUnitOfWork,UnitOfWork>();
            builder.Services.AddScoped<IFileService,FileService>();
            builder.Services.AddScoped<IBase64Service,Base64Service>();
            builder.Services.AddScoped<ITokenService,TokenService>();
            builder.Services.AddScoped<IHttpService,HttpService>();
            builder.Services.AddScoped<ICurrentUserService,CurrentUserService>();

            builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            builder.Services.AddMediatR(c => c.RegisterServicesFromAssembly(typeof(GetLanguagesQuery).Assembly));
            builder.Services.AddValidatorsFromAssembly(Assembly.Load("SimpleStore.Application"));

            builder.Services.AddJsonMultipartFormDataSupport(JsonSerializerChoice.Newtonsoft);

            JwtOption jwtOption = new JwtOption() {
                Issuer = builder.Configuration["Jwt:Issuer"] ?? "Unknown",
                Audience = builder.Configuration["Jwt:Audience"] ?? "Unknown",
                LifeTimeMin = int.Parse(builder.Configuration["Jwt:LifeTimeMin"] ?? "30"),
                Key = builder.Configuration["Jwt:Key"] ?? "Unknown"
            };
            builder.Services.AddSingleton(jwtOption);

            builder.Services.AddAuthorization();
            builder.Services.AddAuthentication("Bearer")
            .AddJwtBearer("Bearer", options => {
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters {
                    ValidateIssuer = true,
                    ValidIssuer = jwtOption.Issuer,

                    ValidateAudience = true,
                    ValidAudience = jwtOption.Audience,

                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOption.Key))
                };
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment()) {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseMiddleware<RequestLogMiddleware>();
            app.UseMiddleware<ExceptionHandlingMiddleware>();

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseAuthorization();



            app.MapControllers();

            app.Run();
        }
    }
}
