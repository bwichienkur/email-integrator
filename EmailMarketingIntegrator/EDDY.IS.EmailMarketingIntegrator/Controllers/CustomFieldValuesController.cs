using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using EDDY.IS.NetCoreLogging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace EDDY.IS.EmailMarketingIntegrator.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CustomFieldValuesController : ControllerBase
    {
        private readonly ICustomFieldValueStagingService _customFieldValueStagingService;
        private readonly ICustomFieldValueCreationService _customFieldValueCreationService;
        private readonly NetCoreLogger _logger;

        public CustomFieldValuesController(ICustomFieldValueStagingService customFieldValueStagingService, ICustomFieldValueCreationService customFieldValueCreationService, NetCoreLogger logger)
        {
            _customFieldValueStagingService = customFieldValueStagingService;
            _customFieldValueCreationService = customFieldValueCreationService;
            _logger = logger;
        }

        [HttpPost]
        public IActionResult StageCustomFieldValues(InternalCorrespondentCreatedEvent[] correspondentCreatedEvents)
        {
            IActionResult response;

            try
            {
                InternalCorrespondentCreatedEvent correspondentCreatedEvent = correspondentCreatedEvents?.FirstOrDefault();
                bool successful = _customFieldValueStagingService.StageCustomFieldValues(correspondentCreatedEvent);
                int statusCode = successful ? StatusCodes.Status200OK : StatusCodes.Status500InternalServerError;
                response = StatusCode(statusCode, JsonConvert.SerializeObject(new { Successful = successful }));
            }
            catch (Exception ex)
            {
                string eventJson = JsonConvert.SerializeObject(correspondentCreatedEvents);
                _logger.LogException(ex, $"Controller: {nameof(CustomFieldValuesController)}, Method: {nameof(StageCustomFieldValues)}", eventJson);
                response = StatusCode(StatusCodes.Status500InternalServerError);
            }

            return response;
        }

        [HttpPost]
        public IActionResult SetCustomFieldValue(CustomFieldValueStagedEvent[] customFieldValueStagedEvents)
        {
            IActionResult response;

            try
            {
                CustomFieldValueStagedEvent customFieldValueStagedEvent = customFieldValueStagedEvents?.FirstOrDefault();
                bool successful = _customFieldValueCreationService.SetCustomFieldValue(customFieldValueStagedEvent);
                int statusCode = successful ? StatusCodes.Status201Created : StatusCodes.Status500InternalServerError;
                response = StatusCode(statusCode, JsonConvert.SerializeObject(new { Successful = successful }));
            }
            catch (Exception ex)
            {
                string eventJson = JsonConvert.SerializeObject(customFieldValueStagedEvents);
                _logger.LogException(ex, $"Controller: {nameof(CorrespondentsController)}, Method: {nameof(StageCustomFieldValues)}", eventJson);
                response = StatusCode(StatusCodes.Status500InternalServerError);
            }

            return response;
        }

        /// <summary>
        /// Endpoint for sending all the custom fields for a contact in one request
        /// </summary>
        /// <param name="smcfvEvents"></param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult SetMultipleCustomFieldValues(SetMultipleCustomFieldValuesEvent[] smcfvEvents)
        {
            IActionResult response;

            try
            {
                SetMultipleCustomFieldValuesEvent smcfvEvent = smcfvEvents?.FirstOrDefault();
                bool successful = _customFieldValueCreationService.SetMultipleCustomFieldValues(smcfvEvent);
                int statusCode = successful ? StatusCodes.Status201Created : StatusCodes.Status500InternalServerError;
                response = StatusCode(statusCode, JsonConvert.SerializeObject(new { Successful = successful }));
            }
            catch (Exception ex)
            {
                string eventJson = JsonConvert.SerializeObject(smcfvEvents);
                _logger.LogException(ex, $"Controller: {nameof(CorrespondentsController)}, Method: {nameof(SetMultipleCustomFieldValues)}", eventJson);
                response = StatusCode(StatusCodes.Status500InternalServerError);
            }

            return response;
        }
    }
}
