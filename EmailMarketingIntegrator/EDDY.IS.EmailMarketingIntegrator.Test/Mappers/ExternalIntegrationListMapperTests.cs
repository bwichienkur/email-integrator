using Xunit;
using EDDY.IS.EmailMarketingIntegrator.Data.Mappers;
using System;
using System.Collections.Generic;
using System.Text;
using FluentAssertions;
using EDDY.IS.EmailMarketingIntegrator.Core.Entities;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Mappers.Tests
{
    public class ExternalIntegrationListMapperTests
    {
        [Fact]
        public void MapTest_NullInput()
        {
            List<Context.ExternalIntegrationList> contextLists = null;
            var mapper = new ExternalIntegrationListMapper();

            var lists = mapper.Map(contextLists);

            lists.Should().BeEquivalentTo(new List<ExternalIntegrationList>());
        }

        [Fact]
        public void MapTest()
        {
            List<Context.ExternalIntegrationList> contextLists = new List<Context.ExternalIntegrationList>
            {
                new Context.ExternalIntegrationList
                {
                    ExternalIntegrationId = 1,
                    ExternalListId = 1
                },
                new Context.ExternalIntegrationList
                {
                    ExternalIntegrationId = 1,
                    ExternalListId = 2
                }
            };

            List<ExternalIntegrationList> expectedResult = new List<ExternalIntegrationList>
            {
                new ExternalIntegrationList
                {
                    ExternalIntegrationId = 1,
                    ExternalListId = 1
                },
                new ExternalIntegrationList
                {
                    ExternalIntegrationId = 1,
                    ExternalListId = 2
                }
            };

            var mapper = new ExternalIntegrationListMapper();

            var lists = mapper.Map(contextLists);

            lists.Should().BeEquivalentTo(expectedResult);
        }
    }
}