using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientVisitManagementSystem.ApplicationLayer.DTOs.LabResult
{
    public class LabResultReadDto
    {
        public int Id { get; init; }
        public int VisitId { get; init; }
        public string TestName { get; init; }
        public string ResultValue { get; init; }    
        public string? Unit { get; init; }
        public DateTime Date { get; init; }
    }
}
