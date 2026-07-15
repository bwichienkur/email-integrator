using EDDY.IS.EmailMarketingIntegrator.Core.Entities;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Test
{
    public class TestHelper
    {
        public static bool Compare(object a, object b)
        {
            var settings = new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
            };

            return JsonConvert.SerializeObject(a, settings) == JsonConvert.SerializeObject(b, settings);
        }

        public static Lead GetTestLead()
        {
            return new Lead
            {
                LeadId = 1234,
                ISLeadId = 5678,
                FirstName = "test",
                LastName = "tester",
                Email = "test@test.com",
                Phone1 = "5616356641",
                InstitutionId = 2
            };
        }
    }
}
