using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PatientVisitManagementSystem.ApplicationLayer.Common;
using PatientVisitManagementSystem.ApplicationLayer.DTOs;
using PatientVisitManagementSystem.ApplicationLayer.DTOs.Billing;
using PatientVisitManagementSystem.ApplicationLayer.DTOs.LabResult;
using PatientVisitManagementSystem.ApplicationLayer.DTOs.Patient;
using PatientVisitManagementSystem.ApplicationLayer.IServicesInterfaces;
using PatientVisitManagementSystem.DomainLayer.Common;
using PatientVisitManagementSystem.DomainLayer.Entites;
using PatientVisitManagementSystem.DomainLayer.Interfaces;

namespace PatientVisitManagementSystem.ApplicationLayer.Services
{
    public class PatientService:IPatientService
    {
        private readonly IUnitOfWork unitOfWork;
        public PatientService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        public async Task<Result> AddPatientAsync(PatientCreateDto dto)
        {
            var normalizedInsurance = string.IsNullOrWhiteSpace(dto.InsuranceNo)
                    ? null
                    : dto.InsuranceNo.Trim();
            if (!string.IsNullOrEmpty(normalizedInsurance))
            {
                var existing = await unitOfWork.patientRepository
                    .GetPatientbyInsuranceNo(normalizedInsurance);
                if (existing != null)
                    return Result.Fail($"Patient with insurance number '{normalizedInsurance}' already exists.");
            }
            if (dto.DateOfBirth > DateOnly.FromDateTime(DateTime.Now))
                return Result.Fail("Date of birth cannot be in the future.");

            var entity = new Patient
            {
                Name = dto.Name,
                Gender = dto.Gender,
                DateOfBirth = dto.DateOfBirth,
                InsuranceNo = normalizedInsurance,
            };
            await unitOfWork.patientRepository.AddPatientAsync(entity);
            await unitOfWork.SaveAsync();
            return Result.Ok("patient added Successfully");
        }

        public async Task<IReadOnlyList<LabResultReadDto>> GetLabResultsAsync(int patientId)
        {
            var patient = await unitOfWork.patientRepository.GetPatientWithIDAsync(patientId);
            if (patient == null)
                return null; 

            var results = await unitOfWork.patientRepository.GetLabResultsByPatientIdAsync(patientId);
            return results.Select(lr => new LabResultReadDto
            {
                Id = lr.Id,
                VisitId = lr.visitId,
                TestName = lr.TestName,
                ResultValue = lr.ResultValue,
                Unit = lr.Unit,
                Date = lr.Date
            }).ToList();
        }
        public async Task<PatientReadDto?> GetPatientWithVisitsAsync(int id)
        {
            var patient = await unitOfWork.patientRepository.GetPatientWithVisitsAsync(id);

            if (patient == null) return null;

            return new PatientReadDto
            {
                Id = patient.Id,
                Name = patient.Name,
                Gender = patient.Gender.ToString(),
                DateOfBirth = patient.DateOfBirth,
                InsuranceNo = patient.InsuranceNo,
                Visits = patient.Visits.Select(v => new VisitReadDto
                {
                    Id = v.Id,
                    Type = v.Type,
                    DoctorName = v.DoctorName,
                    Date = v.Date
                }).ToList()
            }; 
         
        }

        public async Task<BillingSummaryDto?> GetBillingSummaryAsync(int patientId)
        {
            var patient = await unitOfWork.patientRepository.GetPatientWithIDAsync(patientId);
            if (patient == null) return null;

            var (totalBilled, totalPaid, outstanding) =
                await unitOfWork.patientRepository.GetBillingSummary(patientId);

            return new BillingSummaryDto
            {
                TotalBilled = totalBilled,
                TotalPaid = totalPaid,
                Outstanding = outstanding
            };
        }
    }
}
