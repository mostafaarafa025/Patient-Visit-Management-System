using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PatientVisitManagementSystem.DomainLayer.Entites;

namespace PatientVisitManagementSystem.DomainLayer.Interfaces
{
    public interface IVisitRepository
    {
        Task AddVisitAsync(Visit visit);
    }
}
