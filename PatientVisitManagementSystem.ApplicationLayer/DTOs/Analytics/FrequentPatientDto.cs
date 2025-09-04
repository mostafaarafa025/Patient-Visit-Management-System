using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientVisitManagementSystem.ApplicationLayer.DTOs.Analytics
{
    public class FrequentPatientDto
    {
        public string PatientName { get; set; }
        public int VisitCount { get; set; }
    }
}
