using Edu.Application;
using Microsoft.EntityFrameworkCore;

namespace Edu.Infrastructure
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; }
    }

    // public class GetEmailService : DataReadService // ket thua (inherit)
    // ko phai ket thua, thực hiện hóa (implement)
    public class GetEmailService : IGetEmail 
    {
        private readonly EduDbContext eduDbContext;
        public GetEmailService(EduDbContext eduDbContext)
        {
            this.eduDbContext = eduDbContext;
        }
        public async Task<string> GetEmail(int userId)
        {
            var user = await eduDbContext.Users.FirstAsync(x => x.Id == userId);
            return user.Email;
        }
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
}
