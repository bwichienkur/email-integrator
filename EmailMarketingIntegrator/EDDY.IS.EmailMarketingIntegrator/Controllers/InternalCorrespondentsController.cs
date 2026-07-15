using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using EDDY.IS.NetCoreLogging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EDDY.IS.EmailMarketingIntegrator.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class InternalCorrespondentsController : ControllerBase
    {
        private readonly IInternalCorrespondentCreationService _createInternalCorrespondentService;
        private readonly NetCoreLogger _logger;
        public InternalCorrespondentsController(IInternalCorrespondentCreationService createInternalCorrespondentService, NetCoreLogger logger)
        {
            _createInternalCorrespondentService = createInternalCorrespondentService;
            _logger = logger;
        }

        [HttpPost]
        public IActionResult Create(ExternalCorrespondentCreatedEvent[] events)
        {
            IActionResult response;

            try
            {
                ExternalCorrespondentCreatedEvent externalCorrespondentCreatedEvent = events?.FirstOrDefault();
                bool successful = _createInternalCorrespondentService.CreateInternalCorrespondent(externalCorrespondentCreatedEvent);
                int statusCode = successful ? StatusCodes.Status201Created : StatusCodes.Status500InternalServerError;
                response = StatusCode(statusCode, JsonConvert.SerializeObject(new { Successful = successful }));
            }
            catch (Exception ex)
            {
                string eventJson = JsonConvert.SerializeObject(events);
                _logger.LogException(ex, $"Controller: {nameof(InternalCorrespondentsController)}, Method: {nameof(Create)}", eventJson);
                response = StatusCode(StatusCodes.Status500InternalServerError);
            }

            return response;
        }

        [HttpPost]
        public IActionResult CreateEMS(EMSExternalCorrespondentCreatedEvent[] events)
        {
            IActionResult response;

            try
            {
                EMSExternalCorrespondentCreatedEvent externalCorrespondentCreatedEvent = events?.FirstOrDefault();
                bool successful = _createInternalCorrespondentService.CreateEMSInternalCorrespondent(externalCorrespondentCreatedEvent);
                int statusCode = successful ? StatusCodes.Status201Created : StatusCodes.Status500InternalServerError;
                response = StatusCode(statusCode, JsonConvert.SerializeObject(new { Successful = successful }));
            }
            catch (Exception ex)
            {
                string eventJson = JsonConvert.SerializeObject(events);
                _logger.LogException(ex, $"Controller: {nameof(InternalCorrespondentsController)}, Method: {nameof(CreateEMS)}", eventJson);
                response = StatusCode(StatusCodes.Status500InternalServerError);
            }

            return response;
        }

    }
}
