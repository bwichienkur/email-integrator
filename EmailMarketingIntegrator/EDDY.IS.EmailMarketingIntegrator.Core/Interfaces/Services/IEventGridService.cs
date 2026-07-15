using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services
{
    public interface IEventGridService
    {
        bool PushEvent(string eventTopic, string eventType, object eventData);
    }
}
