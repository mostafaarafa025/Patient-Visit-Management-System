using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PatientVisitManagementSystem.DomainLayer.Entites;

namespace PatientVisitManagementSystem.DomainLayer.Interfaces
{
    public interface IPatientRepository
    {
        Task AddPatientAsync(Patient patient);
        Task<Patient?> GetPatientWithVisitsAsync(int id);
        Task<Patient?> GetPatientWithIDAsync(int id);
        Task<Patient?> GetPatientbyInsuranceNo(string insur);
        Task<List<LabResult>> GetLabResultsByPatientIdAsync(int patientId);
   Task<(decimal totalBilled, decimal totalPaid, decimal outstanding)> GetBillingSummary(int patientId);
    }
}
