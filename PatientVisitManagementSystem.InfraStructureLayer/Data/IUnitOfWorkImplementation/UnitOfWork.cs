using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PatientVisitManagementSystem.DomainLayer.Interfaces;
using PatientVisitManagementSystem.InfraStructureLayer.Data.Context;
using PatientVisitManagementSystem.InfraStructureLayer.Data.InterfacesImplementation;

namespace PatientVisitManagementSystem.InfraStructureLayer.Data.IUnitOfWorkImplementation
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly PatientVisitDbContext context;
        private IBillingRepository _billingRepository;
        private IPatientRepository _patientRepository;
        private IAnalyticsRepository _analyticsRepository;
        private IVisitRepository _visitRepository;
        public UnitOfWork(PatientVisitDbContext context) 
        {
            this.context = context;
        }
    public IPatientRepository patientRepository
        {
            get 
            { 
            if(_patientRepository==null)
                    _patientRepository=new PatientRepository(context);
            return _patientRepository;
            }
        }
        public IAnalyticsRepository analyticsRepository
        {
            get
            {
                if (_analyticsRepository == null)
                    _analyticsRepository = new AnalyticsRepository(context);
                return _analyticsRepository;
            }
        }
        public IVisitRepository visitRepository
        {
            get
            {
                if (_visitRepository == null)
                    _visitRepository = new VisitRepository(context);
                return _visitRepository;
            }
        }

        public IBillingRepository billingRepository
        {
            get
            {
                if (_billingRepository == null)
                    _billingRepository = new BillingRepository(context);
                return _billingRepository;
            }
        }
        public async Task<bool> SaveAsync()
        {
            return await context.SaveChangesAsync() > 0;
        }
    }
}
