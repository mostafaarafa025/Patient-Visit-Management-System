using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientVisitManagementSystem.DomainLayer.Entites
{
    public class Visit:BaseEntity
    {
        public string Type { get; set; }
        public string DoctorName { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        [ForeignKey("Patient")]
        public int PatientId {  get; set; }
        public virtual Patient Patient { get; set; }
        public virtual ICollection<LabResult> LabResults { get; set; }=new HashSet<LabResult>();
        public virtual Billing Billing { get; set; }
    }
}
