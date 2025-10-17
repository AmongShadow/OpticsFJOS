using Cun.Optica.Core.Application.Services.Catalogs;
using Cun.Optica.Core.Application.Services.Inventory;
using Cun.Optica.Core.Application.Services.Invoice;
using Cun.Optica.Core.Application.Services.Pacient;
using Cun.Optica.Core.Application.Services.User;
using Microsoft.Extensions.DependencyInjection;

namespace Cun.Optica.Core.Application
{
    public static class ApplicationConfiguration
    {
        public static IServiceCollection AddApplicationConfiguration(this IServiceCollection services)
        {
            services.AddScoped<IUsersService, UsersService>();
            services.AddScoped<IInventoryService, InventoryService>();
            services.AddScoped<IPatientsService, PatientsService>();
            services.AddScoped<ICatalogsService, CatalogsService>();
            services.AddScoped<IPrescriptionsService, PrescriptionsService>();
            services.AddScoped<IInvoiceService, InvoiceService>();

            return services;
        }
    }
}
