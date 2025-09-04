using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PatientVisitManagementSystem.DomainLayer.Interfaces;
using PatientVisitManagementSystem.InfraStructureLayer.Data.Context;

namespace PatientVisitManagementSystem.InfraStructureLayer.Data.InterfacesImplementation
{
    public class AnalyticsRepository : IAnalyticsRepository
    {
        private readonly PatientVisitDbContext context;

        public AnalyticsRepository(PatientVisitDbContext context)
        {
            this.context = context;
        }
        public async Task<List<(string TestName, int Count)>> GetTopLabTestsAsync(int top)
        {
            var rows = await context.LabResults
                .AsNoTracking()
                .Where(lr => !string.IsNullOrWhiteSpace(lr.TestName))
                .GroupBy(lr => lr.TestName.Trim())
                .Select(g => new { TestName = g.Key, Count = g.Count() })   
                .OrderByDescending(x => x.Count)
                .ThenBy(x => x.TestName)
                .Take(top)
                .ToListAsync();                                            
            return rows.Select(x => (x.TestName, x.Count)).ToList();  
        }

        public async Task<List<(string PatientName, int VisitCount)>> GetFrequentPatientsAsync(int minVisits)
        {
            var oneYearAgo = DateTime.UtcNow.AddYears(-1);

            var data = await context.Visits
                .AsNoTracking()
                .Where(v => v.Date >= oneYearAgo)
                .GroupBy(v => v.Patient.Name)
                .Select(g => new { PatientName = g.Key, VisitCount = g.Count() })
                .Where(x => x.VisitCount > minVisits)    
                .OrderByDescending(x => x.VisitCount)
                .ToListAsync();

            return data.Select(x => (x.PatientName, x.VisitCount)).ToList();
        }

        public async Task<List<(string PatientName, int VisitCount)>> GetFrequentPatientsAboveAverageAsync()
        {
            var oneYearAgo = DateTime.UtcNow.AddYears(-1);
            var patientVisits = await context.Visits
                .AsNoTracking()
                .Where(v => v.Date >= oneYearAgo)
                .GroupBy(v => v.Patient.Name)
                .Select(g => new { PatientName = g.Key, VisitCount = g.Count() })
                .ToListAsync();

            if (!patientVisits.Any())
                return new List<(string, int)>();

            var average = patientVisits.Average(x => x.VisitCount);

            return patientVisits
                .Where(x => x.VisitCount > average)
                .OrderByDescending(x => x.VisitCount)
                .Select(x => (x.PatientName, x.VisitCount))
                .ToList();
        }
    }
}

