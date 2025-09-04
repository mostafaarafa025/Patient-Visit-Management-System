using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PatientVisitManagementSystem.DomainLayer.Entites;

namespace PatientVisitManagementSystem.DomainLayer.Interfaces
{
    public interface IBillingRepository
    {
        Task<Billing?> GetByIdAsync(int id);
        Task UpdateAsync(Billing billing);
    }
}
