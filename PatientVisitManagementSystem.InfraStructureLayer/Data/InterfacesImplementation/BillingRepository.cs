using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PatientVisitManagementSystem.DomainLayer.Entites;
using PatientVisitManagementSystem.DomainLayer.Interfaces;
using PatientVisitManagementSystem.InfraStructureLayer.Data.Context;

namespace PatientVisitManagementSystem.InfraStructureLayer.Data.InterfacesImplementation
{
    public class BillingRepository : IBillingRepository
    {
        private readonly PatientVisitDbContext context;

        public BillingRepository(PatientVisitDbContext context)
        {
            this.context = context;
        }
       
        public async Task<Billing?> GetByIdAsync(int id)
        {
            return await context.Billings.FirstOrDefaultAsync(b=>b.Id == id);
        }

        public async Task UpdateAsync(Billing billing)
        {
           context.Billings.Update(billing);
        }
    }
}
