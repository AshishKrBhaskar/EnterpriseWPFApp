using NHibernate;
using NHibernate.Cfg;
using NHibernate.Dialect;
using NHibernate.Driver;
using System;

namespace EnterpriseWPFApp.Infrastructure.NHibernate
{
    /// <summary>
    /// Factory for creating and managing NHibernate SessionFactory.
    /// 
    /// DESIGN PATTERNS:
    /// - Factory Pattern: Creates SessionFactory and Session instances
    /// - Singleton Pattern: SessionFactory created once, reused throughout application
    /// - Thread-Safe Singleton: Double-checked locking ensures thread safety
    /// 
    /// SOLID PRINCIPLES:
    /// - Single Responsibility: Only manages NHibernate configuration
    /// - Dependency Inversion: Depends on NHibernate abstractions (ISessionFactory, ISession)
    /// </summary>
    public class NHibernateSessionFactory
    {
        // ============================================
        // STATIC SINGLETON INSTANCE
        // ============================================
        /// <summary>
        /// Static reference to SessionFactory (singleton).
        /// Created once, reused for entire application lifetime.
        /// Nullable because not created until first use.
        /// </summary>
        private static ISessionFactory? _sessionFactory;

        /// <summary>
        /// Lock object for thread-safe singleton creation.
        /// Prevents race conditions when multiple threads initialize simultaneously.
        /// PATTERN: Double-Checked Locking - Minimizes lock contention
        /// </summary>
        private static readonly object LockObject = new object();

        // ============================================
        // PUBLIC METHODS
        // ============================================
        /// <summary>
        /// Gets or creates the NHibernate SessionFactory.
        /// Thread-safe singleton pattern with double-checked locking.
        /// PATTERN: Singleton Pattern - Single instance for application lifetime
        /// PATTERN: Double-Checked Locking - Optimize lock acquisition
        /// </summary>
        public static ISessionFactory GetSessionFactory(string connectionString)
        {
            // STEP 1: Check if already created (no lock needed on subsequent calls)
            if (_sessionFactory == null)
            {
                // STEP 2: Only lock if need to create
                lock (LockObject)
                {
                    // STEP 3: Double-check inside lock (another thread might have created it)
                    if (_sessionFactory == null)
                    {
                        // STEP 4: Create SessionFactory
                        _sessionFactory = CreateSessionFactory(connectionString);
                    }
                }
            }
            return _sessionFactory;
        }

        // ============================================
        // PRIVATE METHODS
        // ============================================
        /// <summary>
        /// Creates and configures NHibernate SessionFactory.
        /// OPERATION: Configure NHibernate with database connection details
        /// PATTERN: Builder Pattern - Construct configuration step by step
        /// </summary>
        private static ISessionFactory CreateSessionFactory(string connectionString)
        {
            // Create NHibernate configuration object
            // This holds all ORM mapping and database configuration
            var configuration = new Configuration();

            // Configure database integration (connection details)
            configuration.DataBaseIntegration(db =>
            {
                // ============================================
                // DATABASE CONNECTION CONFIGURATION
                // ============================================
                // Connection string: Specifies how to connect to database
                db.ConnectionString = connectionString;

                // Dialect: Oracle-specific SQL dialect
                // Tells NHibernate to generate Oracle-compatible SQL
                // PATTERN: Strategy Pattern - Different dialects for different databases
                db.Dialect<Oracle12cDialect>();

                // Driver: Oracle managed data access driver
                // Specifies which ADO.NET provider to use
                db.Driver<OracleDataClientDriver>();

                // Batch size: Number of operations to batch in single database round-trip
                // Performance optimization: Reduces network calls
                db.BatchSize = 20;

                // Create schema: Automatically create tables if missing (development only)
                // Remove in production or set to false
                // db.SchemaAction = SchemaAutoAction.Create;

                // Log SQL to console (debugging only, disable in production)
                db.LogSqlInConsole = false;
            });

            // ============================================
            // LOAD ALL NHibernate MAPPINGS
            // ============================================
            // Auto-discovers and loads all mapping classes in this assembly
            // Scans for ClassMapping<T> and FluentNHibernate configurations
            // PATTERN: Convention Pattern - Automatic discovery of mappings
            configuration.AddAssembly(typeof(NHibernateSessionFactory).Assembly);

            // ============================================
            // BUILD SESSIONFACTORY
            // ============================================
            // BuildSessionFactory(): Compiles all mappings into executable ORM engine
            // This is expensive operation (done only once at startup)
            // SessionFactory is then reused for entire application
            // PATTERN: Lazy Initialization - Expensive operation deferred until needed
            return configuration.BuildSessionFactory();
        }

        // ============================================
        // CLEANUP / SHUTDOWN
        // ============================================
        /// <summary>
        /// Gracefully shuts down NHibernate SessionFactory.
        /// Called on application exit to release resources.
        /// OPERATION: Close connection pool and cleanup
        /// PATTERN: Dispose Pattern - Proper resource cleanup
        /// </summary>
        public static void Shutdown()
        {
            // Dispose SessionFactory (closes connection pool)
            // Releases all database connections back to OS
            // PATTERN: Resource Management - Cleanup on shutdown
            _sessionFactory?.Dispose();

            // Set to null so new factory created if app restarts
            _sessionFactory = null;
        }
    }
}