using Cun.Optica.Core.Application.Services.Catalogs;
using Cun.Optica.Core.Application.Services.Inventory;
using Cun.Optica.Core.Application.Services.Invoice;
using Cun.Optica.Core.Application.Services.Pacient;
using Cun.Optica.Core.Application.Services.User;
using Cun.Optica.Infrastructure.DataAccess.Configurations;
using Cun.Optica.Infrastructure.DataAccess.Persistence;
using Cun.Optica.Infrastructure.DataAccess.Persistence.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Cun.Optica.Infrastructure.DataAccess
{
    public static class DataAccessConfiguration
    {
        public static IServiceCollection AddDataAccessConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            string database = DatabaseResource.ConnectionString!;

            services.AddDbContext<OpticsDbContext>(contextOptions =>
                contextOptions.UseSqlServer(database), ServiceLifetime.Scoped);

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options => {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!))
                };
            });

            services.AddScoped<IUsersRepository, UsersRepository>();
            services.AddScoped<IInventoryRepository, InventoryRepository>();
            services.AddScoped<IPatientsRepository, PatientsRepository>();
            services.AddScoped<ICatalogsRepository, CatalogsRepository>();
            services.AddScoped<IPrescriptionsRepository , PrescriptionsRepository>();
            services.AddScoped<IInvoiceRepository , InvoiceRepository>();

            return services;
        }

        public static IServiceCollection AddDataAccessConnection(this IServiceCollection services, string? environment)
        {
            if (string.IsNullOrEmpty(DatabaseResource.ConnectionString))
                DatabaseResource.ConnectionString = environment;

            return services;
        }
    }
}
