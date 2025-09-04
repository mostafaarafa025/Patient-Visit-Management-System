using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PatientVisitManagementSystem.ApplicationLayer.DTOs.Analytics;

namespace PatientVisitManagementSystem.ApplicationLayer.IServicesInterfaces
{
    public interface IAnalyticService
    {
        Task<List<LabTestAnalyticsDto>> GetTopTestsAsync(int top);
        Task<List<FrequentPatientDto>> GetFrequentPatientsAsync(int minVisits);
        Task<List<FrequentPatientDto>> GetFrequentPatientsAboveAverageAsync();
    }
}
