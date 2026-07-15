using EDDY.IS.EmailMarketingIntegrator.Core.DTO;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services
{
    public class ExternalCorrespondentService : IExternalCorrespondentService
    {
        private readonly ILeadService _leadService;
        private readonly IExternalIntegrationService _externalIntegrationService;
        private readonly IActiveCampaignService _activeCampaignService;
        private readonly ILoggingService _loggingService;
        private readonly IEventGridService _eventGridService;
        private readonly IInternalCorrespondentRetrievalService _internalCorrespondentRetrievalService;
        private readonly IInternalCorrespondentService _internalCorrespondentService;

        public ExternalCorrespondentService(ILeadService leadService, IExternalIntegrationService externalIntegrationService, IActiveCampaignService activeCampaignService, ILoggingService loggingService, IEventGridService eventGridService, IInternalCorrespondentRetrievalService internalCorrespondentRetrievalService, IInternalCorrespondentService internalCorrespondentService)
        {
            _leadService = leadService;
            _externalIntegrationService = externalIntegrationService;
            _activeCampaignService = activeCampaignService;
            _loggingService = loggingService;
            _eventGridService = eventGridService;
            _internalCorrespondentRetrievalService = internalCorrespondentRetrievalService;
            _internalCorrespondentService = internalCorrespondentService;
        }

        public bool CreateEMSExternalCorrespondent(EMSLeadEvent emsLeadEvent)
        {
            bool successful = false;
            if (emsLeadEvent?.Data is null)
            {
                string eventJson = JsonConvert.SerializeObject(emsLeadEvent);
                throw new ArgumentNullException(nameof(emsLeadEvent), $"Event or Event Data is null, Event: {eventJson}");
            }

            var emsLeadId = emsLeadEvent.Data.EMSLeadId;

            ExternalIntegrationLead lead = _externalIntegrationService.GetExternalIntegrationLead(emsLeadId);
            if (lead != null && lead.ExternalIntegrationId.HasValue)
            {
                int existingContactId = 0;
                if (!_activeCampaignService.IsDuplicateEmail(lead, out existingContactId))
                {
                    // Create the contact in ActiveCampaign without the custom fields
                    int externalCorrespondentId = _activeCampaignService.CreateEMSContact(lead);
                    if (externalCorrespondentId > 0)
                    {
                        successful = true;
                        // Push new event type specific to the creation of a contact for EMS leads
                        PushEMSCreatedEvent(externalCorrespondentId, lead);
                    }
                }
                else
                {
                    // Update the leadid on the correspondent to be for this lead
                    lead.ExternalCorrespondentId = existingContactId;
                    var existingCorrespondent = _internalCorrespondentRetrievalService.GetCorrespondentByExternalCorrespondentId(lead.ExternalIntegrationId.Value, existingContactId);
                    if (existingCorrespondent == null)
                    {
                        // This lead was created in ActiveCampaign so just create a new correspondent record
                        _internalCorrespondentService.CreateCorrespondent(new Correspondent()
                        {
                            ExternalIntegrationId = lead.ExternalIntegrationId.Value,
                            ExternalCorrespondentId = lead.ExternalCorrespondentId.Value,
                            LeadId = lead.LeadId
                        });
                    }
                    else
                    {
                        _internalCorrespondentService.UpdateCorrespondentLead(existingCorrespondent.CorrespondentId, lead.LeadId);
                    }

                    _activeCampaignService.UpdateEMSContact(lead);
                    successful = true;
                    PushEMSUpdatedEvent(lead);
                }
            }
            return successful;
        }

        public bool UpdateEMSExternalCorrespondent(EMSLeadEvent emsLeadEvent)
        {
            bool successful = false;
            if (emsLeadEvent?.Data is null)
            {
                string eventJson = JsonConvert.SerializeObject(emsLeadEvent);
                throw new ArgumentNullException(nameof(emsLeadEvent), $"Event or Event Data is null, Event: {eventJson}");
            }

            var emsLeadId = emsLeadEvent.Data.EMSLeadId;

            ExternalIntegrationLead lead = _externalIntegrationService.GetExternalIntegrationLead(emsLeadId);

            if (lead != null && lead.ExternalCorrespondentId.HasValue && lead.ExternalCorrespondentId > 0)
            {
                _activeCampaignService.UpdateEMSContact(lead);
                successful = true;
                PushEMSUpdatedEvent(lead);
            }
            return successful;
        }

        public bool UpsertExternalCorrespondent(LeadDeliveredUpsertEvent leadDeliveredUpsertEvent)
        {
            bool successful = false;
            if (leadDeliveredUpsertEvent?.Data is null)
            {
                string eventJson = JsonConvert.SerializeObject(leadDeliveredUpsertEvent);
                throw new ArgumentNullException(nameof(leadDeliveredUpsertEvent), $"Event or Event Data is null, Event: {eventJson}");
            }

            var isLeadId = leadDeliveredUpsertEvent.Data.ISLeadId;

            ExternalIntegrationLead lead = _externalIntegrationService.GetExternalIntegrationLeadByISLeadId(isLeadId);

            if (lead != null && lead.ExternalIntegrationId.HasValue)
            {
                int existingContactId = 0;
                if (!_activeCampaignService.IsDuplicateEmail(lead, out existingContactId))
                {
                    //create the contact in active campaign without the custom fields
                    int externalCorrespondentId = _activeCampaignService.CreateEMSContact(lead);
                    if (externalCorrespondentId > 0)
                    {
                        successful = true;
                        //push new event type specific to the creation of a contact for ems leads
                        PushEMSCreatedEvent(externalCorrespondentId, lead);
                    }
                }
                else
                {
                    //update the leadid on the correspondent to be for this lead
                    lead.ExternalCorrespondentId = existingContactId;
                    var existingCorrespondent = _internalCorrespondentRetrievalService.GetCorrespondentByExternalCorrespondentId(lead.ExternalIntegrationId.Value, existingContactId);
                    if (existingCorrespondent == null)
                    {
                        //this lead was created in active campaign so just create a new correspondent record
                        _internalCorrespondentService.CreateCorrespondent(new Correspondent() { ExternalIntegrationId = lead.ExternalIntegrationId.Value, ExternalCorrespondentId = lead.ExternalCorrespondentId.Value, LeadId = lead.LeadId });
                    }
                    else
                    {
                        _internalCorrespondentService.UpdateCorrespondentLead(existingCorrespondent.CorrespondentId, lead.LeadId);
                    }

                    _activeCampaignService.UpdateEMSContact(lead);
                    successful = true;
                    PushEMSUpdatedEvent(lead);
                }
            }
            return successful;
        }

        private void PushEMSCreatedEvent(int externalCorrespondentId, ExternalIntegrationLead lead)
        {
            var eventData = new EMSExternalCorrespondentCreatedEventData
            {
                ExternalCorrespondentId = externalCorrespondentId,
                LeadId = lead.LeadId,
                ExternalIntegrationId = lead.ExternalIntegrationId.Value
            };

            _eventGridService.PushEvent(EventGridTopics.EmailMarketingIntegratorTopic, EventGridEventTypes.EMSExternalCorrespondentCreated, eventData);
        }

        private void PushEMSUpdatedEvent(ExternalIntegrationLead lead)
        {
            var eventData = new EMSExternalCorrespondentUpdatedEventData
            {
                EMSLeadId = lead.LeadId,
                ExternalIntegrationId = lead.ExternalIntegrationId.Value,
                ActionType = ActionType.Update
            };

            _eventGridService.PushEvent(EventGridTopics.EmailMarketingIntegratorTopic, EventGridEventTypes.EMSExternalCorrespondentUpdated, eventData);
        }
    }
}
