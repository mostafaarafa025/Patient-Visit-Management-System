using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientVisitManagementSystem.DomainLayer.Interfaces
{
    public interface IAnalyticsRepository
    {
        Task<List<(string TestName, int Count)>> GetTopLabTestsAsync(int top);
        Task<List<(string PatientName, int VisitCount)>> GetFrequentPatientsAsync(int minVisits);
        Task<List<(string PatientName, int VisitCount)>> GetFrequentPatientsAboveAverageAsync();
    }
}
