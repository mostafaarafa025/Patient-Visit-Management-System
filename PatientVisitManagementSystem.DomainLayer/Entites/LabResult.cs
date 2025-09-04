using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientVisitManagementSystem.DomainLayer.Entites
{
    public class LabResult:BaseEntity
    {
        public string TestName { get; set; }
        public string ResultValue { get; set; }
        public string? Unit { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        [ForeignKey("Visit")]
        public int visitId {  get; set; }
        public virtual Visit Visit { get; set; }
    }
}
