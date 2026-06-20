using AutoMapper;
using EnterpriseWPFApp.Application.MappingProfiles;
using EnterpriseWPFApp.Application.Services;
using EnterpriseWPFApp.Infrastructure.NHibernate;
using EnterpriseWPFApp.Infrastructure.Repositories;
using EnterpriseWPFApp.Infrastructure.UnitOfWork;
using EnterpriseWPFApp.Presentation.ViewModels;
using EnterpriseWPFApp.Shared.Logging;
using Microsoft.Extensions.DependencyInjection;
using NHibernate;
using System;

namespace EnterpriseWPFApp.Presentation.Infrastructure
{
    public static class ServiceProvider
    {
        private static IServiceCollection _services;

        public static IServiceProvider ConfigureServices(string connectionString)
        {
            _services = new ServiceCollection();

            // Logging
            _services.AddSingleton<ILogger>(new Logger());

            // NHibernate
            var sessionFactory = NHibernateSessionFactory.GetSessionFactory(connectionString);
            _services.AddScoped(sp => sessionFactory.OpenSession());

            // Unit of Work & Repositories
            //_services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();
            _services.AddScoped<IUnitOfWork, EnterpriseWPFApp.Infrastructure.UnitOfWork.UnitOfWork>();
            _services.AddScoped<IEmployeeRepository, EmployeeRepository>();

            // Services
            _services.AddScoped<IEmployeeService, EmployeeService>();

            // AutoMapper
            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            });
            _services.AddSingleton(mapperConfig.CreateMapper());

            // ViewModels
            _services.AddScoped<EmployeeViewModel>();

            return _services.BuildServiceProvider();
        }
    }
}