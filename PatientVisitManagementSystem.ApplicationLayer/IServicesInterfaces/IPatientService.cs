using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PatientVisitManagementSystem.ApplicationLayer.Common;
using PatientVisitManagementSystem.ApplicationLayer.DTOs.Billing;
using PatientVisitManagementSystem.ApplicationLayer.DTOs.LabResult;
using PatientVisitManagementSystem.ApplicationLayer.DTOs.Patient;
using PatientVisitManagementSystem.DomainLayer.Common;

namespace PatientVisitManagementSystem.ApplicationLayer.IServicesInterfaces
{
    public interface IPatientService
    {
        Task<Result> AddPatientAsync(PatientCreateDto dto);
        Task<PatientReadDto?> GetPatientWithVisitsAsync(int id);
        Task<IReadOnlyList<LabResultReadDto>> GetLabResultsAsync(int patientId);
        Task<BillingSummaryDto?> GetBillingSummaryAsync(int patientId);
    }
}
