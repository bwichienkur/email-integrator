using EDDY.IS.EmailMarketingIntegrator.Core.DTO;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.Requests;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.Responses;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using EDDY.IS.EmailMarketingIntegrator.Core.Exceptions;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Factories;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Mappers;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Serialization;
using System.Linq;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services
{
    public class ActiveCampaignService : IActiveCampaignService
    {
        private readonly IExternalIntegrationService _externalIntegrationService;
        private readonly IExternalWebServiceRepository _externalWebServiceRepository;
        private readonly IConfigurationService _configurationService;
        private readonly ILoggingService _loggingService;
        private readonly ICustomFieldValuesMapperFactory _customFieldsValuesMapperFactory;
        private readonly IActiveCampaignInstitututionCustomFieldsRepository _activeCampaignInstitututionCustomFieldsRepository;

        public ActiveCampaignService(IExternalIntegrationService externalIntegrationService, IExternalWebServiceRepository externalWebServiceRepository, IConfigurationService configurationService, ILoggingService loggingService, ICustomFieldValuesMapperFactory customFieldsValuesMapperFactory, IActiveCampaignInstitututionCustomFieldsRepository activeCampaignInstitututionCustomFieldsRepository)
        {
            _externalIntegrationService = externalIntegrationService;
            _externalWebServiceRepository = externalWebServiceRepository;
            _configurationService = configurationService;
            _loggingService = loggingService;
            _customFieldsValuesMapperFactory = customFieldsValuesMapperFactory;
            _activeCampaignInstitututionCustomFieldsRepository = activeCampaignInstitututionCustomFieldsRepository;
        }

        public int CreateContact(Lead lead, out bool subscribeExistingEmail)
        {
            int contactId = 0;
            subscribeExistingEmail = false;

            if (lead is null)
                throw new ArgumentNullException(nameof(lead));

            ActiveCampaignExternalIntegration externalIntegration = (ActiveCampaignExternalIntegration)_externalIntegrationService.GetExternalIntegrationByInstitutionId(lead.InstitutionId);
            ActiveCampaignCreateContactRequest createContactRequest = BuildActiveCampaignCreateContactRequest(lead);
            ExternalWebServiceRequest webServiceRequest = BuildExternalWebServiceRequest(createContactRequest, externalIntegration, "contacts");
            ExternalWebServiceResponse webServiceResponse = PostToActiveCampaign(webServiceRequest);

            if (webServiceResponse.IsSuccessStatusCode)
            {
                var createContactResponse = JsonConvert.DeserializeObject<ActiveCampaignCreateContactResponse>(webServiceResponse.Content);
                contactId = createContactResponse.Contact.Id;
                LogSuccessMessage(nameof(CreateContact), webServiceRequest, webServiceResponse);
            }
            else
            {
                //in the event that we fail to create the contact because it already exists, we still want to subscribe the existing lead to the list
                if (webServiceResponse.Content != null 
                    && webServiceResponse.Content.Contains("duplicate")
                    && lead.InstitutionId == 149)
                {
                    subscribeExistingEmail = true;
                }

                ProcessFailedResponse(nameof(CreateContact), webServiceResponse);
            }

            return contactId;
        }

        public int UpdateContact(Lead lead, string correspondentId)
        {
            int contactId = 0;

            if (lead is null)
                throw new ArgumentNullException(nameof(lead));

            ActiveCampaignExternalIntegration externalIntegration = (ActiveCampaignExternalIntegration)_externalIntegrationService.GetExternalIntegrationByInstitutionId(lead.InstitutionId);
            ActiveCampaignUpdateContactRequest updateContactRequest = BuildActiveCampaignUpdateContactRequest(lead);
            ExternalWebServiceRequest webServiceRequest = BuildExternalWebServiceRequest(updateContactRequest, externalIntegration, string.Format($"contacts/{correspondentId}"));
            ExternalWebServiceResponse webServiceResponse = PutToActiveCampaign(webServiceRequest);

            if (webServiceResponse.IsSuccessStatusCode)
            {
                var updateContactResponse = JsonConvert.DeserializeObject<ActiveCampaignCreateContactResponse>(webServiceResponse.Content);
                contactId = updateContactResponse.Contact.Id;
                LogSuccessMessage(nameof(CreateContact), webServiceRequest, webServiceResponse);
            }
            else
            {
                ProcessFailedResponse(nameof(CreateContact), webServiceResponse);
            }

            return contactId;
        }

        public int CreateEMSContact(ExternalIntegrationLead lead)
        {
            ActiveCampaignExternalIntegration externalIntegration = null;
            int contactId = 0;

            if (lead is null)
                throw new ArgumentNullException(nameof(lead));

            if(lead.ExternalIntegrationId.HasValue)
                externalIntegration = (ActiveCampaignExternalIntegration)_externalIntegrationService.GetExternalIntegrationById(lead.ExternalIntegrationId.Value);
            else
                externalIntegration = (ActiveCampaignExternalIntegration)_externalIntegrationService.GetExternalIntegrationByInstitutionId(lead.InstitutionId);

            ActiveCampaignContactRequest createContactRequest = BuildActiveCampaignContactRequest(lead);
            ExternalWebServiceRequest webServiceRequest = BuildExternalWebServiceRequest(createContactRequest, externalIntegration, "contacts");
            ExternalWebServiceResponse webServiceResponse = PostToActiveCampaign(webServiceRequest);

            if (webServiceResponse.IsSuccessStatusCode)
            {
                var createContactResponse = JsonConvert.DeserializeObject<ActiveCampaignCreateContactResponse>(webServiceResponse.Content);
                contactId = createContactResponse.Contact.Id;
                LogSuccessMessage(nameof(CreateEMSContact), webServiceRequest, webServiceResponse);
            }
            else
            {
                ProcessFailedResponse(nameof(CreateEMSContact), webServiceResponse);
            }

            return contactId;
        }

        public int UpdateEMSContact(ExternalIntegrationLead lead) 
        {
            ActiveCampaignExternalIntegration externalIntegration = null;
            int contactId = lead.ExternalCorrespondentId.Value;

            if (lead is null)
                throw new ArgumentNullException(nameof(lead));
            if(lead.ExternalIntegrationId.HasValue)
                externalIntegration = (ActiveCampaignExternalIntegration)_externalIntegrationService.GetExternalIntegrationById(lead.ExternalIntegrationId.Value);
            else
                externalIntegration = (ActiveCampaignExternalIntegration)_externalIntegrationService.GetExternalIntegrationByInstitutionId(lead.InstitutionId);

            ActiveCampaignContactRequest updateContactRequest = BuildActiveCampaignContactRequest(lead);
            ExternalWebServiceRequest webServiceRequest = BuildExternalWebServiceRequest(updateContactRequest, externalIntegration, string.Format($"contacts/{lead.ExternalCorrespondentId.Value.ToString()}"));
            ExternalWebServiceResponse webServiceResponse = PutToActiveCampaign(webServiceRequest);

            if (webServiceResponse.IsSuccessStatusCode)
            {
                var updateContactResponse = JsonConvert.DeserializeObject<ActiveCampaignCreateContactResponse>(webServiceResponse.Content);
                LogSuccessMessage(nameof(UpdateEMSContact), webServiceRequest, webServiceResponse);
            }
            else
            {
                ProcessFailedResponse(nameof(UpdateEMSContact), webServiceResponse);
            }

            return contactId;
        }

        public bool IsDuplicateEmail(ExternalIntegrationLead lead, out int contactId)
        {
            bool result = false;
            ActiveCampaignExternalIntegration externalIntegration = null;
            contactId = 0;

            if(lead.ExternalIntegrationId.HasValue)
                externalIntegration = (ActiveCampaignExternalIntegration)_externalIntegrationService.GetExternalIntegrationById(lead.ExternalIntegrationId.Value);
            else
                externalIntegration = (ActiveCampaignExternalIntegration)_externalIntegrationService.GetExternalIntegrationByInstitutionId(lead.InstitutionId);

            string endpoint = string.Format($"contacts?email={lead.Email}");
            ExternalWebServiceRequest webServiceRequest = BuildExternalWebServiceRequest(null, externalIntegration, endpoint);
            ExternalWebServiceResponse webServiceResponse = GetFromActiveCampaign(webServiceRequest);

            if (webServiceResponse.IsSuccessStatusCode)
            {
                ActiveCampaignDuplicateEmailResponse duplicateEmailResponse = JsonConvert.DeserializeObject<ActiveCampaignDuplicateEmailResponse>(webServiceResponse.Content);

                if (duplicateEmailResponse != null && duplicateEmailResponse.contacts.Length > 0)
                {
                    result = true;
                    contactId = duplicateEmailResponse.contacts.First().Id;
                    //log that this is a duplicate
                    LogSuccessMessage(nameof(IsDuplicateEmail), webServiceRequest, new ExternalWebServiceResponse() { StatusCode = 200, Content = string.Format($"Contact already exist for email - {lead.Email}. LeadId - {lead.LeadId} failed to create contact in Active Campaign") });
                }
                   
            }

            return result;
        }



        private ActiveCampaignCreateContactRequest BuildActiveCampaignCreateContactRequest(Lead lead)
        {
            return new ActiveCampaignCreateContactRequest
            {
                Contact = new ActiveCampaignContact
                {
                    FirstName = lead.FirstName,
                    LastName = lead.LastName,
                    Email = lead.Email,
                    Phone = lead.Phone1
                }
            };
        }

        private ActiveCampaignContactRequest BuildActiveCampaignContactRequest(ExternalIntegrationLead lead)
        {
            return new ActiveCampaignContactRequest
            {
                Contact = new ActiveCampaignContact
                {
                    FirstName = lead.FirstName,
                    LastName = lead.LastName,
                    Email = lead.Email,
                    Phone = lead.Phone1
                }
            };
        }


        private ActiveCampaignUpdateContactRequest BuildActiveCampaignUpdateContactRequest(Lead lead)
        {
            return new ActiveCampaignUpdateContactRequest
            {
                Contact = new ActiveCampaignContact
                {
                    FirstName = lead.FirstName,
                    LastName = lead.LastName,
                    Email = lead.Email,
                    Phone = lead.Phone1
                }
            };
        }

        private ActiveCampaignContactWithCustomFieldsRequest BuildActiveCampaignContactWithCustomFieldRequest(ExternalIntegrationLead lead, List<ActiveCampaignCustomFieldValue> customFieldValues)
        {
            return new ActiveCampaignContactWithCustomFieldsRequest() {
                 Contact = new ActiveCampaignContactWithCustomFields
                    {
                        FirstName = lead.FirstName,
                        LastName = lead.LastName,
                        Email = lead.Email,
                        Phone = lead.Phone1,
                        FieldValues = customFieldValues
                    }
                };
        }



        public bool AddContactToList(int externalIntegrationId, int externalCorrespondentId, int listId)
        {
            if (externalIntegrationId <= 0 || externalCorrespondentId <= 0 || listId <= 0)
                throw new ArgumentException($"Invalid Parameter Passed, Parameters: {nameof(externalIntegrationId)} = {externalIntegrationId}, {nameof(externalCorrespondentId)} = {externalCorrespondentId}, {nameof(listId)} = {listId}");

            ActiveCampaignExternalIntegration externalIntegration = (ActiveCampaignExternalIntegration)_externalIntegrationService.GetExternalIntegrationById(externalIntegrationId);
            ActiveCampaignAddContactToListRequest addContactToListRequest = BuildActiveCampaignAddContactToListRequest(externalCorrespondentId, listId);
            ExternalWebServiceRequest webServiceRequest = BuildExternalWebServiceRequest(addContactToListRequest, externalIntegration, "contactLists");
            ExternalWebServiceResponse webServiceResponse = PostToActiveCampaign(webServiceRequest);

            bool successful = false;
            if (webServiceResponse.IsSuccessStatusCode)
            {
                successful = true;
                LogSuccessMessage(nameof(AddContactToList), webServiceRequest, webServiceResponse);
            }
            else
            {
                ProcessFailedResponse(nameof(AddContactToList), webServiceResponse);
            }

            return successful;
        }

        public bool RemoveContactFromList(int externalIntegrationId, int externalCorrespondentId, IEnumerable<ExternalIntegrationList> lists)
        {
            bool successful = false;
            if (externalIntegrationId <= 0 || externalCorrespondentId <= 0 || lists.Count() <= 0)
                throw new ArgumentException($"Invalid Parameter Passed, Parameters: {nameof(externalIntegrationId)} = {externalIntegrationId}, {nameof(externalCorrespondentId)} = {externalCorrespondentId}, Lists = {string.Join(", ", lists)}");

            ActiveCampaignExternalIntegration externalIntegration = (ActiveCampaignExternalIntegration)_externalIntegrationService.GetExternalIntegrationById(externalIntegrationId);
            ActiveCampaignRemoveContactFromListRequest addContactToListRequest = null;
            ExternalWebServiceRequest webServiceRequest = null;
            ExternalWebServiceResponse webServiceResponse = null;
            
            foreach (var list in lists)
            {
                addContactToListRequest = BuildActiveCampaignRemoveContactFromListRequest(externalCorrespondentId, list.ExternalListId);
                webServiceRequest = BuildExternalWebServiceRequest(addContactToListRequest, externalIntegration, "contactLists");
                webServiceResponse = PostToActiveCampaign(webServiceRequest);

                if (webServiceResponse.IsSuccessStatusCode)
                {
                    successful = true;
                    LogSuccessMessage(nameof(RemoveContactFromList), webServiceRequest, webServiceResponse);
                }
                else
                {
                    ProcessFailedResponse(nameof(RemoveContactFromList), webServiceResponse);
                }
            }

            return successful;
        }

        private ActiveCampaignAddContactToListRequest BuildActiveCampaignAddContactToListRequest(int contactId, int listId)
        {
            return new ActiveCampaignAddContactToListRequest
            {
                ContactList = new ActiveCampaignContactList
                {
                    Contact = contactId,
                    List = listId,
                    Status = 1 // Subscribed status
                }
            };
        }

        private ActiveCampaignRemoveContactFromListRequest BuildActiveCampaignRemoveContactFromListRequest(int contactId, int listId)
        {
            return new ActiveCampaignRemoveContactFromListRequest
            {
                ContactList = new ActiveCampaignContactList
                {
                    Contact = contactId,
                    List = listId,
                    Status = 2 // Unsubscribed status
                }
            };
        }


        public IEnumerable<ActiveCampaignCustomFieldValue> GetCustomFieldValues(Correspondent correspondent)
        {
            if (correspondent is null)
                throw new ArgumentNullException(nameof(correspondent));

            ActiveCampaignExternalIntegration externalIntegration = (ActiveCampaignExternalIntegration)_externalIntegrationService.GetExternalIntegrationById(correspondent.ExternalIntegrationId);
            ExternalWebServiceRequest webServiceRequest = BuildExternalWebServiceRequest(null, externalIntegration, "fields?limit=300");
            ExternalWebServiceResponse webServiceResponse = GetFromActiveCampaign(webServiceRequest);

            if (webServiceResponse.IsSuccessStatusCode)
                LogSuccessMessage(nameof(GetCustomFieldValues), webServiceRequest, webServiceResponse);
            else
                ProcessFailedResponse(nameof(GetCustomFieldValues), webServiceResponse);

            var customFieldsReponse = JsonConvert.DeserializeObject<ActiveCampaignGetCustomFieldsResponse>(webServiceResponse.Content);

            IActiveCampaignInstitutionCustomFields institutionCustomFields = _activeCampaignInstitututionCustomFieldsRepository.GetActiveCampaignInstitutionCustomFields(correspondent.LeadId, externalIntegration.InstitutionId);

            var customFieldMapperInput = new CustomFieldValuesMapperInput
            {
                InstitutionId = externalIntegration.InstitutionId,
                ContactId = correspondent.ExternalCorrespondentId.ToString(),
                CustomFields = customFieldsReponse?.Fields,
                InstitutionCustomFields = institutionCustomFields
            };

            ICustomFieldValuesMapper customFieldValuesMapper = _customFieldsValuesMapperFactory.GetCustomFieldValuesMapper(customFieldMapperInput);
            IEnumerable<ActiveCampaignCustomFieldValue> customFieldValues = null;
            if (customFieldValuesMapper != null)
            {
                customFieldValues = customFieldValuesMapper.Map();
            }
            

            return customFieldValues;
        }


        public bool SetCustomFieldValue(int externalIntegrationId, ActiveCampaignCustomFieldValue customFieldValue)
        {
            if (customFieldValue is null)
                throw new ArgumentNullException(nameof(customFieldValue));

            ActiveCampaignExternalIntegration externalIntegration = (ActiveCampaignExternalIntegration)_externalIntegrationService.GetExternalIntegrationById(externalIntegrationId);
            ActiveCampaignSetCustomFieldValueRequest setCustomFieldValueRequest = new ActiveCampaignSetCustomFieldValueRequest
            {
                FieldValue = customFieldValue
            };

            ExternalWebServiceRequest webServiceRequest = BuildExternalWebServiceRequest(setCustomFieldValueRequest, externalIntegration, "fieldValues");
            ExternalWebServiceResponse webServiceResponse = PostToActiveCampaign(webServiceRequest);

            bool successful = false;
            if (webServiceResponse.IsSuccessStatusCode)
            {
                successful = true;
                LogSuccessMessage(nameof(SetCustomFieldValue), webServiceRequest, webServiceResponse, $"FieldId: {customFieldValue.Field}", $"FieldValue: {customFieldValue.Value}");
            }
            else
            {
                ProcessFailedResponse(nameof(SetCustomFieldValue), webServiceResponse);
            }

            return successful;
        }

        public bool SetMultipleCustomFieldValues(ExternalIntegrationLead lead, IDictionary<string, object> customFieldValue)
        {
            bool successful = false;

            if (customFieldValue is null)
                throw new ArgumentNullException(nameof(customFieldValue));

            ActiveCampaignExternalIntegration externalIntegration = (ActiveCampaignExternalIntegration)_externalIntegrationService.GetExternalIntegrationById(lead.ExternalIntegrationId.Value);

            //Map the fields the fields in active campaign by first getting the fields
            ExternalWebServiceRequest fieldsWebServiceRequest = BuildExternalWebServiceRequest(null, externalIntegration, "fields?limit=300");
            ExternalWebServiceResponse fieldswebServiceResponse = GetFromActiveCampaign(fieldsWebServiceRequest);

            if (fieldswebServiceResponse.IsSuccessStatusCode)
            {
                //map the custom fields from the db to the custom fields in active campaign by name
                ActiveCampaignContactWithCustomFieldsRequest contactWithCustomFieldRequest = new ActiveCampaignContactWithCustomFieldsRequest();

                var customFieldsReponse = JsonConvert.DeserializeObject<ActiveCampaignGetCustomFieldsResponse>(fieldswebServiceResponse.Content);

                var customFieldMapperInput = new CustomFieldValuesMapperInput
                {
                    InstitutionId = lead.InstitutionId,
                    ContactId = lead.ExternalCorrespondentId.Value.ToString(),
                    CustomFields = customFieldsReponse?.Fields,
                    DynamicCustomFields = customFieldValue,
                    SendEmptyValues = externalIntegration.SendEmptyValues
                };

                ICustomFieldValuesMapper customFieldValuesMapper = _customFieldsValuesMapperFactory.GetCustomFieldValuesMapper(customFieldMapperInput);
                var mappedCustomFieldValues = customFieldValuesMapper.Map();

                //Build the contact update request with custom fields
                ActiveCampaignContactWithCustomFieldsRequest contactWithCustomFieldsRequest = BuildActiveCampaignContactWithCustomFieldRequest(lead, mappedCustomFieldValues.ToList());

                ExternalWebServiceRequest webServiceRequest = BuildExternalWebServiceRequest(contactWithCustomFieldsRequest, externalIntegration, $"contacts/{lead.ExternalCorrespondentId.Value.ToString()}");
                ExternalWebServiceResponse webServiceResponse = PutToActiveCampaign(webServiceRequest);

                if (webServiceResponse.IsSuccessStatusCode)
                {
                    successful = true;
                    LogSuccessMessage(nameof(SetMultipleCustomFieldValues), webServiceRequest, webServiceResponse, $"ExternalCorrespondentId: {lead.ExternalCorrespondentId.Value.ToString()}");
                }
                else
                {
                    ProcessFailedResponse(nameof(SetMultipleCustomFieldValues), webServiceResponse);
                }
            }
            else
            {
                ProcessFailedResponse(nameof(SetMultipleCustomFieldValues), fieldswebServiceResponse);
            }

            return successful;
        }

        private ExternalWebServiceRequest BuildExternalWebServiceRequest(object requestContent, ActiveCampaignExternalIntegration externalIntegration, string endpoint)
        {
            return new ExternalWebServiceRequest
            {
                URL = string.Format(_configurationService.ActiveCampaignAPIUrl, externalIntegration.AccountName, endpoint),
                AuthorizationHeader = new KeyValuePair<string, string>("Api-Token", externalIntegration.APIKey),
                Content = SerializeRequestContent(requestContent)
            };
        }

        private string SerializeRequestContent(object request)
        {
            var settings = new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            };

            return JsonConvert.SerializeObject(request, settings);
        }

        private ExternalWebServiceResponse PostToActiveCampaign(ExternalWebServiceRequest request)
        {
            ExternalWebServiceResponse response = _externalWebServiceRepository.PostAsync(request).Result;

            if (response?.Content is null)
            {
                _loggingService.LogMessage(LogCategory.Error, $"{nameof(ActiveCampaignService)} Post Request Failed.", request, response);
                throw new InvalidWebServiceResponseException();
            }

            return response;
        }

        private ExternalWebServiceResponse PutToActiveCampaign(ExternalWebServiceRequest request)
        {
            ExternalWebServiceResponse response = _externalWebServiceRepository.PutAsync(request).Result;

            if (response?.Content is null)
            {
                _loggingService.LogMessage(LogCategory.Error, $"{nameof(ActiveCampaignService)} Post Request Failed.", request, response);
                throw new InvalidWebServiceResponseException();
            }

            return response;
        }


        private ExternalWebServiceResponse GetFromActiveCampaign(ExternalWebServiceRequest request)
        {
            ExternalWebServiceResponse response = _externalWebServiceRepository.GetAsync(request).Result;

            if (response?.Content is null)
            {
                _loggingService.LogMessage(LogCategory.Error, $"{nameof(ActiveCampaignService)} Get Request Failed.", request, response);
                throw new InvalidWebServiceResponseException();
            }

            return response;
        }

        private void LogSuccessMessage(string methodName, ExternalWebServiceRequest request, ExternalWebServiceResponse response, params object[] args)
        {
            if (_configurationService.VerboseLogging)
            {
                string message = $"{nameof(ActiveCampaignService)} {methodName} Successful. {string.Join(", ", args)}";
                _loggingService.LogMessage(LogCategory.Info, message, request, response);
            }
        }

        private void ProcessFailedResponse(string methodName, ExternalWebServiceResponse response)
        {
            _loggingService.LogMessage(LogCategory.Error, $"{nameof(ActiveCampaignService)} {methodName} failed: {JsonConvert.SerializeObject(response)}");

            if (response.StatusCode != (int)HttpStatusCode.UnprocessableEntity)
                throw new FailedWebRequestException($"StatusCode: {response.StatusCode}");
        }
    }
}
