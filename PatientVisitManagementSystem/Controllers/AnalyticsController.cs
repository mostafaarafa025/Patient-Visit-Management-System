using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PatientVisitManagementSystem.ApplicationLayer.DTOs.Analytics;
using PatientVisitManagementSystem.ApplicationLayer.IServicesInterfaces;
using PatientVisitManagementSystem.ApplicationLayer.Services;

namespace PatientVisitManagementSystem.PresentationLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalyticsController : ControllerBase
    {
        private readonly IAnalyticService analyticService;
        public AnalyticsController(IAnalyticService _analyticService)
        {
            this.analyticService = _analyticService;
        }

        [HttpGet("top-tests")]
        public async Task<ActionResult<List<LabTestAnalyticsDto>>> GetTopTests([FromQuery] int top = 2)
        {
            var result = await analyticService.GetTopTestsAsync(top);
            return Ok(result);
        }
        [HttpGet("frequent-patients")]
        public async Task<ActionResult<List<FrequentPatientDto>>> GetFrequentPatients([FromQuery] int minVisits = 5)
        {
            var result = await analyticService.GetFrequentPatientsAsync(minVisits);
            return Ok(result);
        }

        [HttpGet("frequent-patients-above-average")]
        public async Task<ActionResult<List<FrequentPatientDto>>> GetFrequentPatientsAboveAverage()
        {
            var result = await analyticService.GetFrequentPatientsAboveAverageAsync();
            return Ok(result);
        }
    }
}
