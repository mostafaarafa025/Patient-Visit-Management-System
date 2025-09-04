using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientVisitManagementSystem.ApplicationLayer.DTOs.Visits
{
    public class VisitCreateDto
    {
        public string Type { get; set; }
        public string DoctorName { get; set; }
        public int PatientId { get; set; }
        public DateTime? Date { get; set; }
        public decimal BillingAmount { get; set; }
        public List<LabResultCreateDto> LabResults { get; set; } = new List<LabResultCreateDto>();
    }
}
