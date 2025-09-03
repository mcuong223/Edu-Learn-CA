namespace Edu.Application
{
    public interface IReportService
    {
        Task ExportReport();
    }

    public class ReportService : IReportService
    {
        private IDataReadService dataReadService;
        private IEmailService emailService;
        public ReportService(IDataReadService dataReadService, IEmailService emailService)
        {
            this.dataReadService = dataReadService;
            this.emailService = emailService;
        }

        public async Task ExportReport()
        {
            // usecase:
            // lay data tu db => nhờ infra lấy
            var data = await dataReadService.GetData();
            // xu ly
            // code code code
            // gui email
            await emailService.SendEmail(data);;
        }
    }

    public interface IDataReadService
    {
        Task<List<int>> GetData();
    }

    public interface IEmailService
    {
        Task SendEmail(List<int> data, int userId);
    }

}
