using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientVisitManagementSystem.ApplicationLayer.DTOs.Patient
{
    public class VisitReadDto
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string DoctorName { get; set; }
        public DateTime Date { get; set; }
    }
}
