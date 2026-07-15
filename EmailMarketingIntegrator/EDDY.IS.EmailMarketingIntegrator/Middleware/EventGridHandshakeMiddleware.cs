using EDDY.IS.EmailMarketingIntegrator.Core.DTO.AzureEvents;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDDY.IS.EmailMarketingIntegrator.API.Middleware
{
    public class EventGridHandshakeMiddleware
    {
        private readonly RequestDelegate _next;

        public EventGridHandshakeMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            await ProcessHandshakeAsync(context);
        }

        private async Task ProcessHandshakeAsync(HttpContext context)
        {
            string json = await GetRequestJsonAsync(context);
            HandshakeEventData handshakeEventData = GetHandshakeEventDataFromRequestJson(json);
            string validationCode = handshakeEventData?.ValidationCode;

            if (validationCode is null)
                await ProceedToNextItemInMiddlewarePipelineAsync(context);
            else
                await WriteValidationResponseAsync(validationCode, context);
        }

        private async Task<string> GetRequestJsonAsync(HttpContext context)
        {
            context.Request.EnableBuffering();
            using (var streamReader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true))
            {
                string json = await streamReader.ReadToEndAsync();
                context.Request.Body.Position = 0;

                return json;
            };
        }

        private HandshakeEventData GetHandshakeEventDataFromRequestJson(string json)
        {
            HandshakeEvent[] handshakeEvents = JsonConvert.DeserializeObject<HandshakeEvent[]>(json);
            HandshakeEvent handshakeEvent = handshakeEvents?.FirstOrDefault();
            return handshakeEvent?.Data;
        }

        private async Task ProceedToNextItemInMiddlewarePipelineAsync(HttpContext context)
        {
            await _next(context);
        }

        private async Task WriteValidationResponseAsync(string validationCode, HttpContext context)
        {
            string validationResponse = JsonConvert.SerializeObject(new { ValidationResponse = validationCode });
            await context.Response.WriteAsync(validationResponse);
        }
    }
    

    public static class EventGridHandshakeMiddlewareExtensions
    {
        public static IApplicationBuilder UseEventGridHandshake(
            this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<EventGridHandshakeMiddleware>();
        }
    }
}
