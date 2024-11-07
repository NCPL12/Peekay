using Gama_WebAPI.Repository;
using Gama_WebAPI.Repository.Interface;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace GamaWebAPI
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

            services.AddControllers();
            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());            
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "GamaWebAPI", Version = "v1" });
            });

            services.AddControllers().AddNewtonsoftJson();
            services.AddControllers().AddNewtonsoftJson(x => x.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore);

            ConfigureDependencies(services);
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "GamaWebAPI v1"));
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }

        public void ConfigureDependencies(IServiceCollection services)
        {
            services.AddScoped<ICompanyRepository, CompanyRepository>();
            services.AddScoped<IFilmStockReportRowRepository, FilmStockReportRowRepository>();
            services.AddScoped<IFoundryRepository, FoundryRepository>();
            services.AddScoped<IFilmConsumptionReportRowRepository, FilmConsumptionReportRowRepository>();
            services.AddScoped<IRetakeReasonReportRowRepository, RetakeReasonReportRowRepository>();
            services.AddScoped<IChangeRepository, ChangeRepository>();
            services.AddScoped<IFixedPatternPerformanceRowRepository, FixedPatternPerformanceRowRepository>();
            services.AddScoped<IRTStatusReportRowRepository, RTStatusReportRowRepository>();
            services.AddScoped<IShiftWisePerformanceRowRepository, ShiftWisePerformanceRowRepository>();
            services.AddScoped<ICoverageRepository, CoverageRepository>();
            services.AddScoped<IAcceptanceAsPerRepository, AcceptanceAsPerRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IEnergyRepository, EnergyRepository>();
            services.AddScoped<IFilmSizeRepository, FilmSizeRepository>();
            services.AddScoped<IObservationRepository, ObservationRepository>();
            services.AddScoped<IProcedureReferenceRepository, ProcedureReferenceRepository>();
            services.AddScoped<IRetakeReasonRepository, RetakeReasonRepository>();
            services.AddScoped<ISpecificationRepository, SpecificationRepository>();
            services.AddScoped<IThicknessRangeForEnergyRepository, ThicknessRangeForEnergyRepository>();
            services.AddScoped<IWelderRepository, WelderRepository>();
            services.AddScoped<ITechnicianRepository, TechnicianRepository>();
            services.AddScoped<IFixedPatternRepository, FixedPatternRepository>();
            services.AddScoped<IFilmTransactionRepository, FilmTransactionRepository>();
            services.AddScoped<IDirectionRepository, DirectionRepository>();
            services.AddScoped<IRGReportRepository, RGReportRepository>();
            services.AddScoped<IFixedPatternTemplateRepository, FixedPatternTemplateRepository>();
            services.AddScoped<IShiftRepository, ShiftRepository>();
            services.AddScoped<IRemarkRepository,RemarkRepository >();
            services.AddScoped<IRGReportRowTypeRepository, RGReportRowTypeRepository>();
            services.AddScoped<IRGStatusRepository, RGStatusRepository>();
            services.AddScoped<IUploadedFileRepository, UploadedFileRepository>();
            services.AddScoped<IUserManagerRepository, UserManagerRepository>();
        }
    }
}
