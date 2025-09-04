using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PatientVisitManagementSystem.ApplicationLayer.DTOs.Visits;
using System.Collections.Generic;
using System.Threading.Tasks;
using PatientVisitManagementSystem.ApplicationLayer.IServicesInterfaces;

namespace PatientVisitManagementSystem.PresentationLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VisitsController : ControllerBase
    {
        private readonly IVisitService visitService;

        public VisitsController(IVisitService visitService)
        {
            this.visitService = visitService;
        }
        [HttpPost]
        public async Task<IActionResult> AddVisit(VisitCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await visitService.AddVisitAsync(dto);
            if (!result.Success) return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message });
        }
    }
}
