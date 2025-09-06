using Microsoft.EntityFrameworkCore;

namespace Edu.Infrastructure
{
    
    public class EduDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
    }
}
