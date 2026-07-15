using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Exceptions;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services
{
    public class LeadService : ILeadService
    {
        private readonly ILeadRepository _leadRepository;

        public LeadService(ILeadRepository leadRepository)
        {
            _leadRepository = leadRepository;
        }

        public Lead GetLeadByISLeadId(decimal isLeadId)
        {
            if (isLeadId <= 0)
                throw new ArgumentException("Invalid ISLeadId Passed.", nameof(isLeadId));

            var lead = _leadRepository.GetLeadByISLeadId(isLeadId);

            if (lead is null)
                throw new LeadNotFoundException($"ISLeadId: {isLeadId}");

            return lead;
        }

        public Lead GetLeadByEMSLeadId(long emsLeadId)
        {
            if (emsLeadId <= 0)
                throw new ArgumentException("Invalid EMSLeadId Passed.", nameof(emsLeadId));

            var lead = _leadRepository.GetLeadByEMSLeadId(emsLeadId);

            if (lead is null)
                throw new LeadNotFoundException($"EMSLeadId: {emsLeadId}");

            return lead;
        }

        public Correspondent GetLeadCorrespondentByInstitutionEmail(int institutionId, string email)
        {
            var correspondent = _leadRepository.GetLeadCorrespondentByInstitutionEmail(institutionId, email);

            return correspondent;
        }
    }
}
