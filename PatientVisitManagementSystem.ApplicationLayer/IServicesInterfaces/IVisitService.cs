using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PatientVisitManagementSystem.ApplicationLayer.Common;
using PatientVisitManagementSystem.ApplicationLayer.DTOs.Visits;

namespace PatientVisitManagementSystem.ApplicationLayer.IServicesInterfaces
{
    public interface IVisitService
    {
         Task<Result> AddVisitAsync(VisitCreateDto dto);
    }
}
