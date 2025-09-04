using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using PatientVisitManagementSystem.ApplicationLayer.DTOs.Billing;
using PatientVisitManagementSystem.ApplicationLayer.DTOs.LabResult;
using PatientVisitManagementSystem.ApplicationLayer.DTOs.Patient;
using PatientVisitManagementSystem.ApplicationLayer.IServicesInterfaces;
using PatientVisitManagementSystem.DomainLayer.Common;

namespace PatientVisitManagementSystem.PresentationLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService patientService;

        public PatientsController(IPatientService patientService)
        {
            this.patientService = patientService;
        }
        [HttpPost]
        public async Task<IActionResult> AddPatient(PatientCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await patientService.AddPatientAsync(dto);
            if (!result.Success) return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPatientWithVisits(int id)
        {
            var patient = await patientService.GetPatientWithVisitsAsync(id);

            if (patient == null)
                return NotFound(new { message = $"Patient with id {id} not found." });

            return Ok(patient);
        }

        [HttpGet("{id:int}/labresults")]
        public async Task<ActionResult<IEnumerable<LabResultReadDto>>> GetLabResults(int id)
        {
            var labResults = await patientService.GetLabResultsAsync(id);

            if (labResults == null)
                return NotFound($"Patient with id {id} not found");

            return Ok(labResults);
        }

        [HttpGet("{id:int}/billing-summary")]
        public async Task<ActionResult<BillingSummaryDto>> GetBillingSummary(int id)
        {
            var summary = await patientService.GetBillingSummaryAsync(id);
            if (summary is null)
                return BadRequest($"Patient with id {id} not found.");

            return Ok(summary);
        }
    }
}
