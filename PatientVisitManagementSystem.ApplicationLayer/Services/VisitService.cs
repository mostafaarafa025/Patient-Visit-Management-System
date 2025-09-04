using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PatientVisitManagementSystem.ApplicationLayer.Common;
using PatientVisitManagementSystem.ApplicationLayer.DTOs.Visits;
using PatientVisitManagementSystem.ApplicationLayer.IServicesInterfaces;
using PatientVisitManagementSystem.DomainLayer.Entites;
using PatientVisitManagementSystem.DomainLayer.Entites.Constants;
using PatientVisitManagementSystem.DomainLayer.Interfaces;

namespace PatientVisitManagementSystem.ApplicationLayer.Services
{
    public class VisitService:IVisitService
    {
        private readonly IUnitOfWork unitOfWork;
        public VisitService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        public async Task<Result> AddVisitAsync(VisitCreateDto dto)
        {
            var patient = await unitOfWork.patientRepository.GetPatientWithVisitsAsync(dto.PatientId);
            if (patient == null)
                return Result.Fail("Patient not found.");

            if (dto.BillingAmount < 0)
                return Result.Fail("Billing amount cannot be negative.");

            var visit = new Visit
            {
                Type = dto.Type,
                DoctorName = dto.DoctorName,
                PatientId = dto.PatientId,
                Date = dto.Date ?? DateTime.UtcNow,
                Billing=new Billing
                {
                    Amount = dto.BillingAmount,
                    Status = BillingStatus.Unpaid,
                    CreatedAt = dto.Date ?? DateTime.UtcNow,
                },
                LabResults = dto.LabResults?.Select(lr => new LabResult
                {
                    TestName = lr.TestName,
                    ResultValue = lr.ResultValue,
                    Unit = lr.Unit,
                    Date = lr.Date ?? DateTime.UtcNow
                }).ToList() ?? new List<LabResult>()
            };

            await unitOfWork.visitRepository.AddVisitAsync(visit);
            await unitOfWork.SaveAsync();

            return Result.Ok("Visit added successfully.");
        }
    }
}
