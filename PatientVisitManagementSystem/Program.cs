
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using PatientVisitManagementSystem.ApplicationLayer.IServicesInterfaces;
using PatientVisitManagementSystem.ApplicationLayer.Services;
using PatientVisitManagementSystem.DomainLayer.Interfaces;
using PatientVisitManagementSystem.InfraStructureLayer.Data.Context;
using PatientVisitManagementSystem.InfraStructureLayer.Data.IUnitOfWorkImplementation;
using Microsoft.Extensions.Configuration;

namespace PatientVisitManagementSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<PatientVisitDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("con1")));
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IPatientService,PatientService>();
            builder.Services.AddScoped<IVisitService,VisitService>();
            builder.Services.AddScoped<IBillingService,BillingService>();
            builder.Services.AddScoped<IAnalyticService,AnalyticsService>();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
