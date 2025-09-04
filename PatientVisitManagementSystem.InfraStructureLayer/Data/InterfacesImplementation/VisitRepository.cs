using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PatientVisitManagementSystem.DomainLayer.Entites;
using PatientVisitManagementSystem.DomainLayer.Interfaces;
using PatientVisitManagementSystem.InfraStructureLayer.Data.Context;

namespace PatientVisitManagementSystem.InfraStructureLayer.Data.InterfacesImplementation
{
    public class VisitRepository : IVisitRepository
    {
        private readonly PatientVisitDbContext context;
        public VisitRepository(PatientVisitDbContext _context)
        {
            this.context = _context;
        }
        public async Task AddVisitAsync(Visit visit)
        {
            await context.Visits.AddAsync(visit);
        }
    }
}
