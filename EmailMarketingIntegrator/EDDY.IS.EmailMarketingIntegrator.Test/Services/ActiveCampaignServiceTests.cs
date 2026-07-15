using Xunit;
using EDDY.IS.EmailMarketingIntegrator.Core.Services;
using System;
using System.Collections.Generic;
using System.Text;
using Moq;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using Newtonsoft.Json;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.Responses;
using System.Threading.Tasks;
using EDDY.IS.EmailMarketingIntegrator.Core.Exceptions;
using System.Net;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.Requests;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using EDDY.IS.EmailMarketingIntegrator.Test;
using Newtonsoft.Json.Serialization;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Factories;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Mappers;
using FluentAssertions;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Entities;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services.Tests
{
    public class ActiveCampaignServiceTests
    {
        private readonly string _baseApiUrl = "https://{0}.api-us1.com/api/3/{1}";

        [Fact]
        public void CreateContactTest_ThrowsArgumentNullException()
        {
            Lead lead = null;
            var mockExternalIntegrationService = new Mock<IExternalIntegrationService>();
            var mockExternalWebServiceRepository = new Mock<IExternalWebServiceRepository>();
            var mockConfigurationService = new Mock<IConfigurationService>();
            var mockLoggingService = new Mock<ILoggingService>();
            var mockCustomFieldValuesMappingFactory = new Mock<ICustomFieldValuesMapperFactory>();
            var mockActiveCampaignInstitututionCustomFieldsRepository = new Mock<IActiveCampaignInstitututionCustomFieldsRepository>();
            var service = new ActiveCampaignService(mockExternalIntegrationService.Object, mockExternalWebServiceRepository.Object, mockConfigurationService.Object, mockLoggingService.Object, mockCustomFieldValuesMappingFactory.Object, mockActiveCampaignInstitututionCustomFieldsRepository.Object);
            bool sub = false;

            Assert.Throws<ArgumentNullException>(() => service.CreateContact(lead, out sub));
        }

        [Theory]
        [MemberData(nameof(GetInvalidExternalWebServiceResponses))]
        public void CreateContactTest_ThrowsInvalidWebServiceResponseException(ExternalWebServiceResponse externalWebServiceResponse)
        {
            Lead lead = TestHelper.GetTestLead();
            ActiveCampaignExternalIntegration externalIntegration = GetTestActiveCampaignExternalIntegration();
            ActiveCampaignCreateContactRequest createContactRequest = GetTestActiveCampaignCreateContactRequest(lead);

            var createContactResponse = new ActiveCampaignCreateContactResponse
            {
                Contact = new ActiveCampaignContact
                {
                    Id = 4321,
                    Email = lead.Email
                }
            };

            string createContactResponseJson = JsonConvert.SerializeObject(createContactResponse);

            ExternalWebServiceRequest externalWebServiceRequest = GetTestExternalWebServiceRequest(externalIntegration, createContactRequest, "contacts");

            var service = GetActiveCampaignService(out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IExternalWebServiceRepository> mockExternalWebServiceRepository, out Mock<IConfigurationService> mockConfigurationService, out Mock<ILoggingService> mockLoggingService, out Mock<ICustomFieldValuesMapperFactory> mockCustomFieldValuesMapperFactory, out Mock<IActiveCampaignInstitututionCustomFieldsRepository> mockActiveCampaignInstitututionCustomFieldsRepository);

            mockExternalIntegrationService.Setup(s => s.GetExternalIntegrationByInstitutionId(lead.InstitutionId)).Returns(externalIntegration);
            mockExternalWebServiceRepository.Setup(s => s.PostAsync(It.Is<ExternalWebServiceRequest>(r => TestHelper.Compare(r, externalWebServiceRequest)))).Returns(Task.FromResult(externalWebServiceResponse));
            bool sub = false;
            var exception = Assert.Throws<InvalidWebServiceResponseException>(() => service.CreateContact(lead, out sub));
            mockLoggingService.Verify(s => s.LogMessage(LogCategory.Error, $"{nameof(ActiveCampaignService)} Post Request Failed.", It.Is<ExternalWebServiceRequest>(r => TestHelper.Compare(r, externalWebServiceRequest)), It.Is<ExternalWebServiceResponse>(r => TestHelper.Compare(r, externalWebServiceResponse))));
        }

        [Theory]
        [InlineData(HttpStatusCode.BadRequest)]
        [InlineData(HttpStatusCode.Unauthorized)]
        [InlineData(HttpStatusCode.Forbidden)]
        [InlineData(HttpStatusCode.NotFound)]
        [InlineData(HttpStatusCode.TooManyRequests)]
        public void CreateContactTest_ThrowsFailedWebRequestException(HttpStatusCode statusCode)
        {
            Lead lead = TestHelper.GetTestLead();
            ActiveCampaignExternalIntegration externalIntegration = GetTestActiveCampaignExternalIntegration();
            ActiveCampaignCreateContactRequest createContactRequest = GetTestActiveCampaignCreateContactRequest(lead);

            var externalWebServiceResponse = new ExternalWebServiceResponse
            {
                Content = string.Empty,
                StatusCode = (int)statusCode,
                IsSuccessStatusCode = false
            };

            ExternalWebServiceRequest externalWebServiceRequest = GetTestExternalWebServiceRequest(externalIntegration, createContactRequest, "contacts");

            var service = GetActiveCampaignService(out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IExternalWebServiceRepository> mockExternalWebServiceRepository, out Mock<IConfigurationService> mockConfigurationService, out Mock<ILoggingService> mockLoggingService, out Mock<ICustomFieldValuesMapperFactory> mockCustomFieldValuesMapperFactory, out Mock<IActiveCampaignInstitututionCustomFieldsRepository> mockActiveCampaignInstitututionCustomFieldsRepository);

            mockExternalIntegrationService.Setup(s => s.GetExternalIntegrationByInstitutionId(lead.InstitutionId)).Returns(externalIntegration);
            mockExternalWebServiceRepository.Setup(s => s.PostAsync(It.Is<ExternalWebServiceRequest>(r => TestHelper.Compare(r, externalWebServiceRequest)))).Returns(Task.FromResult(externalWebServiceResponse));
            bool sub = false;
            var exception = Assert.Throws<FailedWebRequestException>(() => service.CreateContact(lead, out sub));
            Assert.Equal($"StatusCode: {(int)statusCode}", exception.Message);
        }

        [Fact]
        public void CreateContactTest_CreatesContactSuccessfully()
        {
            Lead lead = TestHelper.GetTestLead();
            ActiveCampaignExternalIntegration externalIntegration = GetTestActiveCampaignExternalIntegration();
            ActiveCampaignCreateContactRequest createContactRequest = GetTestActiveCampaignCreateContactRequest(lead);
            string createContactRequestJson = JsonConvert.SerializeObject(createContactRequest);

            var createContactResponse = new ActiveCampaignCreateContactResponse
            {
                Contact = new ActiveCampaignContact
                {
                    Id = 4321,
                    Email = lead.Email
                }
            };

            var externalWebServiceResponse = new ExternalWebServiceResponse
            {
                Content = JsonConvert.SerializeObject(createContactResponse),
                StatusCode = (int)HttpStatusCode.Created,
                IsSuccessStatusCode = true
            };

            ExternalWebServiceRequest externalWebServiceRequest = GetTestExternalWebServiceRequest(externalIntegration, createContactRequest, "contacts");

            var service = GetActiveCampaignService(out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IExternalWebServiceRepository> mockExternalWebServiceRepository, out Mock<IConfigurationService> mockConfigurationService, out Mock<ILoggingService> mockLoggingService, out Mock<ICustomFieldValuesMapperFactory> mockCustomFieldValuesMapperFactory, out Mock<IActiveCampaignInstitututionCustomFieldsRepository> mockActiveCampaignInstitututionCustomFieldsRepository);

            mockExternalIntegrationService.Setup(s => s.GetExternalIntegrationByInstitutionId(lead.InstitutionId)).Returns(externalIntegration);
            mockExternalWebServiceRepository.Setup(s => s.PostAsync(It.Is<ExternalWebServiceRequest>(r => TestHelper.Compare(r, externalWebServiceRequest)))).Returns(Task.FromResult(externalWebServiceResponse));
            bool sub = false;
            int contactId = service.CreateContact(lead, out sub);

            Assert.Equal(createContactResponse.Contact.Id, contactId);

            string message = $"{nameof(ActiveCampaignService)} {nameof(ActiveCampaignService.CreateContact)} Successful. ";
            mockLoggingService.Verify(s => s.LogMessage(LogCategory.Info, message, It.Is<ExternalWebServiceRequest>(r => TestHelper.Compare(r, externalWebServiceRequest)), It.Is<ExternalWebServiceResponse>(r => TestHelper.Compare(r, externalWebServiceResponse))), Times.Once);
        }

        [Fact]
        public void CreateContactTest_ReturnsNoContactIdForDuplicate()
        {
            Lead lead = TestHelper.GetTestLead();
            ActiveCampaignExternalIntegration externalIntegration = GetTestActiveCampaignExternalIntegration();
            ActiveCampaignCreateContactRequest createContactRequest = GetTestActiveCampaignCreateContactRequest(lead);
            string createContactRequestJson = JsonConvert.SerializeObject(createContactRequest);

            var createContactResponse = new ActiveCampaignCreateContactResponse
            {
                Errors = new ActiveCampaignError[]
                {
                    new ActiveCampaignError
                    {
                        Title = "Email address already exists in the system",
                        Detail = string.Empty,
                        Code = "duplicate"
                    }
                }
            };

            var externalWebServiceResponse = new ExternalWebServiceResponse
            {
                Content = JsonConvert.SerializeObject(createContactResponse),
                StatusCode = (int)HttpStatusCode.UnprocessableEntity,
                IsSuccessStatusCode = false
            };

            ExternalWebServiceRequest externalWebServiceRequest = GetTestExternalWebServiceRequest(externalIntegration, createContactRequest, "contacts");

            var service = GetActiveCampaignService(out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IExternalWebServiceRepository> mockExternalWebServiceRepository, out Mock<IConfigurationService> mockConfigurationService, out Mock<ILoggingService> mockLoggingService, out Mock<ICustomFieldValuesMapperFactory> mockCustomFieldValuesMapperFactory, out Mock<IActiveCampaignInstitututionCustomFieldsRepository> mockActiveCampaignInstitututionCustomFieldsRepository);

            mockExternalIntegrationService.Setup(s => s.GetExternalIntegrationByInstitutionId(lead.InstitutionId)).Returns(externalIntegration);
            mockExternalWebServiceRepository.Setup(s => s.PostAsync(It.Is<ExternalWebServiceRequest>(r => TestHelper.Compare(r, externalWebServiceRequest)))).Returns(Task.FromResult(externalWebServiceResponse));
            bool sub = false;
            int contactId = service.CreateContact(lead, out sub);
            int expectedContactId = 0;

            Assert.Equal(expectedContactId, contactId);
        }

        [Theory]
        [InlineData(HttpStatusCode.BadRequest)]
        [InlineData(HttpStatusCode.Unauthorized)]
        [InlineData(HttpStatusCode.Forbidden)]
        [InlineData(HttpStatusCode.NotFound)]
        [InlineData(HttpStatusCode.TooManyRequests)]
        [InlineData(HttpStatusCode.UnprocessableEntity)]
        public void CreateContactTest_LogsErrors(HttpStatusCode statusCode)
        {
            Lead lead = TestHelper.GetTestLead();
            ActiveCampaignExternalIntegration externalIntegration = GetTestActiveCampaignExternalIntegration();
            ActiveCampaignCreateContactRequest createContactRequest = GetTestActiveCampaignCreateContactRequest(lead);
            string createContactRequestJson = JsonConvert.SerializeObject(createContactRequest);

            var createContactResponse = new ActiveCampaignCreateContactResponse
            {
                Errors = new ActiveCampaignError[]
                {
                    new ActiveCampaignError
                    {
                        Title = "Error from service",
                        Detail = string.Empty,
                        Code = "error"
                    }
                }
            };

            var externalWebServiceResponse = new ExternalWebServiceResponse
            {
                Content = JsonConvert.SerializeObject(createContactResponse),
                StatusCode = (int)statusCode,
                IsSuccessStatusCode = false
            };

            ExternalWebServiceRequest externalWebServiceRequest = GetTestExternalWebServiceRequest(externalIntegration, createContactRequest, "contacts");

            var service = GetActiveCampaignService(out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IExternalWebServiceRepository> mockExternalWebServiceRepository, out Mock<IConfigurationService> mockConfigurationService, out Mock<ILoggingService> mockLoggingService, out Mock<ICustomFieldValuesMapperFactory> mockCustomFieldValuesMapperFactory, out Mock<IActiveCampaignInstitututionCustomFieldsRepository> mockActiveCampaignInstitututionCustomFieldsRepository);

            mockExternalIntegrationService.Setup(s => s.GetExternalIntegrationByInstitutionId(lead.InstitutionId)).Returns(externalIntegration);
            mockExternalWebServiceRepository.Setup(s => s.PostAsync(It.Is<ExternalWebServiceRequest>(r => TestHelper.Compare(r, externalWebServiceRequest)))).Returns(Task.FromResult(externalWebServiceResponse));

            try
            {
                bool sub = false;
                service.CreateContact(lead, out sub);
            }
            catch (Exception) { }

            mockLoggingService.Verify(s => s.LogMessage(LogCategory.Error, $"{nameof(ActiveCampaignService)} {nameof(ActiveCampaignService.CreateContact)} failed: {JsonConvert.SerializeObject(externalWebServiceResponse)}"), Times.Once);
        }


        [Theory]
        [InlineData(0, 1, 1)]
        [InlineData(1, 0, 1)]
        [InlineData(1, 1, 0)]
        public void AddContactToListTest_ThrowsArgumentException(int externalIntegrationId, int externalCorrespondentId, int listId)
        {
            var service = GetActiveCampaignService(out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IExternalWebServiceRepository> mockExternalWebServiceRepository, out Mock<IConfigurationService> mockConfigurationService, out Mock<ILoggingService> mockLoggingService, out Mock<ICustomFieldValuesMapperFactory> mockCustomFieldValuesMapperFactory, out Mock<IActiveCampaignInstitututionCustomFieldsRepository> mockActiveCampaignInstitututionCustomFieldsRepository);

            var exception = Assert.Throws<ArgumentException>(() => service.AddContactToList(externalIntegrationId, externalCorrespondentId, listId));
            Assert.Equal($"Invalid Parameter Passed, Parameters: {nameof(externalIntegrationId)} = {externalIntegrationId}, {nameof(externalCorrespondentId)} = {externalCorrespondentId}, {nameof(listId)} = {listId}", exception.Message);
        }

        [Fact]
        public void AddContactToListTest_Successful()
        {
            int externalCorrespondentId = 100;
            int listId = 200;
            int status = 1;


            ActiveCampaignExternalIntegration externalIntegration = GetTestActiveCampaignExternalIntegration();
            ActiveCampaignAddContactToListRequest addContactToListRequest = new ActiveCampaignAddContactToListRequest
            {
                ContactList = new ActiveCampaignContactList
                {
                    Contact = externalCorrespondentId,
                    List = listId,
                    Status = status
                }
            };

            var externalWebServiceResponse = new ExternalWebServiceResponse
            {
                Content = string.Empty,
                StatusCode = (int)HttpStatusCode.Created,
                IsSuccessStatusCode = true
            };

            ExternalWebServiceRequest externalWebServiceRequest = GetTestExternalWebServiceRequest(externalIntegration, addContactToListRequest, "contactLists");

            var service = GetActiveCampaignService(out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IExternalWebServiceRepository> mockExternalWebServiceRepository, out Mock<IConfigurationService> mockConfigurationService, out Mock<ILoggingService> mockLoggingService, out Mock<ICustomFieldValuesMapperFactory> mockCustomFieldValuesMapperFactory, out Mock<IActiveCampaignInstitututionCustomFieldsRepository> mockActiveCampaignInstitututionCustomFieldsRepository);

            mockExternalIntegrationService.Setup(s => s.GetExternalIntegrationById(externalIntegration.ExternalIntegrationId)).Returns(externalIntegration);
            mockExternalWebServiceRepository.Setup(s => s.PostAsync(It.Is<ExternalWebServiceRequest>(r => TestHelper.Compare(r, externalWebServiceRequest)))).Returns(Task.FromResult(externalWebServiceResponse));

            bool successful = service.AddContactToList(externalIntegration.ExternalIntegrationId, externalCorrespondentId, listId);

            Assert.True(successful);
            mockLoggingService.Verify(s => s.LogMessage(LogCategory.Info, $"{nameof(ActiveCampaignService)} {nameof(ActiveCampaignService.AddContactToList)} Successful. ", It.Is<ExternalWebServiceRequest>(r => TestHelper.Compare(r, externalWebServiceRequest)), It.Is<ExternalWebServiceResponse>(r => TestHelper.Compare(r, externalWebServiceResponse))), Times.Once);
        }

        [Theory]
        [MemberData(nameof(GetInvalidExternalWebServiceResponses))]
        public void AddContactToListTest_ThrowsInvalidWebServiceResponseException(ExternalWebServiceResponse externalWebServiceResponse)
        {
            int externalCorrespondentId = 100;
            int listId = 200;
            int status = 1;

            ActiveCampaignExternalIntegration externalIntegration = GetTestActiveCampaignExternalIntegration();
            ActiveCampaignAddContactToListRequest addContactToListRequest = new ActiveCampaignAddContactToListRequest
            {
                ContactList = new ActiveCampaignContactList
                {
                    Contact = externalCorrespondentId,
                    List = listId,
                    Status = status
                }
            };

            ExternalWebServiceRequest externalWebServiceRequest = GetTestExternalWebServiceRequest(externalIntegration, addContactToListRequest, "contactLists");

            var service = GetActiveCampaignService(out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IExternalWebServiceRepository> mockExternalWebServiceRepository, out Mock<IConfigurationService> mockConfigurationService, out Mock<ILoggingService> mockLoggingService, out Mock<ICustomFieldValuesMapperFactory> mockCustomFieldValuesMapperFactory, out Mock<IActiveCampaignInstitututionCustomFieldsRepository> mockActiveCampaignInstitututionCustomFieldsRepository);

            mockExternalIntegrationService.Setup(s => s.GetExternalIntegrationById(externalIntegration.ExternalIntegrationId)).Returns(externalIntegration);
            mockExternalWebServiceRepository.Setup(s => s.PostAsync(It.Is<ExternalWebServiceRequest>(r => TestHelper.Compare(r, externalWebServiceRequest)))).Returns(Task.FromResult(externalWebServiceResponse));

            var exception = Assert.Throws<InvalidWebServiceResponseException>(() => service.AddContactToList(externalIntegration.ExternalIntegrationId, externalCorrespondentId, listId));
            mockLoggingService.Verify(s => s.LogMessage(LogCategory.Error, $"{nameof(ActiveCampaignService)} Post Request Failed.", It.Is<ExternalWebServiceRequest>(r => TestHelper.Compare(r, externalWebServiceRequest)), It.Is<ExternalWebServiceResponse>(r => TestHelper.Compare(r, externalWebServiceResponse))));
        }

        [Theory]
        [InlineData(HttpStatusCode.BadRequest)]
        [InlineData(HttpStatusCode.Unauthorized)]
        [InlineData(HttpStatusCode.Forbidden)]
        [InlineData(HttpStatusCode.NotFound)]
        [InlineData(HttpStatusCode.TooManyRequests)]
        public void AddContactToList_ThrowsFailedWebRequestException(HttpStatusCode statusCode)
        {
            int externalCorrespondentId = 100;
            int listId = 200;
            int status = 1;

            ActiveCampaignExternalIntegration externalIntegration = GetTestActiveCampaignExternalIntegration();
            ActiveCampaignAddContactToListRequest addContactToListRequest = new ActiveCampaignAddContactToListRequest
            {
                ContactList = new ActiveCampaignContactList
                {
                    Contact = externalCorrespondentId,
                    List = listId,
                    Status = status
                }
            };

            var externalWebServiceResponse = new ExternalWebServiceResponse
            {
                Content = string.Empty,
                StatusCode = (int)statusCode,
                IsSuccessStatusCode = false
            };

            ExternalWebServiceRequest externalWebServiceRequest = GetTestExternalWebServiceRequest(externalIntegration, addContactToListRequest, "contactLists");

            var service = GetActiveCampaignService(out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IExternalWebServiceRepository> mockExternalWebServiceRepository, out Mock<IConfigurationService> mockConfigurationService, out Mock<ILoggingService> mockLoggingService, out Mock<ICustomFieldValuesMapperFactory> mockCustomFieldValuesMapperFactory, out Mock<IActiveCampaignInstitututionCustomFieldsRepository> mockActiveCampaignInstitututionCustomFieldsRepository);

            mockExternalIntegrationService.Setup(s => s.GetExternalIntegrationById(externalIntegration.ExternalIntegrationId)).Returns(externalIntegration);
            mockExternalWebServiceRepository.Setup(s => s.PostAsync(It.Is<ExternalWebServiceRequest>(r => TestHelper.Compare(r, externalWebServiceRequest)))).Returns(Task.FromResult(externalWebServiceResponse));

            var exception = Assert.Throws<FailedWebRequestException>(() => service.AddContactToList(externalIntegration.ExternalIntegrationId, externalCorrespondentId, listId));
            Assert.Equal($"StatusCode: {(int)statusCode}", exception.Message);
        }

        [Theory]
        [InlineData(HttpStatusCode.BadRequest)]
        [InlineData(HttpStatusCode.Unauthorized)]
        [InlineData(HttpStatusCode.Forbidden)]
        [InlineData(HttpStatusCode.NotFound)]
        [InlineData(HttpStatusCode.TooManyRequests)]
        [InlineData(HttpStatusCode.UnprocessableEntity)]
        public void AddContactToList_LogErrors(HttpStatusCode statusCode)
        {
            int externalCorrespondentId = 100;
            int listId = 200;
            int status = 1;

            ActiveCampaignExternalIntegration externalIntegration = GetTestActiveCampaignExternalIntegration();
            ActiveCampaignAddContactToListRequest addContactToListRequest = new ActiveCampaignAddContactToListRequest
            {
                ContactList = new ActiveCampaignContactList
                {
                    Contact = externalCorrespondentId,
                    List = listId,
                    Status = status
                }
            };

            var externalWebServiceResponse = new ExternalWebServiceResponse
            {
                Content = string.Empty,
                StatusCode = (int)statusCode,
                IsSuccessStatusCode = false
            };

            ExternalWebServiceRequest externalWebServiceRequest = GetTestExternalWebServiceRequest(externalIntegration, addContactToListRequest, "contactLists");

            var service = GetActiveCampaignService(out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IExternalWebServiceRepository> mockExternalWebServiceRepository, out Mock<IConfigurationService> mockConfigurationService, out Mock<ILoggingService> mockLoggingService, out Mock<ICustomFieldValuesMapperFactory> mockCustomFieldValuesMapperFactory, out Mock<IActiveCampaignInstitututionCustomFieldsRepository> mockActiveCampaignInstitututionCustomFieldsRepository);

            mockExternalIntegrationService.Setup(s => s.GetExternalIntegrationById(externalIntegration.ExternalIntegrationId)).Returns(externalIntegration);
            mockExternalWebServiceRepository.Setup(s => s.PostAsync(It.Is<ExternalWebServiceRequest>(r => TestHelper.Compare(r, externalWebServiceRequest)))).Returns(Task.FromResult(externalWebServiceResponse));

            try
            {
                service.AddContactToList(externalIntegration.ExternalIntegrationId, externalCorrespondentId, listId);
            }
            catch (Exception) { }

            mockLoggingService.Verify(s => s.LogMessage(LogCategory.Error, $"{nameof(ActiveCampaignService)} {nameof(ActiveCampaignService.AddContactToList)} failed: {JsonConvert.SerializeObject(externalWebServiceResponse)}"), Times.Once);
        }

        [Fact]
        public void GetCustomFieldValuesTest_ThrowsArgumentException()
        {
            Correspondent correspondent = null;

            var service = GetActiveCampaignService(out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IExternalWebServiceRepository> mockExternalWebServiceRepository, out Mock<IConfigurationService> mockConfigurationService, out Mock<ILoggingService> mockLoggingService, out Mock<ICustomFieldValuesMapperFactory> mockCustomFieldValuesMapperFactory, out Mock<IActiveCampaignInstitututionCustomFieldsRepository> mockActiveCampaignInstitututionCustomFieldsRepository);

            var exception = Assert.Throws<ArgumentNullException>(() => service.GetCustomFieldValues(correspondent));
            Assert.Equal(nameof(correspondent), exception.ParamName);
        }

        [Fact]
        public void GetCustomFieldValuesTest_Successful()
        {
            var correspondent = new Correspondent
            {
                ExternalIntegrationId = 1,
                CorrespondentId = 2,
                ExternalCorrespondentId = 3,
                LeadId = 4
            };

            ActiveCampaignExternalIntegration externalIntegration = GetTestActiveCampaignExternalIntegration();

            ExternalWebServiceRequest externalWebServiceRequest = GetTestExternalWebServiceRequest(externalIntegration, null, "fields");

            var getCustomFieldsResponse = new ActiveCampaignGetCustomFieldsResponse
            {
                Fields = new ActiveCampaignCustomField[]
                {
                    new ActiveCampaignCustomField { Id = "1", Title = "TestFieldOne" },
                    new ActiveCampaignCustomField { Id = "2", Title = "TestFieldTwo" },
                    new ActiveCampaignCustomField { Id = "3", Title = "TestFieldThree" }
                }   
            };

            var externalWebServiceResponse = new ExternalWebServiceResponse
            {
                Content = JsonConvert.SerializeObject(getCustomFieldsResponse),
                StatusCode = (int)HttpStatusCode.OK,
                IsSuccessStatusCode = true
            };

            var service = GetActiveCampaignService(out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IExternalWebServiceRepository> mockExternalWebServiceRepository, out Mock<IConfigurationService> mockConfigurationService, out Mock<ILoggingService> mockLoggingService, out Mock<ICustomFieldValuesMapperFactory> mockCustomFieldValuesMapperFactory, out Mock<IActiveCampaignInstitututionCustomFieldsRepository> mockActiveCampaignInstitututionCustomFieldsRepository);

            mockExternalIntegrationService.Setup(s => s.GetExternalIntegrationById(correspondent.ExternalIntegrationId)).Returns(externalIntegration);
            mockExternalWebServiceRepository.Setup(s => s.GetAsync(It.Is<ExternalWebServiceRequest>(r => TestHelper.Compare(r, externalWebServiceRequest)))).Returns(Task.FromResult(externalWebServiceResponse));

            var expectedResult = new ActiveCampaignCustomFieldValue[]
            {
                new ActiveCampaignCustomFieldValue { Contact = correspondent.ExternalCorrespondentId.ToString(), Field = "1", Value = "TestFieldValueOne" },
                new ActiveCampaignCustomFieldValue { Contact = correspondent.ExternalCorrespondentId.ToString(), Field = "2", Value = "TestFieldValueTwo" },
                new ActiveCampaignCustomFieldValue { Contact = correspondent.ExternalCorrespondentId.ToString(), Field = "3", Value = "TestFieldValueThree" },
            };

            var mockActiveCampaignInstitutionCustomFields = new Mock<IActiveCampaignInstitutionCustomFields>();
            mockActiveCampaignInstitututionCustomFieldsRepository.Setup(r => r.GetActiveCampaignInstitutionCustomFields(correspondent.LeadId, externalIntegration.InstitutionId)).Returns(mockActiveCampaignInstitutionCustomFields.Object);

            var customFieldValuesMapperInput = new CustomFieldValuesMapperInput
            {
                InstitutionId = externalIntegration.InstitutionId,
                ContactId = correspondent.ExternalCorrespondentId.ToString(),
                CustomFields = getCustomFieldsResponse.Fields,
                InstitutionCustomFields = mockActiveCampaignInstitutionCustomFields.Object
            };

            var mockCustomFieldValuesMapper = new Mock<ICustomFieldValuesMapper>();
            mockCustomFieldValuesMapper.Setup(m => m.Map()).Returns(expectedResult);

            mockCustomFieldValuesMapperFactory.Setup(f => f.GetCustomFieldValuesMapper(It.Is<CustomFieldValuesMapperInput>(i => TestHelper.Compare(i, customFieldValuesMapperInput)))).Returns(mockCustomFieldValuesMapper.Object);

            IEnumerable<ActiveCampaignCustomFieldValue> customFieldValues = service.GetCustomFieldValues(correspondent);

            customFieldValues.Should().BeEquivalentTo(expectedResult);
        }

        [Theory]
        [InlineData(HttpStatusCode.BadRequest)]
        [InlineData(HttpStatusCode.Unauthorized)]
        [InlineData(HttpStatusCode.Forbidden)]
        [InlineData(HttpStatusCode.NotFound)]
        [InlineData(HttpStatusCode.TooManyRequests)]
        public void GetCustomFieldValuesTest_ThrowsFailedWebRequestException(HttpStatusCode statusCode)
        {
            var correspondent = new Correspondent
            {
                ExternalIntegrationId = 1,
                CorrespondentId = 2,
                ExternalCorrespondentId = 3,
                LeadId = 4
            };

            ActiveCampaignExternalIntegration externalIntegration = GetTestActiveCampaignExternalIntegration();

            ExternalWebServiceRequest externalWebServiceRequest = GetTestExternalWebServiceRequest(externalIntegration, null, "fields");


            var externalWebServiceResponse = new ExternalWebServiceResponse
            {
                Content = string.Empty,
                StatusCode = (int)statusCode,
                IsSuccessStatusCode = false
            };

            var service = GetActiveCampaignService(out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IExternalWebServiceRepository> mockExternalWebServiceRepository, out Mock<IConfigurationService> mockConfigurationService, out Mock<ILoggingService> mockLoggingService, out Mock<ICustomFieldValuesMapperFactory> mockCustomFieldValuesMapperFactory, out Mock<IActiveCampaignInstitututionCustomFieldsRepository> mockActiveCampaignInstitututionCustomFieldsRepository);

            mockExternalIntegrationService.Setup(s => s.GetExternalIntegrationById(correspondent.ExternalIntegrationId)).Returns(externalIntegration);
            mockExternalWebServiceRepository.Setup(s => s.GetAsync(It.Is<ExternalWebServiceRequest>(r => TestHelper.Compare(r, externalWebServiceRequest)))).Returns(Task.FromResult(externalWebServiceResponse));

            var mockActiveCampaignInstitutionCustomFields = new Mock<IActiveCampaignInstitutionCustomFields>();
            mockActiveCampaignInstitututionCustomFieldsRepository.Setup(r => r.GetActiveCampaignInstitutionCustomFields(It.IsAny<int>(), It.IsAny<int>())).Returns(mockActiveCampaignInstitutionCustomFields.Object);

            var mockCustomFieldValuesMapper = new Mock<ICustomFieldValuesMapper>();
            mockCustomFieldValuesMapperFactory.Setup(f => f.GetCustomFieldValuesMapper(It.IsAny<CustomFieldValuesMapperInput>())).Returns(mockCustomFieldValuesMapper.Object);

            var exception = Assert.Throws<FailedWebRequestException>(() => service.GetCustomFieldValues(correspondent));
            Assert.Equal($"StatusCode: {(int)statusCode}", exception.Message);
        }

        [Theory]
        [InlineData(HttpStatusCode.BadRequest)]
        [InlineData(HttpStatusCode.Unauthorized)]
        [InlineData(HttpStatusCode.Forbidden)]
        [InlineData(HttpStatusCode.NotFound)]
        [InlineData(HttpStatusCode.TooManyRequests)]
        [InlineData(HttpStatusCode.UnprocessableEntity)]
        public void GetCustomFieldValuesTest_LogErrors(HttpStatusCode statusCode)
        {
            var correspondent = new Correspondent
            {
                ExternalIntegrationId = 1,
                CorrespondentId = 2,
                ExternalCorrespondentId = 3,
                LeadId = 4
            };

            ActiveCampaignExternalIntegration externalIntegration = GetTestActiveCampaignExternalIntegration();

            ExternalWebServiceRequest externalWebServiceRequest = GetTestExternalWebServiceRequest(externalIntegration, null, "fields");


            var externalWebServiceResponse = new ExternalWebServiceResponse
            {
                Content = string.Empty,
                StatusCode = (int)statusCode,
                IsSuccessStatusCode = false
            };

            var service = GetActiveCampaignService(out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IExternalWebServiceRepository> mockExternalWebServiceRepository, out Mock<IConfigurationService> mockConfigurationService, out Mock<ILoggingService> mockLoggingService, out Mock<ICustomFieldValuesMapperFactory> mockCustomFieldValuesMapperFactory, out Mock<IActiveCampaignInstitututionCustomFieldsRepository> mockActiveCampaignInstitututionCustomFieldsRepository);

            mockExternalIntegrationService.Setup(s => s.GetExternalIntegrationById(correspondent.ExternalIntegrationId)).Returns(externalIntegration);
            mockExternalWebServiceRepository.Setup(s => s.GetAsync(It.Is<ExternalWebServiceRequest>(r => TestHelper.Compare(r, externalWebServiceRequest)))).Returns(Task.FromResult(externalWebServiceResponse));

            var mockActiveCampaignInstitutionCustomFields = new Mock<IActiveCampaignInstitutionCustomFields>();
            mockActiveCampaignInstitututionCustomFieldsRepository.Setup(r => r.GetActiveCampaignInstitutionCustomFields(It.IsAny<int>(), It.IsAny<int>())).Returns(mockActiveCampaignInstitutionCustomFields.Object);

            var mockCustomFieldValuesMapper = new Mock<ICustomFieldValuesMapper>();
            mockCustomFieldValuesMapperFactory.Setup(f => f.GetCustomFieldValuesMapper(It.IsAny<CustomFieldValuesMapperInput>())).Returns(mockCustomFieldValuesMapper.Object);

            try
            {
                service.GetCustomFieldValues(correspondent);
            }
            catch (Exception) { }

            mockLoggingService.Verify(s => s.LogMessage(LogCategory.Error, $"{nameof(ActiveCampaignService)} {nameof(ActiveCampaignService.GetCustomFieldValues)} failed: {JsonConvert.SerializeObject(externalWebServiceResponse)}"), Times.Once);
        }

        [Theory]
        [MemberData(nameof(GetInvalidExternalWebServiceResponses))]
        public void GetCustomFieldValuesTest_ThrowsInvalidWebServiceResponseException(ExternalWebServiceResponse externalWebServiceResponse)
        {
            var correspondent = new Correspondent
            {
                ExternalIntegrationId = 1,
                CorrespondentId = 2,
                ExternalCorrespondentId = 3,
                LeadId = 4
            };

            ActiveCampaignExternalIntegration externalIntegration = GetTestActiveCampaignExternalIntegration();

            ExternalWebServiceRequest externalWebServiceRequest = GetTestExternalWebServiceRequest(externalIntegration, null, "fields");

            var service = GetActiveCampaignService(out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IExternalWebServiceRepository> mockExternalWebServiceRepository, out Mock<IConfigurationService> mockConfigurationService, out Mock<ILoggingService> mockLoggingService, out Mock<ICustomFieldValuesMapperFactory> mockCustomFieldValuesMapperFactory, out Mock<IActiveCampaignInstitututionCustomFieldsRepository> mockActiveCampaignInstitututionCustomFieldsRepository);

            mockExternalIntegrationService.Setup(s => s.GetExternalIntegrationById(correspondent.ExternalIntegrationId)).Returns(externalIntegration);
            mockExternalWebServiceRepository.Setup(s => s.GetAsync(It.Is<ExternalWebServiceRequest>(r => TestHelper.Compare(r, externalWebServiceRequest)))).Returns(Task.FromResult(externalWebServiceResponse));

            var expectedResult = new ActiveCampaignCustomFieldValue[0];

            var exception = Assert.Throws<InvalidWebServiceResponseException>(() => service.GetCustomFieldValues(correspondent));
            mockLoggingService.Verify(s => s.LogMessage(LogCategory.Error, $"{nameof(ActiveCampaignService)} Get Request Failed.", It.Is<ExternalWebServiceRequest>(r => TestHelper.Compare(r, externalWebServiceRequest)), It.Is<ExternalWebServiceResponse>(r => TestHelper.Compare(r, externalWebServiceResponse))));
        }

        [Fact]
        public void SetCustomFieldValueTest_ThrowsArgumentNullException()
        {
            ActiveCampaignCustomFieldValue customFieldValue = null;
            var mockExternalIntegrationService = new Mock<IExternalIntegrationService>();
            var mockExternalWebServiceRepository = new Mock<IExternalWebServiceRepository>();
            var mockConfigurationService = new Mock<IConfigurationService>();
            var mockLoggingService = new Mock<ILoggingService>();
            var mockCustomFieldValuesMappingFactory = new Mock<ICustomFieldValuesMapperFactory>();
            var mockActiveCampaignInstitututionCustomFieldsRepository = new Mock<IActiveCampaignInstitututionCustomFieldsRepository>();
            var service = new ActiveCampaignService(mockExternalIntegrationService.Object, mockExternalWebServiceRepository.Object, mockConfigurationService.Object, mockLoggingService.Object, mockCustomFieldValuesMappingFactory.Object, mockActiveCampaignInstitututionCustomFieldsRepository.Object);

            var exception = Assert.Throws<ArgumentNullException>(() => service.SetCustomFieldValue(GetTestActiveCampaignExternalIntegration().ExternalIntegrationId, customFieldValue));
            Assert.Equal(nameof(customFieldValue), exception.ParamName);
        }

        [Theory]
        [MemberData(nameof(GetInvalidExternalWebServiceResponses))]
        public void SetCustomFieldValueTest_ThrowsInvalidWebServiceResponseException(ExternalWebServiceResponse externalWebServiceResponse)
        {

            ActiveCampaignCustomFieldValue customFieldValue = new ActiveCampaignCustomFieldValue
            {
                Contact = "1",
                Field = "2",
                Value = "TestValue"
            };

            ActiveCampaignExternalIntegration externalIntegration = GetTestActiveCampaignExternalIntegration();
            ActiveCampaignSetCustomFieldValueRequest setCustomFieldValueRequest = new ActiveCampaignSetCustomFieldValueRequest
            {
                FieldValue = customFieldValue
            };

            ExternalWebServiceRequest externalWebServiceRequest = GetTestExternalWebServiceRequest(externalIntegration, setCustomFieldValueRequest, "fieldValues");

            var service = GetActiveCampaignService(out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IExternalWebServiceRepository> mockExternalWebServiceRepository, out Mock<IConfigurationService> mockConfigurationService, out Mock<ILoggingService> mockLoggingService, out Mock<ICustomFieldValuesMapperFactory> mockCustomFieldValuesMapperFactory, out Mock<IActiveCampaignInstitututionCustomFieldsRepository> mockActiveCampaignInstitututionCustomFieldsRepository);

            mockExternalIntegrationService.Setup(s => s.GetExternalIntegrationById(externalIntegration.ExternalIntegrationId)).Returns(externalIntegration);
            mockExternalWebServiceRepository.Setup(s => s.PostAsync(It.Is<ExternalWebServiceRequest>(r => TestHelper.Compare(r, externalWebServiceRequest)))).Returns(Task.FromResult(externalWebServiceResponse));

            var exception = Assert.Throws<InvalidWebServiceResponseException>(() => service.SetCustomFieldValue(externalIntegration.ExternalIntegrationId, customFieldValue));
            mockLoggingService.Verify(s => s.LogMessage(LogCategory.Error, $"{nameof(ActiveCampaignService)} Post Request Failed.", It.Is<ExternalWebServiceRequest>(r => TestHelper.Compare(r, externalWebServiceRequest)), It.Is<ExternalWebServiceResponse>(r => TestHelper.Compare(r, externalWebServiceResponse))));
        }

        [Theory]
        [InlineData(HttpStatusCode.BadRequest)]
        [InlineData(HttpStatusCode.Unauthorized)]
        [InlineData(HttpStatusCode.Forbidden)]
        [InlineData(HttpStatusCode.NotFound)]
        [InlineData(HttpStatusCode.TooManyRequests)]
        public void SetCustomFieldValueTest_ThrowsFailedWebRequestException(HttpStatusCode statusCode)
        {
            ActiveCampaignCustomFieldValue customFieldValue = new ActiveCampaignCustomFieldValue
            {
                Contact = "1",
                Field = "2",
                Value = "TestValue"
            };

            ActiveCampaignExternalIntegration externalIntegration = GetTestActiveCampaignExternalIntegration();
            ActiveCampaignSetCustomFieldValueRequest setCustomFieldValueRequest = new ActiveCampaignSetCustomFieldValueRequest
            {
                FieldValue = customFieldValue
            };

            var externalWebServiceResponse = new ExternalWebServiceResponse
            {
                Content = string.Empty,
                StatusCode = (int)statusCode,
                IsSuccessStatusCode = false
            };

            ExternalWebServiceRequest externalWebServiceRequest = GetTestExternalWebServiceRequest(externalIntegration, setCustomFieldValueRequest, "fieldValues");

            var service = GetActiveCampaignService(out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IExternalWebServiceRepository> mockExternalWebServiceRepository, out Mock<IConfigurationService> mockConfigurationService, out Mock<ILoggingService> mockLoggingService, out Mock<ICustomFieldValuesMapperFactory> mockCustomFieldValuesMapperFactory, out Mock<IActiveCampaignInstitututionCustomFieldsRepository> mockActiveCampaignInstitututionCustomFieldsRepository);

            mockExternalIntegrationService.Setup(s => s.GetExternalIntegrationById(externalIntegration.ExternalIntegrationId)).Returns(externalIntegration);
            mockExternalWebServiceRepository.Setup(s => s.PostAsync(It.Is<ExternalWebServiceRequest>(r => TestHelper.Compare(r, externalWebServiceRequest)))).Returns(Task.FromResult(externalWebServiceResponse));

            var exception = Assert.Throws<FailedWebRequestException>(() => service.SetCustomFieldValue(externalIntegration.ExternalIntegrationId, customFieldValue));
            Assert.Equal($"StatusCode: {(int)statusCode}", exception.Message);
        }

        [Fact]
        public void SetCustomFieldValueTest_Successful()
        {
            ActiveCampaignCustomFieldValue customFieldValue = new ActiveCampaignCustomFieldValue
            {
                Contact = "1",
                Field = "2",
                Value = "TestValue"
            };

            ActiveCampaignExternalIntegration externalIntegration = GetTestActiveCampaignExternalIntegration();
            ActiveCampaignSetCustomFieldValueRequest setCustomFieldValueRequest = new ActiveCampaignSetCustomFieldValueRequest
            {
                FieldValue = customFieldValue
            };

            string setCustomFieldValueRequestJson = JsonConvert.SerializeObject(setCustomFieldValueRequest);

            var externalWebServiceResponse = new ExternalWebServiceResponse
            {
                Content = string.Empty,
                StatusCode = (int)HttpStatusCode.Created,
                IsSuccessStatusCode = true
            };

            ExternalWebServiceRequest externalWebServiceRequest = GetTestExternalWebServiceRequest(externalIntegration, setCustomFieldValueRequest, "fieldValues");

            var service = GetActiveCampaignService(out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IExternalWebServiceRepository> mockExternalWebServiceRepository, out Mock<IConfigurationService> mockConfigurationService, out Mock<ILoggingService> mockLoggingService, out Mock<ICustomFieldValuesMapperFactory> mockCustomFieldValuesMapperFactory, out Mock<IActiveCampaignInstitututionCustomFieldsRepository> mockActiveCampaignInstitututionCustomFieldsRepository);

            mockExternalIntegrationService.Setup(s => s.GetExternalIntegrationById(externalIntegration.ExternalIntegrationId)).Returns(externalIntegration);
            mockExternalWebServiceRepository.Setup(s => s.PostAsync(It.Is<ExternalWebServiceRequest>(r => TestHelper.Compare(r, externalWebServiceRequest)))).Returns(Task.FromResult(externalWebServiceResponse));

            bool successful = service.SetCustomFieldValue(externalIntegration.ExternalIntegrationId, customFieldValue);

            Assert.True(successful);

            string message = $"{nameof(ActiveCampaignService)} {nameof(ActiveCampaignService.SetCustomFieldValue)} Successful. FieldId: {customFieldValue.Field}, FieldValue: {customFieldValue.Value}";
            mockLoggingService.Verify(s => s.LogMessage(LogCategory.Info, message, It.Is<ExternalWebServiceRequest>(r => TestHelper.Compare(r, externalWebServiceRequest)), It.Is<ExternalWebServiceResponse>(r => TestHelper.Compare(r, externalWebServiceResponse))), Times.Once);
        }

        [Theory]
        [InlineData(HttpStatusCode.BadRequest)]
        [InlineData(HttpStatusCode.Unauthorized)]
        [InlineData(HttpStatusCode.Forbidden)]
        [InlineData(HttpStatusCode.NotFound)]
        [InlineData(HttpStatusCode.TooManyRequests)]
        [InlineData(HttpStatusCode.UnprocessableEntity)]
        public void SetCustomFieldValueTest_LogsErrors(HttpStatusCode statusCode)
        {
            ActiveCampaignCustomFieldValue customFieldValue = new ActiveCampaignCustomFieldValue
            {
                Contact = "1",
                Field = "2",
                Value = "TestValue"
            };

            ActiveCampaignExternalIntegration externalIntegration = GetTestActiveCampaignExternalIntegration();
            ActiveCampaignSetCustomFieldValueRequest setCustomFieldValueRequest = new ActiveCampaignSetCustomFieldValueRequest
            {
                FieldValue = customFieldValue
            };

            string setCustomFieldValueRequestJson = JsonConvert.SerializeObject(setCustomFieldValueRequest);

            var createContactResponse = new ActiveCampaignCreateContactResponse
            {
                Errors = new ActiveCampaignError[]
                {
                    new ActiveCampaignError
                    {
                        Title = "Error from service",
                        Detail = string.Empty,
                        Code = "error"
                    }
                }
            };

            var externalWebServiceResponse = new ExternalWebServiceResponse
            {
                Content = JsonConvert.SerializeObject(createContactResponse),
                StatusCode = (int)statusCode,
                IsSuccessStatusCode = false
            };

            ExternalWebServiceRequest externalWebServiceRequest = GetTestExternalWebServiceRequest(externalIntegration, setCustomFieldValueRequest, "fieldValues");

            var service = GetActiveCampaignService(out Mock<IExternalIntegrationService> mockExternalIntegrationService, out Mock<IExternalWebServiceRepository> mockExternalWebServiceRepository, out Mock<IConfigurationService> mockConfigurationService, out Mock<ILoggingService> mockLoggingService, out Mock<ICustomFieldValuesMapperFactory> mockCustomFieldValuesMapperFactory, out Mock<IActiveCampaignInstitututionCustomFieldsRepository> mockActiveCampaignInstitututionCustomFieldsRepository);

            mockExternalIntegrationService.Setup(s => s.GetExternalIntegrationById(externalIntegration.ExternalIntegrationId)).Returns(externalIntegration);
            mockExternalWebServiceRepository.Setup(s => s.PostAsync(It.Is<ExternalWebServiceRequest>(r => TestHelper.Compare(r, externalWebServiceRequest)))).Returns(Task.FromResult(externalWebServiceResponse));

            try
            {
                service.SetCustomFieldValue(externalIntegration.ExternalIntegrationId, customFieldValue);
            }
            catch (Exception) { }

            mockLoggingService.Verify(s => s.LogMessage(LogCategory.Error, $"{nameof(ActiveCampaignService)} {nameof(ActiveCampaignService.SetCustomFieldValue)} failed: {JsonConvert.SerializeObject(externalWebServiceResponse)}"), Times.Once);
        }

        private ActiveCampaignExternalIntegration GetTestActiveCampaignExternalIntegration()
        {
            return new ActiveCampaignExternalIntegration
            {
                ExternalIntegrationId = 1,
                InstitutionId = 2,
                APIKey = "056bb78feeedb660adebca9f53f81e31c612ac1ac7b4c99e79494d71725d01ca8ca1caf6",
                AccountName = "TestSchool"
            };
        }

        private ActiveCampaignCreateContactRequest GetTestActiveCampaignCreateContactRequest(Lead lead)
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

        private ExternalWebServiceRequest GetTestExternalWebServiceRequest(ActiveCampaignExternalIntegration externalIntegration, object request, string endpoint)
        {
            var settings = new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            };

            return new ExternalWebServiceRequest
            {
                URL = string.Format(_baseApiUrl, externalIntegration.AccountName, endpoint),
                Content = JsonConvert.SerializeObject(request, settings),
                AuthorizationHeader = new KeyValuePair<string, string>("Api-Token", externalIntegration.APIKey)
            };
        }

        private ActiveCampaignService GetActiveCampaignService(
            out Mock<IExternalIntegrationService> mockExternalIntegrationService,
            out Mock<IExternalWebServiceRepository> mockExternalWebServiceRepository,
            out Mock<IConfigurationService> mockConfigurationService,
            out Mock<ILoggingService> mockLoggingService,
            out Mock<ICustomFieldValuesMapperFactory> mockCustomFieldValuesMapperFactory,
            out Mock<IActiveCampaignInstitututionCustomFieldsRepository> mockActiveCampaignInstitututionCustomFieldsRepository)
        {
            mockExternalIntegrationService = new Mock<IExternalIntegrationService>();

            mockExternalWebServiceRepository = new Mock<IExternalWebServiceRepository>();

            mockConfigurationService = new Mock<IConfigurationService>();
            mockConfigurationService.Setup(s => s.ActiveCampaignAPIUrl).Returns(_baseApiUrl);

            mockLoggingService = new Mock<ILoggingService>();

            mockCustomFieldValuesMapperFactory = new Mock<ICustomFieldValuesMapperFactory>();

            mockActiveCampaignInstitututionCustomFieldsRepository = new Mock<IActiveCampaignInstitututionCustomFieldsRepository>();

            return new ActiveCampaignService(mockExternalIntegrationService.Object, mockExternalWebServiceRepository.Object, mockConfigurationService.Object, mockLoggingService.Object, mockCustomFieldValuesMapperFactory.Object, mockActiveCampaignInstitututionCustomFieldsRepository.Object);
        }

        public static IEnumerable<object[]> GetInvalidExternalWebServiceResponses()
        {
            ExternalWebServiceResponse nullContentResponse = new ExternalWebServiceResponse
            {
                Content = null,
                StatusCode = (int)HttpStatusCode.OK,
                IsSuccessStatusCode = false
            };

            ExternalWebServiceResponse nullResponse = null;

            return new List<object[]>
            {
                new object[] { nullContentResponse },
                new object[] { nullResponse }
            };
        }
    }
}