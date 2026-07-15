using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Exceptions;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services
{
    public class InternalCorrespondentRetrievalService : IInternalCorrespondentRetrievalService
    {
        private readonly ICorrespondentRepository _correspondentRepository;
        private readonly ILoggingService _loggingService;

        public InternalCorrespondentRetrievalService(ICorrespondentRepository correspondentRepository, ILoggingService loggingService)
        {
            _correspondentRepository = correspondentRepository;
            _loggingService = loggingService;
        }

        public Correspondent GetCorrespondent(int correspondentId)
        {
            Correspondent correspondent = _correspondentRepository.GetCorrespondent(correspondentId);

            if (correspondent is null)
                throw new CorrespondentNotFoundException($"Correspondent Not Found, CorrespondentId: {correspondentId}");

            return correspondent;
        }

        public Correspondent GetCorrespondentByEMSLeadId(long emsLeadId)
        {
            Correspondent correspondent = _correspondentRepository.GetCorrespondentByEMSLeadId(emsLeadId);

            return correspondent;

        }

        public Correspondent GetCorrespondentByExternalCorrespondentId(int externalIntegrationId, int externalcorrespondentId)
        {
            Correspondent correspondent = _correspondentRepository.GetCorrespondentByExternalCorrespondentId(externalIntegrationId, externalcorrespondentId);

            return correspondent;
        }

    }
}
