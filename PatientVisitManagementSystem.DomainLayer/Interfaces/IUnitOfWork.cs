using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientVisitManagementSystem.DomainLayer.Interfaces
{
    public interface IUnitOfWork
    {
         IPatientRepository patientRepository { get; }
         IVisitRepository visitRepository { get; }
         IBillingRepository billingRepository { get; }
        IAnalyticsRepository analyticsRepository { get; }
          
        Task<bool> SaveAsync();
    }
}
