using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PatientVisitManagementSystem.ApplicationLayer.Common;
using PatientVisitManagementSystem.ApplicationLayer.IServicesInterfaces;
using PatientVisitManagementSystem.DomainLayer.Entites.Constants;
using PatientVisitManagementSystem.DomainLayer.Interfaces;

namespace PatientVisitManagementSystem.ApplicationLayer.Services
{
    public class BillingService:IBillingService
    {
        private readonly IUnitOfWork unitOfWork;
        public BillingService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<Result> MarkAsPaidAsync(int billingId)
        {
            var billing = await unitOfWork.billingRepository.GetByIdAsync(billingId);
            if (billing == null)
                return Result.Fail($"Billing with id {billingId} not found.");

            if (billing.Status == BillingStatus.Paid)
                return Result.Ok("Billing is already marked as paid."); 

            billing.Status = BillingStatus.Paid;

            await unitOfWork.billingRepository.UpdateAsync(billing);
            await unitOfWork.SaveAsync();

            return Result.Ok("Billing marked as paid successfully.");
        }
    }
}
