using Xunit;
using EDDY.IS.EmailMarketingIntegrator.Core.Services;
using System;
using System.Collections.Generic;
using System.Text;
using Moq;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using EDDY.IS.EmailMarketingIntegrator.Core.Enums;
using Newtonsoft.Json;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Services.Tests
{
    public class LoggingServiceTests
    {
        [Theory]
        [InlineData(null, null)]
        [InlineData(" ", " ")]
        [InlineData("test", null)]
        [InlineData("test", " ")]
        [InlineData(null, "test")]
        [InlineData(" ", "test")]
        public void LogMessageTest_DoesntPassNullOrEmptyValuesToRepository(string logCategory, string message)
        {
            var mockLoggingRepository = new Mock<ILoggingRepository>();
            var service = new LoggingService(mockLoggingRepository.Object);

            service.LogMessage(logCategory, message);

            mockLoggingRepository.Verify(r => r.LogMessageAsync(logCategory, message), Times.Never);
        }

        [Fact]
        public void LogMessageTest_PassesValuesToRepository()
        {
            string logCategory = "TestCategory";
            string message = "TestMessage";

            var mockLoggingRepository = new Mock<ILoggingRepository>();
            var service = new LoggingService(mockLoggingRepository.Object);

            service.LogMessage(logCategory, message);

            mockLoggingRepository.Verify(r => r.LogMessageAsync(logCategory, message), Times.Once);
        }

        [Theory]
        [InlineData(null, null)]
        [InlineData(" ", " ")]
        [InlineData("test", null)]
        [InlineData("test", " ")]
        [InlineData(null, "test")]
        [InlineData(" ", "test")]
        public void LogMessageTest_DoesntPassNullOrEmptyValuesToRepository_WithRequestAndResponse(string logCategory, string message)
        {
            var request = new { Request = "TestRequest" };
            var response = new { Response = "TestResponse" };
            string requestJson = JsonConvert.SerializeObject(request);
            string responseJson = JsonConvert.SerializeObject(response);

            var mockLoggingRepository = new Mock<ILoggingRepository>();
            var service = new LoggingService(mockLoggingRepository.Object);

            service.LogMessage(logCategory, message);

            mockLoggingRepository.Verify(r => r.LogMessageAsync(logCategory, message, requestJson, responseJson), Times.Never);
        }

        [Fact]
        public void LogMessageTest_PassesValuesToRepository_WithRequestAndResponse()
        {
            string logCategory = "TestCategory";
            string message = "TestMessage";
            var request = new { Request = "TestRequest" };
            var response = new { Response = "TestResponse" };
            string requestJson = JsonConvert.SerializeObject(request);
            string responseJson = JsonConvert.SerializeObject(response);

            var mockLoggingRepository = new Mock<ILoggingRepository>();
            var service = new LoggingService(mockLoggingRepository.Object);

            service.LogMessage(logCategory, message, request, response);

            mockLoggingRepository.Verify(r => r.LogMessageAsync(logCategory, message, requestJson, responseJson), Times.Once);
        }

        [Fact]
        public void LogMessageTest_PassesValuesToRepository_WithNullRequestAndResponse()
        {
            string logCategory = "TestCategory";
            string message = "TestMessage";
            object request = null;
            object response = null;
            string requestJson = null;
            string responseJson = null;

            var mockLoggingRepository = new Mock<ILoggingRepository>();
            var service = new LoggingService(mockLoggingRepository.Object);

            service.LogMessage(logCategory, message, request, response);

            mockLoggingRepository.Verify(r => r.LogMessageAsync(logCategory, message, requestJson, responseJson), Times.Once);
        }

        [Fact]
        public void LogCategory_Trace()
        {
            Assert.Equal("Trace", LogCategory.Trace);
        }

        [Fact]
        public void LogCategory_Debug()
        {
            Assert.Equal("Debug", LogCategory.Debug);
        }

        [Fact]
        public void LogCategory_Info()
        {
            Assert.Equal("Info", LogCategory.Info);
        }

        [Fact]
        public void LogCategory_Warning()
        {
            Assert.Equal("Warning", LogCategory.Warning);
        }

        [Fact]
        public void LogCategory_Error()
        {
            Assert.Equal("Error", LogCategory.Error);
        }
    }
}