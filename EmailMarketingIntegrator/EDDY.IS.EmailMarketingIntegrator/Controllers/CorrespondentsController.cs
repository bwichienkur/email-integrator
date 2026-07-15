using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using EDDY.IS.NetCoreLogging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace EDDY.IS.EmailMarketingIntegrator.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CorrespondentsController : ControllerBase
    {
        private readonly ICorrespondentService _correspondentService;
        private readonly NetCoreLogger _logger;

        public CorrespondentsController(ICorrespondentService correspondentService, NetCoreLogger logger)
        {
            _correspondentService = correspondentService;
            _logger = logger;
        }

        [HttpPost]
        public IActionResult Create(ISLeadEvent[] leadEvents)
        {
            IActionResult response;

            try
            {
                ISLeadEvent leadEvent = leadEvents?.FirstOrDefault();
                bool successful = _correspondentService.CreateCorrespondent(leadEvent);
                int statusCode = successful ? StatusCodes.Status201Created : StatusCodes.Status200OK;
                response = StatusCode(statusCode, JsonConvert.SerializeObject(new { Successful = successful }));
            }
            catch (Exception ex)
            {
                string eventJson = JsonConvert.SerializeObject(leadEvents);
                _logger.LogException(ex, $"Controller: {nameof(CorrespondentsController)}, Method: {nameof(Create)}", eventJson);
                response = StatusCode(StatusCodes.Status500InternalServerError);
            }

            return response;
        }

        [HttpPost]
        public IActionResult StageListSubscriptions(CorrespondentEvent[] correspondentEvents)
        {
            IActionResult response;

            try
            {
                CorrespondentEvent correspondentEvent = correspondentEvents?.FirstOrDefault();
                bool successful = _correspondentService.StageCorrespondentSubscriptions(correspondentEvent);
                int statusCode = successful ? StatusCodes.Status200OK : StatusCodes.Status500InternalServerError;
                response = StatusCode(statusCode, JsonConvert.SerializeObject(new { Successful = successful }));
            }
            catch (Exception ex)
            {
                string eventJson = JsonConvert.SerializeObject(correspondentEvents);
                _logger.LogException(ex, $"Controller: {nameof(CorrespondentsController)}, Method: {nameof(StageListSubscriptions)}", eventJson);
                response = StatusCode(StatusCodes.Status500InternalServerError);
            }

            return response;
        }

        [HttpPost]
        public IActionResult SubscribeToList(ListSubscriptionStagedEvent[] listSubscriptionStagedEvents)
        {
            IActionResult response;

            try
            {
                ListSubscriptionStagedEvent listSubscriptionStagedEvent = listSubscriptionStagedEvents?.FirstOrDefault();
                bool successful = _correspondentService.AddCorrespondentToList(listSubscriptionStagedEvent);
                int statusCode = successful ? StatusCodes.Status200OK : StatusCodes.Status500InternalServerError;
                response = StatusCode(statusCode, JsonConvert.SerializeObject(new { Successful = successful }));
            }
            catch (Exception ex)
            {
                string eventJson = JsonConvert.SerializeObject(listSubscriptionStagedEvents);
                _logger.LogException(ex, $"Controller: {nameof(CorrespondentsController)}, Method: {nameof(SubscribeToList)}", eventJson);
                response = StatusCode(StatusCodes.Status500InternalServerError);
            }

            return response;
        }

        [HttpPost]
        public IActionResult StageCustomFieldValues(SubscribedToListEvent[] subscribedToListEvents)
        {
            IActionResult response;

            try
            {
                SubscribedToListEvent subscribedToListEvent = subscribedToListEvents?.FirstOrDefault();
                bool successful = _correspondentService.StageCorrespondentCustomFieldValues(subscribedToListEvent);
                int statusCode = successful ? StatusCodes.Status200OK : StatusCodes.Status500InternalServerError;
                response = StatusCode(statusCode, JsonConvert.SerializeObject(new { Successful = successful }));
            }
            catch (Exception ex)
            {
                string eventJson = JsonConvert.SerializeObject(subscribedToListEvents);
                _logger.LogException(ex, $"Controller: {nameof(CorrespondentsController)}, Method: {nameof(StageCustomFieldValues)}", eventJson);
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
                bool successful = _correspondentService.SetCorrespondentCustomFieldValue(customFieldValueStagedEvent);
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
    }
}
