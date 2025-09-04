using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PatientVisitManagementSystem.DomainLayer.Entites.Constants;

namespace PatientVisitManagementSystem.DomainLayer.Entites
{
    public class Billing:BaseEntity
    {
        public decimal Amount {  get; set; }
        public BillingStatus Status { get; set; } = BillingStatus.Unpaid;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        [ForeignKey("Visit")]
        public int VisitId {  get; set; }
        public virtual Visit Visit { get; set; }
    }
}
