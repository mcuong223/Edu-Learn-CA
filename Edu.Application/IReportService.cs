namespace Edu.Application
{
    public interface IReportService
    {
        Task ExportReport(int userId);
    }

    public interface IExcelBuilder
    {
        Task<string> BuildExcel(List<int> data);
    }

    public class ReportService : IReportService
    {
        private IDataReadService dataReadService;
        private IEmailService emailService;
        private IExcelBuilder excelBuilder;
        // thuoc tinh
        // property
        private IGetEmail getEmail;
        public ReportService(
            IDataReadService dataReadService, 
            IEmailService emailService,
            IExcelBuilder excelBuilder,
            IGetEmail getEmail)
        {
            this.dataReadService = dataReadService;
            this.emailService = emailService;
            this.excelBuilder = excelBuilder;
            this.getEmail = getEmail;
        }

        public async Task ExportReport(int userId)
        {
            // usecase:
            // lay data tu db => nhờ infra lấy
            var data = await dataReadService.GetData();
            // xu ly
            // code code code
            // gui email
            var title = "Bao cao thang";
            var excelLink = excelBuilder.BuildExcel(data);
            var body = "Nhan vao day de tai excel: " + excelLink;
            var email = await getEmail.GetEmail(userId);
            await emailService.SendEmail(title, body, email);
        }
    }

    public interface IGetEmail
    {
        // phuong thuc
        // method
        Task<string> GetEmail(int userId);
    }

    public interface IDataReadService
    {
        Task<List<int>> GetData();
    }

    public interface IEmailService
    {
        Task SendEmail(string title, string body, string toEmail);
    }

}
