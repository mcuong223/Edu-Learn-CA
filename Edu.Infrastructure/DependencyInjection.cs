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
    public class EduDbContext : DbContext
    {

    }

    public class DataReadService : IDataReadService
    {
        private readonly EduDbContext eduDbContext;
        public DataReadService(EduDbContext eduDbContext)
        {
            this.eduDbContext = eduDbContext;
        }
        public async Task<List<int>> GetData()
        {
            // var data = eduDbContext.Database.toli
            // linq
            return [1, 2, 3, 4, 5];
        }
    }

    public class EmailService : IEmailService
    {
        public EmailService(IAmazon amazon, IUserManager userManager)
        {

        }
        public async Task SendEmail(List<int> data, int userId)
        {
            var email = userManager.GetUserEmail(userId);
            amazon.sendEmail(email);
        }
    }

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
        }
    }
}
