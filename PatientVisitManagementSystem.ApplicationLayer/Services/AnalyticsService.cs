using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PatientVisitManagementSystem.ApplicationLayer.DTOs.Analytics;
using PatientVisitManagementSystem.ApplicationLayer.IServicesInterfaces;
using PatientVisitManagementSystem.DomainLayer.Interfaces;

namespace PatientVisitManagementSystem.ApplicationLayer.Services
{
    public class AnalyticsService:IAnalyticService
    {
        private readonly IUnitOfWork unitOfWork;
        public AnalyticsService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        public async Task<List<LabTestAnalyticsDto>> GetTopTestsAsync(int top)
        {
            var results=await unitOfWork.analyticsRepository.GetTopLabTestsAsync(top);
            return results.Select(r => new LabTestAnalyticsDto
            {
                TestName = r.TestName,
                Count = r.Count
            }).ToList();
        }
        public async Task<List<FrequentPatientDto>> GetFrequentPatientsAsync(int minVisits)
        {
            var results = await unitOfWork.analyticsRepository.GetFrequentPatientsAsync(minVisits);

            return results.Select(r => new FrequentPatientDto
            {
                PatientName = r.PatientName,
                VisitCount = r.VisitCount
            }).ToList();
        }

        public async Task<List<FrequentPatientDto>> GetFrequentPatientsAboveAverageAsync()
        {
            var results = await unitOfWork.analyticsRepository.GetFrequentPatientsAboveAverageAsync();

            return results.Select(r => new FrequentPatientDto
            {
                PatientName = r.PatientName,
                VisitCount = r.VisitCount
            }).ToList();
        }
    }
}
