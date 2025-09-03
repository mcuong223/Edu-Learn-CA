using Edu.Application;
using Microsoft.AspNetCore.Mvc;

namespace Edu.Web.Controllers
{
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
            await _reportService.ExportReport();
            return Ok();
        }
    }
}
