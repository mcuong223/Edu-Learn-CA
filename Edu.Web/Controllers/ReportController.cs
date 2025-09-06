using Edu.Application;
using Microsoft.AspNetCore.Mvc;

namespace Edu.Web.Controllers
{
    // animal => eat
    // dog : animal => eat

    // animal.eat

    [ApiController]
    [Route("[controller]")]
    public class ReportController : ControllerBase
    {
        private readonly IReportService _reportService;
        public ReportController(IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet(Name = "report")]
        public async Task<IActionResult> Export()
        {
            // authentication
            int userId = 1;
            await _reportService.ExportReport(userId);
            return Ok();
        }
    }
}
