using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientVisitManagementSystem.ApplicationLayer.DTOs.Visits
{
    public class LabResultCreateDto
    {
        public string TestName { get; set; }
        public string ResultValue { get; set; }
        public string? Unit { get; set; }
        public DateTime? Date { get; set; }
    }
}
