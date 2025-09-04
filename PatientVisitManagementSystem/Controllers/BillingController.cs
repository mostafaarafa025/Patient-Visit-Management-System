using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using PatientVisitManagementSystem.ApplicationLayer.IServicesInterfaces;

namespace PatientVisitManagementSystem.PresentationLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BillingController : ControllerBase
    {
        private readonly IBillingService billingService;
        public BillingController(IBillingService _billingService)
        {
            this.billingService = _billingService;
        }
        [HttpPut("{id:int}/pay")]
        public async Task<ActionResult> Pay(int id)
        {
            var result = await billingService.MarkAsPaidAsync(id);
            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }
    }
}
