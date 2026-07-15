using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services
{
    public class InternalCorrespondentService : IInternalCorrespondentService
    {
        private readonly ICorrespondentRepository _correspondentRepository;
        private readonly ILoggingService _loggingService;
        private readonly IEventGridService _eventGridService;

        public InternalCorrespondentService(ICorrespondentRepository correspondentRepository, ILoggingService loggingService, IEventGridService eventGridService)
        {
            _correspondentRepository = correspondentRepository;
            _loggingService = loggingService;
            _eventGridService = eventGridService;
        }

        public bool UpdateCorrespondentLead(int correspondentId, long newLeadId)
        {
            bool successful = false;

            _correspondentRepository.UpdateCorrespondentLead(correspondentId, newLeadId);
            successful = true;

            return successful;
        }

        public int CreateCorrespondent(Correspondent c)
        {
            int contactId = _correspondentRepository.CreateCorrespondent(c);

            return contactId;
        }

    }
}
