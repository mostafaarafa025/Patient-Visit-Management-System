using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PatientVisitManagementSystem.DomainLayer.Entites;
using PatientVisitManagementSystem.DomainLayer.Entites.Constants;
using PatientVisitManagementSystem.DomainLayer.Interfaces;
using PatientVisitManagementSystem.InfraStructureLayer.Data.Context;

namespace PatientVisitManagementSystem.InfraStructureLayer.Data.InterfacesImplementation
{
    public class PatientRepository : IPatientRepository
    {
        private readonly PatientVisitDbContext context;

        public PatientRepository(PatientVisitDbContext context)
        {
            this.context = context;
        }

        public async Task AddPatientAsync(Patient patient)
        {
            await context.Patients.AddAsync(patient);
        }

        public async Task<List<LabResult>> GetLabResultsByPatientIdAsync(int patientId)
        {
            return await context.LabResults.AsNoTracking().Where(lr=>lr.Visit.PatientId == patientId)
                .OrderByDescending(lr=>lr.Date)
                .ToListAsync();
        }

        public async Task<Patient?> GetPatientbyInsuranceNo(string insur)
        {
            return await context.Patients.FirstOrDefaultAsync(p=>p.InsuranceNo == insur);
        }

        public async Task<Patient?> GetPatientWithIDAsync(int id)
        {
            return await context.Patients.FirstOrDefaultAsync(p=>p.Id==id);
        }

        public async Task<Patient?> GetPatientWithVisitsAsync(int id)
        {
            return await context.Patients
                .Include(p => p.Visits).AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<(decimal totalBilled, decimal totalPaid, decimal outstanding)>GetBillingSummary(int patientId)
        {
            var query = context.Billings
                .AsNoTracking()
                .Where(b => b.Visit.PatientId == patientId);

            var totalBilled = await query.SumAsync(b => (decimal?)b.Amount) ?? 0m;
            var totalPaid = await query.Where(b => b.Status == BillingStatus.Paid)
                                         .SumAsync(b => (decimal?)b.Amount) ?? 0m;
            var outstanding = totalBilled - totalPaid;

            return (totalBilled, totalPaid, outstanding);
        }
    }
}
