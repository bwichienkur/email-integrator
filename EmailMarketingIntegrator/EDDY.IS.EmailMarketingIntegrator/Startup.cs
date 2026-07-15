using EDDY.IS.EmailMarketingIntegrator.API.Middleware;
using EDDY.IS.EmailMarketingIntegrator.Core.Factories;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Factories;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Services;
using EDDY.IS.EmailMarketingIntegrator.Core.Services;
using EDDY.IS.EmailMarketingIntegrator.Data.Context;
using EDDY.IS.EmailMarketingIntegrator.Data.Repositories;
using EDDY.IS.NetCoreLogging;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi;

namespace EDDY.IS.EmailMarketingIntegrator.API
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            string emsConnectionString = Configuration.GetConnectionString(AppSettingKeys.EMSConnectionString);
            services.AddDbContext<EMSContext>((options) => options.UseSqlServer(emsConnectionString), ServiceLifetime.Transient);

            services.AddControllers();
            services.AddHttpClient();

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Email Integrator API",
                    Version = "v1",
                    Description = "Integrating Leads With External Emails Providers"
                });
            });
            ConfigureDependencies(services);
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();

            app.UseSwagger();

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Email Integrator API V1");
                c.RoutePrefix = string.Empty; // Serves Swagger UI at application root
            });

            app.UseRouting();

            app.UseAuthorization();

            app.UseEventGridHandshake();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }

        private void ConfigureDependencies(IServiceCollection services)
        {
            string eddyLoggingConnectionString = Configuration.GetConnectionString(AppSettingKeys.EddyLoggingConnectionString);
            string applicationName = "EmailIntegrator";
            services.AddScoped(provider => new NetCoreLogger(eddyLoggingConnectionString, applicationName));

            services.AddScoped<ICorrespondentService, CorrespondentService>();
            services.AddScoped<IInternalCorrespondentRetrievalService, InternalCorrespondentRetrievalService>();
            services.AddScoped<IExternalCorrespondentCreationService, ExternalCorrespondentCreationService>();
            services.AddScoped<IInternalCorrespondentCreationService, InternalCorrespondentCreationService>();
            services.AddScoped<ISubscriptionStagingService, SubscriptionStagingService>();
            services.AddScoped<ISubscriptionService, SubscriptionService>();
            services.AddScoped<ICustomFieldValueStagingService, CustomFieldValueStagingService>();
            services.AddScoped<ICustomFieldValueCreationService, CustomFieldValueCreationService>();
            services.AddScoped<ILeadService, LeadService>();
            services.AddScoped<IExternalIntegrationService, ActiveCampaignExternalIntegrationService>();
            services.AddScoped<IActiveCampaignService, ActiveCampaignService>();
            services.AddScoped<ICorrespondentRepository, CorrespondentRepository>();
            services.AddScoped<ILeadRepository, LeadRepository>();
            services.AddScoped<IExternalIntegrationRepository, ActiveCampaignExternalIntegrationRepository>();
            services.AddScoped<IExternalWebServiceRepository, ExternalWebServiceRepository>();
            services.AddScoped<IConfigurationService, ConfigurationService>();
            services.AddScoped<ILoggingService, LoggingService>();
            services.AddScoped<ILoggingRepository, LoggingRepository>();
            services.AddScoped<IExternalIntegrationListService, ExternalIntegrationListService>();
            services.AddScoped<IExternalIntegrationListRepository, ExternalIntegrationListRepository>();
            services.AddScoped<ICustomFieldValuesMapperFactory, CustomFieldValuesMapperFactory>();
            services.AddScoped<IActiveCampaignInstitututionCustomFieldsRepository, ActiveCampaignInstitututionCustomFieldsRepository>();
            services.AddScoped<IEventGridService, EventGridService>();
            services.AddScoped<IExternalCorrespondentService, ExternalCorrespondentService>();
            services.AddScoped<IGenericRepository, GenericRepository>();
            services.AddScoped<IInternalCorrespondentService, InternalCorrespondentService>();
        }
    }
}
