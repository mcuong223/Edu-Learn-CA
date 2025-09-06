using Edu.Application;

namespace Edu.Infrastructure
{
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
}
