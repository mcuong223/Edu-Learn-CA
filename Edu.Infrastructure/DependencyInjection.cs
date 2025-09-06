using Edu.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Edu.Infrastructure
{
    // extension method
    public static class DependencyInjection
    {
        public static void AddInfrastructure(this IServiceCollection services)
        {
            // viec cua tao
            services.AddDbContext<EduDbContext>(opt =>
            {
                opt.UseSqlServer("Server=localhost;Database=EduDb;Trusted_Connection=True;TrustServerCertificate=True;");
            });

            // other services
            // ...
            services.AddScoped<IDataReadService, DataReadService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IGetEmail, GetEmailService>();
        }
    }
}
