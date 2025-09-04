using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PatientVisitManagementSystem.DomainLayer.Entites.Constants;

namespace PatientVisitManagementSystem.DomainLayer.Entites
{
    public class Patient:BaseEntity
    {
        public string Name { get; set; }
        public Gender Gender { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string? InsuranceNo { get; set; }
        public virtual ICollection<Visit>Visits { get; set; }= new HashSet<Visit>();    
    }
}
