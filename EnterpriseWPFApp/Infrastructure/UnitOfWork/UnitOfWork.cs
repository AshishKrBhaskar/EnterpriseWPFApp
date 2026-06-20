using EnterpriseWPFApp.Infrastructure.Repositories;
using EnterpriseWPFApp.Domain.Entities;
using EnterpriseWPFApp.Shared.Logging;
using NHibernate;
using System;

namespace EnterpriseWPFApp.Infrastructure.UnitOfWork
{
    /// <summary>
    /// Concrete Unit of Work implementation coordinating repositories and transactions.
    /// 
    /// DESIGN PATTERNS:
    /// - Unit of Work Pattern - Manages transaction scope and repository coordination
    /// - Repository Pattern - Aggregates Employee, Department, Role repositories
    /// - Lazy Initialization Pattern - Repositories created on first access
    /// - Dispose Pattern - Proper resource cleanup via IDisposable
    /// 
    /// SOLID PRINCIPLES:
    /// - Single Responsibility - Only manages repositories and transactions
    /// - Dependency Inversion - Depends on ISession and ILogger interfaces
    /// - Interface Segregation - Implements focused IUnitOfWork interface
    /// - Liskov Substitution - Proper implementation of IUnitOfWork contract
    /// 
    /// WORKFLOW:
    /// 1. Create UnitOfWork instance
    /// 2. Begin transaction (optional, automatic)
    /// 3. Use repositories: unitOfWork.Employees.Add(...), etc.
    /// 4. Call SaveChanges() to flush to database
    /// 5. Commit or rollback transaction
    /// 6. Dispose to cleanup resources
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        // ============================================
        // CORE DEPENDENCIES
        // ============================================
        /// <summary>
        /// NHibernate session representing database connection/transaction context.
        /// Injected dependency for database communication.
        /// PATTERN: Dependency Injection - Provided at construction time
        /// </summary>
        private readonly ISession _session;

        /// <summary>
        /// Logger for recording transaction operations.
        /// Injected dependency for flexibility.
        /// PATTERN: Dependency Injection - Provided at construction time
        /// </summary>
        private readonly ILogger _logger;

        // ============================================
        // TRANSACTION STATE
        // ============================================
        /// <summary>
        /// Current database transaction.
        /// Nullable to handle cases with no active transaction.
        /// PATTERN: State Management - Tracks transaction lifecycle
        /// </summary>
        private ITransaction? _transaction;

        // ============================================
        // REPOSITORY INSTANCES (Lazy-Initialized)
        // ============================================
        /// <summary>
        /// Employee repository instance. Lazy-initialized on first access.
        /// PATTERN: Lazy Initialization Pattern - Created only when first accessed
        /// BENEFIT: Memory efficient (not created if never used)
        /// </summary>
        private IEmployeeRepository? _employeeRepository;

        /// <summary>Department repository instance. Lazy-initialized on first access.</summary>
        private IRepository<Department>? _departmentRepository;

        /// <summary>Role repository instance. Lazy-initialized on first access.</summary>
        private IRepository<Role>? _roleRepository;

        // ============================================
        // CONSTRUCTOR - DEPENDENCY INJECTION
        // ============================================
        /// <summary>
        /// Constructor performs constructor injection of core dependencies.
        /// All parameters are required (not optional).
        /// PATTERN: Constructor Injection - Dependencies provided at creation
        /// PRINCIPLE: Fail Fast - Throw if dependencies missing
        /// </summary>
        public UnitOfWork(ISession session, ILogger logger)
        {
            // Guard clauses: Ensure dependencies are not null
            // Null-coalescing throw: Modern C# pattern for null validation
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // ============================================
        // REPOSITORY PROPERTIES (Lazy-Initialized)
        // ============================================
        /// <summary>
        /// Gets Employee repository. Creates on first access.
        /// PATTERN: Lazy Initialization - Create only when accessed
        /// PATTERN: Property Pattern - Transparent access to lazy resource
        /// SYNTAX: ??= (null-coalescing assignment) - Create if null
        /// </summary>
        public IEmployeeRepository Employees =>
            _employeeRepository ??= new EmployeeRepository(_session, _logger);

        /// <summary>
        /// Gets Department repository. Creates on first access.
        /// PATTERN: Lazy Initialization - Create only when accessed
        /// </summary>
        public IRepository<Department> Departments =>
            _departmentRepository ??= new Repository<Department>(_session, _logger);

        /// <summary>
        /// Gets Role repository. Creates on first access.
        /// PATTERN: Lazy Initialization - Create only when accessed
        /// </summary>
        public IRepository<Role> Roles =>
            _roleRepository ??= new Repository<Role>(_session, _logger);

        // ============================================
        // TRANSACTION MANAGEMENT
        // ============================================
        /// <summary>
        /// Begins a new database transaction.
        /// Only starts if no active transaction exists.
        /// OPERATION: BEGIN TRANSACTION (SQL)
        /// PATTERN: Guard Clause - Check for existing transaction first
        /// </summary>
        public void BeginTransaction()
        {
            // Check if transaction not already active
            if (_transaction == null || !_transaction.IsActive)
            {
                // Create new transaction via NHibernate session
                // PATTERN: Transaction Pattern - Explicit transaction demarcation
                _transaction = _session.BeginTransaction();

                // Log transaction start for debugging
                _logger.LogDebug("Transaction started");
            }
        }

        /// <summary>
        /// Commits all changes in current transaction to database.
        /// If commit fails, automatically rolls back and re-throws exception.
        /// OPERATION: COMMIT TRANSACTION (SQL)
        /// PATTERN: Try-Catch-Finally - Ensure rollback on failure
        /// PRINCIPLE: ACID Properties - Atomicity (all or nothing)
        /// </summary>
        public void CommitTransaction()
        {
            try
            {
                // Only commit if transaction exists and is active
                if (_transaction != null && _transaction.IsActive)
                {
                    // COMMIT TRANSACTION - Persist all changes to database
                    _transaction.Commit();

                    // Log successful commit
                    _logger.LogInfo("Transaction committed");
                }
            }
            catch (Exception ex)
            {
                // If commit fails, log and rollback
                _logger.LogError("Error committing transaction", ex);

                // Rollback all changes
                RollbackTransaction();

                // Re-throw exception to caller
                throw;
            }
        }

        /// <summary>
        /// Rolls back all changes in current transaction (undo all changes).
        /// Safe to call even if no transaction active (null-safe).
        /// OPERATION: ROLLBACK TRANSACTION (SQL)
        /// PATTERN: Defensive Programming - Safe to call in error scenarios
        /// </summary>
        public void RollbackTransaction()
        {
            try
            {
                // Only rollback if transaction exists and is active
                if (_transaction != null && _transaction.IsActive)
                {
                    // ROLLBACK TRANSACTION - Undo all changes
                    _transaction.Rollback();

                    // Log rollback for debugging
                    _logger.LogWarning("Transaction rolled back");
                }
            }
            catch (Exception ex)
            {
                // Log rollback errors but don't throw
                // (Already in error handling, don't mask original exception)
                _logger.LogError("Error rolling back transaction", ex);
            }
        }

        /// <summary>
        /// Flushes all pending changes to database.
        /// Executes INSERT, UPDATE, DELETE statements accumulated so far.
        /// OPERATION: FLUSH (execute all pending SQL)
        /// PATTERN: Unit of Work Pattern - Batch database operations
        /// </summary>
        public int SaveChanges()
        {
            try
            {
                // NHibernate.Flush() sends all pending changes to database
                // Within current transaction (if active)
                _session.Flush();

                // Return 1 to indicate success
                return 1;
            }
            catch (Exception ex)
            {
                // Log save errors
                _logger.LogError("Error saving changes", ex);

                // Re-throw for caller to handle
                throw;
            }
        }

        // ============================================
        // RESOURCE CLEANUP (Dispose Pattern)
        // ============================================
        /// <summary>
        /// Disposes UnitOfWork and releases all resources.
        /// Called automatically with "using" statement.
        /// PATTERN: Dispose Pattern - Proper resource cleanup
        /// PRINCIPLE: Resource Management - Ensures no resource leaks
        /// WORKFLOW: Dispose transaction -> Dispose session -> Release database connection
        /// </summary>
        public void Dispose()
        {
            // Dispose transaction first (if active)
            // Transaction.Dispose() = ROLLBACK if not committed, cleanup resources
            _transaction?.Dispose();

            // Dispose session (close database connection)
            // Session.Dispose() = Return connection to pool, cleanup resources
            _session?.Dispose();
        }
    }
}