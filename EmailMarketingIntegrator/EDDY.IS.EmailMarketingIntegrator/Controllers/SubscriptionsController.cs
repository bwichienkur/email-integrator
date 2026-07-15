using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using EDDY.IS.EmailMarketingIntegrator.Core.Services;
using EDDY.IS.NetCoreLogging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace EDDY.IS.EmailMarketingIntegrator.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class SubscriptionsController : ControllerBase
    {
        private readonly ISubscriptionStagingService _subscriptionStagingService;
        private readonly ISubscriptionService _subscriptionService;
        private readonly NetCoreLogger _logger;

        public SubscriptionsController(ISubscriptionStagingService subscriptionStagingService, ISubscriptionService subscriptionService, NetCoreLogger logger)
        {
            _subscriptionStagingService = subscriptionStagingService;
            _subscriptionService = subscriptionService;
            _logger = logger;
        }

        [HttpPost]
        public IActionResult StageListSubscriptions(InternalCorrespondentCreatedEvent[] correspondentCreatedEvents)
        {
            IActionResult response;

            try
            {
                InternalCorrespondentCreatedEvent correspondentCreatedEvent = correspondentCreatedEvents?.FirstOrDefault();
                bool successful = _subscriptionStagingService.StageSubscriptions(correspondentCreatedEvent);
                int statusCode = successful ? StatusCodes.Status200OK : StatusCodes.Status500InternalServerError;
                response = StatusCode(statusCode, JsonConvert.SerializeObject(new { Successful = successful }));
            }
            catch (Exception ex)
            {
                string eventJson = JsonConvert.SerializeObject(correspondentCreatedEvents);
                _logger.LogException(ex, $"Controller: {nameof(SubscriptionsController)}, Method: {nameof(StageListSubscriptions)}", eventJson);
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
                bool successful = _subscriptionService.SubscribeToList(listSubscriptionStagedEvent);
                int statusCode = successful ? StatusCodes.Status200OK : StatusCodes.Status500InternalServerError;
                response = StatusCode(statusCode, JsonConvert.SerializeObject(new { Successful = successful }));
            }
            catch (Exception ex)
            {
                string eventJson = JsonConvert.SerializeObject(listSubscriptionStagedEvents);
                _logger.LogException(ex, $"Controller: {nameof(SubscriptionsController)}, Method: {nameof(SubscribeToList)}", eventJson);
                response = StatusCode(StatusCodes.Status500InternalServerError);
            }

            return response;
        }

        [HttpPost]
        public IActionResult UnsubscribeByEMSLeadId(UnsubscribeByEMSLeadIdEvent[] unsubscribeByEMSLeadIdEvents)
        {
            IActionResult response;

            try
            {
                UnsubscribeByEMSLeadIdEvent unsubscribeByEMSLeadIdEvent = unsubscribeByEMSLeadIdEvents?.FirstOrDefault();
                bool successful = _subscriptionService.UnsubscribeByEMSLeadId(unsubscribeByEMSLeadIdEvent);
                int statusCode = successful ? StatusCodes.Status200OK : StatusCodes.Status500InternalServerError;
                response = StatusCode(statusCode, JsonConvert.SerializeObject(new { Successful = successful }));
            }
            catch (Exception ex)
            {
                string eventJson = JsonConvert.SerializeObject(unsubscribeByEMSLeadIdEvents);
                _logger.LogException(ex, $"Controller: {nameof(SubscriptionsController)}, Method: {nameof(UnsubscribeByEMSLeadId)}", eventJson);
                response = StatusCode(StatusCodes.Status500InternalServerError);
            }

            return response;
        }
    }
}
