using AutoMapper;
using EnterpriseWPFApp.Application.MappingProfiles;
using EnterpriseWPFApp.Application.Services;
using EnterpriseWPFApp.Infrastructure.NHibernate;
using EnterpriseWPFApp.Infrastructure.Repositories;
using EnterpriseWPFApp.Infrastructure.UnitOfWork;  // ✅ PROPER NAMESPACE IMPORT
using EnterpriseWPFApp.Presentation.ViewModels;
using EnterpriseWPFApp.Shared.Logging;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Windows;

namespace EnterpriseWPFApp
{
    /// <summary>
    /// Application entry point class that manages application lifecycle, 
    /// dependency injection configuration, and resource initialization.
    /// 
    /// DESIGN PATTERNS USED:
    /// - Dependency Injection Pattern: Uses Microsoft.Extensions.DependencyInjection for IoC container
    /// - Singleton Pattern: Logger and Mapper are registered as singletons (single instance for app lifetime)
    /// - Factory Pattern: NHibernateSessionFactory creates database session instances
    /// - Service Locator Pattern: ServiceProvider resolves dependencies at runtime
    /// 
    /// SOLID PRINCIPLES APPLIED:
    /// - Single Responsibility: App class only manages application lifecycle and DI setup
    /// - Dependency Inversion: Depends on interfaces (ILogger, IUnitOfWork, IEmployeeService) not concrete classes
    /// - Inversion of Control: Delegates object creation to DI container instead of creating directly
    /// </summary>
    public partial class App : System.Windows.Application
    {
        // Holds reference to the Dependency Injection container (Microsoft.Extensions.DependencyInjection)
        // Nullable to allow graceful cleanup during application shutdown
        private ServiceProvider? _serviceProvider;

        /// <summary>
        /// Lifecycle event fired when the application starts.
        /// Initializes all dependencies and displays the main window.
        /// 
        /// PATTERN: Template Method Pattern - Base class defines skeleton, subclass fills in details
        /// </summary>
        protected override void OnStartup(StartupEventArgs e)
        {
            // Call base implementation to perform default WPF startup tasks
            base.OnStartup(e);

            try
            {
                // PRINCIPLE: Single Responsibility - Separation of concerns
                // Each step is responsible for one thing: getting config, setting up DI, showing UI

                // ============================================
                // STEP 1: Read Configuration from App.config
                // ============================================
                // ConfigurationManager reads connection string from App.config
                // Nullable coalescing operator (??) provides fallback if config is missing
                // PATTERN: Configuration Pattern - Externalize configuration from code
                var connectionString = ConfigurationManager.ConnectionStrings["OracleConnection"]?.ConnectionString
                    ?? "Data Source=YOUR_ORACLE_DB;User Id=YOUR_USER;Password=YOUR_PASSWORD;";

                // ============================================
                // STEP 2: Build Dependency Injection Container
                // ============================================
                // ServiceProvider contains all registered dependencies
                // ConfigureServices() encapsulates DI setup logic (Separation of Concerns)
                _serviceProvider = ConfigureServices(connectionString);

                // ============================================
                // STEP 3: Resolve MainWindow and Show
                // ============================================
                // GetRequiredService<T>() retrieves EmployeeViewModel from DI container
                // PATTERN: Service Locator Pattern - Retrieve services from container
                // This triggers the entire dependency graph resolution:
                // MainWindow -> EmployeeViewModel -> IEmployeeService -> IUnitOfWork -> ISession
                var mainWindow = new MainWindow(_serviceProvider.GetRequiredService<EmployeeViewModel>());
                
                // Display the main window to user
                mainWindow.Show();
            }
            catch (Exception ex)
            {
                // Centralized error handling for startup failures
                // PRINCIPLE: Single Responsibility - Error handling in one place
                MessageBox.Show($"Application startup error: {ex.Message}\n\n{ex.StackTrace}", "Error");
                Shutdown(); // Stop application if startup fails
            }
        }

        /// <summary>
        /// Configures all dependencies for the Dependency Injection container.
        /// This is the core of the IoC container setup.
        /// 
        /// PATTERN: Builder Pattern - Constructs complex DI configuration step by step
        /// PRINCIPLE: Open/Closed Principle - Easy to add new services without modifying existing code
        /// </summary>
        private ServiceProvider ConfigureServices(string connectionString)
        {
            // Create a new service collection (builder for DI container)
            // IServiceCollection is used to register services before building
            var services = new ServiceCollection();

            // ============================================
            // CONFIGURATION 1: LOGGING SERVICE
            // ============================================
            // AddSingleton: Creates ONE instance for entire application lifetime
            // PATTERN: Singleton Pattern - Single global logger instance
            // PRINCIPLE: Dependency Inversion - Depend on ILogger interface, not Logger concrete class
            // Benefits: Centralized logging, thread-safe, memory efficient
            services.AddSingleton<ILogger>(new Logger());

            // ============================================
            // CONFIGURATION 2: DATABASE & ORM SETUP
            // ============================================
            try
            {
                // PATTERN: Factory Pattern - NHibernateSessionFactory creates SessionFactory
                // PRINCIPLE: Single Responsibility - SessionFactory focuses only on session creation
                var sessionFactory = NHibernateSessionFactory.GetSessionFactory(connectionString);
                
                // AddScoped: Creates NEW instance per HTTP request (or per dependency scope in desktop app)
                // PATTERN: Factory Pattern - Lambda creates session instances on demand
                // PRINCIPLE: Resource Management - Each scope gets fresh session, proper cleanup on dispose
                services.AddScoped(sp => sessionFactory.OpenSession());
            }
            catch (Exception ex)
            {
                // Centralized database configuration error handling
                MessageBox.Show($"Database configuration error: {ex.Message}", "NHibernate Error");
                throw;
            }

            // ============================================
            // CONFIGURATION 3: UNIT OF WORK & REPOSITORIES
            // ============================================
            // AddScoped: One instance per scope (per operation/request)
            // PATTERN: Unit of Work Pattern - Manages all repositories together in one transaction
            // PRINCIPLE: Dependency Inversion - Depend on IUnitOfWork interface
            // ✅ FIX: Reference the concrete class directly since namespace is already imported
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            
            // PATTERN: Repository Pattern - Abstracts data access logic
            // PRINCIPLE: Dependency Inversion - Depend on IEmployeeRepository, not concrete EmployeeRepository
            // PRINCIPLE: Single Responsibility - Repository only handles employee data access
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();

            // ============================================
            // CONFIGURATION 4: BUSINESS LOGIC SERVICES
            // ============================================
            // AddScoped: One instance per scope
            // PATTERN: Service Locator Pattern + Dependency Injection Pattern
            // PRINCIPLE: Dependency Inversion - IEmployeeService interface injected into consumers
            // PRINCIPLE: Single Responsibility - EmployeeService only handles employee business logic
            // Dependencies automatically injected: IUnitOfWork, IMapper, ILogger
            services.AddScoped<IEmployeeService, EmployeeService>();

            // ============================================
            // CONFIGURATION 5: OBJECT MAPPING (DTO ↔ Entity)
            // ============================================
            // MapperConfiguration: Sets up AutoMapper with profile configuration
            // PATTERN: Strategy Pattern - MapFrom() strategies define how to map properties
            // PRINCIPLE: Single Responsibility - MappingProfile only handles entity-to-DTO mapping
            var mapperConfig = new MapperConfiguration(cfg =>
            {
                // Load mapping profile from separate class (Separation of Concerns)
                cfg.AddProfile<MappingProfile>();
            });
            
            // AddSingleton: One mapper instance for entire application
            // PATTERN: Singleton Pattern - Mapper is thread-safe and stateless
            // Benefit: Performance - Mapper compiled only once, reused everywhere
            services.AddSingleton(mapperConfig.CreateMapper());

            // ============================================
            // CONFIGURATION 6: PRESENTATION LAYER (MVVM)
            // ============================================
            // AddScoped: New ViewModel instance per scope
            // PATTERN: MVVM Pattern - ViewModel encapsulates presentation logic
            // PRINCIPLE: Dependency Inversion - ViewModel depends on IEmployeeService (abstraction)
            // Dependencies automatically injected: IEmployeeService, ILogger
            services.AddScoped<EmployeeViewModel>();

            // ============================================
            // BUILD & RETURN DEPENDENCY INJECTION CONTAINER
            // ============================================
            // BuildServiceProvider(): Finalizes configuration and creates the container
            // Returns ServiceProvider that can now resolve any registered service
            // PATTERN: Builder Pattern - Finalized after all registrations
            return services.BuildServiceProvider();
        }

        /// <summary>
        /// Lifecycle event fired when application is closing.
        /// Performs cleanup of resources (database connections, file handles, etc.)
        /// 
        /// PATTERN: Template Method Pattern - Base class defines structure
        /// PRINCIPLE: Single Responsibility - Only handles resource cleanup
        /// </summary>
        protected override void OnExit(ExitEventArgs e)
        {
            // ============================================
            // CLEANUP 1: DISPOSE DEPENDENCY INJECTION CONTAINER
            // ============================================
            // Disposing ServiceProvider triggers Dispose() on all IDisposable services
            // This cascades cleanup through: Repositories -> UnitOfWork -> NHibernate Sessions -> Database connections
            // PATTERN: Dispose Pattern - Proper resource cleanup
            // PRINCIPLE: Resource Management - Ensures no resource leaks
            _serviceProvider?.Dispose();

            // ============================================
            // CLEANUP 2: SHUTDOWN DATABASE SESSION FACTORY
            // ============================================
            // Gracefully shuts down NHibernate SessionFactory
            // Closes database connection pool and releases resources
            // PATTERN: Factory Pattern - Factory manages lifecycle
            NHibernateSessionFactory.Shutdown();

            // Call base implementation to complete application shutdown
            base.OnExit(e);
        }
    }
}
