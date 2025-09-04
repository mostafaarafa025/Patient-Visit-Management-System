using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PatientVisitManagementSystem.DomainLayer.Entites.Constants;

namespace PatientVisitManagementSystem.ApplicationLayer.DTOs.Patient
{
    public class PatientReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string? InsuranceNo { get; set; }
        public List<VisitReadDto> Visits { get; set; } = new List<VisitReadDto>();
    }
}
