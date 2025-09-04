using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientVisitManagementSystem.ApplicationLayer.DTOs.Billing
{
    public class BillingSummaryDto
    {
        public decimal TotalBilled { get; init; }
        public decimal TotalPaid { get; init; }
        public decimal Outstanding { get; init; }
    }
}
