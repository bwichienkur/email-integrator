using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using EDDY.IS.EmailMarketingIntegrator.Data.Context;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using EDDY.IS.EmailMarketingIntegrator.Data.Mappers;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Repositories
{
    public class ActiveCampaignExternalIntegrationRepository : IExternalIntegrationRepository
    {
        private readonly EMSContext _emsContext;

        public ActiveCampaignExternalIntegrationRepository(EMSContext emsContext)
        {
            _emsContext = emsContext;
        }

        public IExternalIntegration GetExternalIntegrationByInstitutionId(int institutionId)
        {
            var query = (from ei in _emsContext.ExternalIntegration
                         join ad in _emsContext.ActiveCampaignIntegrationDetail on ei.ExternalIntegrationId equals ad.ExternalIntegrationId
                         where ei.InstitutionId == institutionId && ei.IsEnabled
                         select new
                         {
                             ExternalIntegration = ei,
                             ActiveCampaignIntegrationDetail = ad   
                         }).FirstOrDefault();

            var mapper = new ActiveCampaignExternalIntegrationMapper();

            return mapper.Map(query.ExternalIntegration, query.ActiveCampaignIntegrationDetail);
        }

        public IExternalIntegration GetExternalIntegrationById(int externalIntegrationId)
        {
            var query = (from ei in _emsContext.ExternalIntegration
                         join ad in _emsContext.ActiveCampaignIntegrationDetail on ei.ExternalIntegrationId equals ad.ExternalIntegrationId
                         where ei.ExternalIntegrationId == externalIntegrationId && ei.IsEnabled
                         select new
                         {
                             ExternalIntegration = ei,
                             ActiveCampaignIntegrationDetail = ad
                         }).FirstOrDefault();

            var mapper = new ActiveCampaignExternalIntegrationMapper();

            return mapper.Map(query.ExternalIntegration, query.ActiveCampaignIntegrationDetail);
        }

        public ExternalIntegrationLead GetExternalIntegrationLead(long emsLeadId)
        {
            ExternalIntegrationLead result = null;
            
            VW_ExternalIntegrationLead dbResult = _emsContext.VW_ExternalIntegrationLeads.FirstOrDefault(l => l.LeadId == emsLeadId);

            if (dbResult != null)
            {
                result = new ExternalIntegrationLead()
                {
                    LeadId = dbResult.LeadId,
                    ExternalIntegrationId = dbResult.ExternalIntegrationId,
                    CorrespondentId = dbResult.CorrespondentId,
                    ExternalCorrespondentId = dbResult.ExternalCorrespondentId,
                    Email = dbResult.Email,
                    Phone1 = dbResult.Phone1,
                    FirstName = dbResult.FirstName,
                    LastName = dbResult.LastName,
                    CreateSPName = dbResult.CreateSPName,
                    UpdateSPName = dbResult.UpdateSPName,
                    InstitutionId = dbResult.InstitutionId
                };
            }

            return result;
        }

        public ExternalIntegrationLead GetExternalIntegrationLeadByISLeadId(decimal isLeadId)
        {
            ExternalIntegrationLead result = null;

            VW_ExternalIntegrationLead dbResult = _emsContext.VW_ExternalIntegrationLeads.FirstOrDefault(l => l.ISLeadId == isLeadId);

            if (dbResult != null)
            {
                result = new ExternalIntegrationLead()
                {
                    LeadId = dbResult.LeadId,
                    ExternalIntegrationId = dbResult.ExternalIntegrationId,
                    CorrespondentId = dbResult.CorrespondentId,
                    ExternalCorrespondentId = dbResult.ExternalCorrespondentId,
                    Email = dbResult.Email,
                    Phone1 = dbResult.Phone1,
                    FirstName = dbResult.FirstName,
                    LastName = dbResult.LastName,
                    CreateSPName = dbResult.CreateSPName,
                    UpdateSPName = dbResult.UpdateSPName,
                    InstitutionId = dbResult.InstitutionId,
                    ISLeadId = dbResult.ISLeadId
                };
            }

            return result;
        }

    }
}
