using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PatientVisitManagementSystem.ApplicationLayer.Common;

namespace PatientVisitManagementSystem.ApplicationLayer.IServicesInterfaces
{
    public interface IBillingService
    {
        Task<Result> MarkAsPaidAsync(int billingId);
    }
}
