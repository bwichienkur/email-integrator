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
    public class ExternalCorrespondentsController : ControllerBase
    {
        private readonly IExternalCorrespondentCreationService _createExternalCorrespondentService;
        private readonly IExternalCorrespondentService _externalCorrespondentService;
        private readonly NetCoreLogger _logger;

        public ExternalCorrespondentsController(IExternalCorrespondentCreationService createExternalCorrespondentService, IExternalCorrespondentService externalCorrespondentService, NetCoreLogger logger)
        {
            _createExternalCorrespondentService = createExternalCorrespondentService;
            _externalCorrespondentService = externalCorrespondentService;
            _logger = logger;
        }

        [HttpPost]
        public IActionResult Create(LeadDeliveredEvent[] events)
        {
            IActionResult response;

            try
            {
                LeadDeliveredEvent leadDeliveredEvent = events?.FirstOrDefault();
                bool successful = _createExternalCorrespondentService.CreateExternalCorrespondent(leadDeliveredEvent);
                int statusCode = successful ? StatusCodes.Status201Created : StatusCodes.Status200OK;
                response = StatusCode(statusCode, JsonConvert.SerializeObject(new { Successful = successful }));
            }
            catch (Exception ex)
            {
                string eventJson = JsonConvert.SerializeObject(events);
                _logger.LogException(ex, $"Controller: {nameof(ExternalCorrespondentsController)}, Method: {nameof(Create)}", eventJson);
                response = StatusCode(StatusCodes.Status500InternalServerError);
            }

            return response;
        }

        [HttpPost]
        public IActionResult Upsert(LeadDeliveredUpsertEvent[] events)
        {
            IActionResult response;

            try
            {
                LeadDeliveredUpsertEvent leadDeliveredEvent = events?.FirstOrDefault();
                bool successful = _externalCorrespondentService.UpsertExternalCorrespondent(leadDeliveredEvent);
                int statusCode = successful ? StatusCodes.Status201Created : StatusCodes.Status200OK;
                response = StatusCode(statusCode, JsonConvert.SerializeObject(new { Successful = successful }));
            }
            catch (Exception ex)
            {
                string eventJson = JsonConvert.SerializeObject(events);
                _logger.LogException(ex, $"Controller: {nameof(ExternalCorrespondentsController)}, Method: {nameof(Upsert)}", eventJson);
                response = StatusCode(StatusCodes.Status500InternalServerError);
            }

            return response;
        }

        [HttpPost]
        public IActionResult CreateEMS(EMSLeadEvent[] events)
        {
            IActionResult response;

            try
            {
                EMSLeadEvent emsLeadEvent = events?.FirstOrDefault();
                bool successful = _externalCorrespondentService.CreateEMSExternalCorrespondent(emsLeadEvent);
                int statusCode = successful ? StatusCodes.Status201Created : StatusCodes.Status200OK;
                response = StatusCode(statusCode, JsonConvert.SerializeObject(new { Successful = successful }));
            }
            catch (Exception ex)
            {
                string eventJson = JsonConvert.SerializeObject(events);
                _logger.LogException(ex, $"Controller: {nameof(ExternalCorrespondentsController)}, Method: {nameof(CreateEMS)}", eventJson);
                response = StatusCode(StatusCodes.Status500InternalServerError);
            }

            return response;
        }

        [HttpPost]
        public IActionResult UpdateEMS(EMSLeadEvent[] events)
        {
            IActionResult response;

            try
            {
                EMSLeadEvent emsLeadEvent = events?.FirstOrDefault();
                bool successful = _externalCorrespondentService.UpdateEMSExternalCorrespondent(emsLeadEvent);
                int statusCode = successful ? StatusCodes.Status201Created : StatusCodes.Status200OK;
                response = StatusCode(statusCode, JsonConvert.SerializeObject(new { Successful = successful }));
            }
            catch (Exception ex)
            {
                string eventJson = JsonConvert.SerializeObject(events);
                _logger.LogException(ex, $"Controller: {nameof(ExternalCorrespondentsController)}, Method: {nameof(UpdateEMS)}", eventJson);
                response = StatusCode(StatusCodes.Status500InternalServerError);
            }

            return response;
        }

    }
}
