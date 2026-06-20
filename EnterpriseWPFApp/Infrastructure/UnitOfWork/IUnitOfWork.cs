using EnterpriseWPFApp.Infrastructure.Repositories;
using EnterpriseWPFApp.Domain.Entities;
using System;

namespace EnterpriseWPFApp.Infrastructure.UnitOfWork
{
    /// <summary>
    /// Unit of Work interface - Coordinates multiple repositories in a single transaction.
    /// Ensures consistency: Either all changes succeed together or all rollback together.
    /// 
    /// DESIGN PATTERNS:
    /// - Unit of Work Pattern - Manages transaction scope and repository coordination
    /// - Repository Pattern - Aggregates multiple repositories
    /// - Transaction Pattern - Begin, Commit, Rollback operations
    /// 
    /// SOLID PRINCIPLES:
    /// - Interface Segregation - Focused transaction management interface
    /// - Dependency Inversion - Consumers depend on IUnitOfWork abstraction
    /// - Single Responsibility - Only manages transaction scope and repository coordination
    /// 
    /// BENEFITS:
    /// - Atomic Operations - Multiple operations succeed or fail together
    /// - Consistency - Maintains data integrity across multiple repositories
    /// - Simplicity - Clients don't manage transactions directly
    /// - Testability - Easy to mock for unit testing
    /// </summary>
    public interface IUnitOfWork : IDisposable // Implements IDisposable for proper resource cleanup
    {
        // ============================================
        // REPOSITORY REFERENCES
        // ============================================
        /// <summary>
        /// Employee repository for employee data access.
        /// Lazy-initialized on first access.
        /// PROPERTY: Repository aggregation
        /// </summary>
        IEmployeeRepository Employees { get; }

        /// <summary>
        /// Department repository for department data access.
        /// Lazy-initialized on first access.
        /// </summary>
        IRepository<Department> Departments { get; }

        /// <summary>
        /// Role repository for role data access.
        /// Lazy-initialized on first access.
        /// </summary>
        IRepository<Role> Roles { get; }

        // ============================================
        // TRANSACTION MANAGEMENT
        // ============================================
        /// <summary>
        /// Begins a new database transaction.
        /// All subsequent operations are part of this transaction.
        /// OPERATION: BEGIN TRANSACTION
        /// PATTERN: Transaction Pattern - Explicit transaction demarcation
        /// </summary>
        void BeginTransaction();

        /// <summary>
        /// Commits all changes in current transaction to database.
        /// If any operation fails, RollbackTransaction is called automatically.
        /// OPERATION: COMMIT TRANSACTION
        /// PATTERN: Transaction Pattern - Finalize transaction
        /// </summary>
        void CommitTransaction();

        /// <summary>
        /// Rolls back all changes in current transaction (undo all changes).
        /// Useful for handling errors or user cancellation.
        /// OPERATION: ROLLBACK TRANSACTION
        /// PATTERN: Transaction Pattern - Undo all changes
        /// </summary>
        void RollbackTransaction();

        /// <summary>
        /// Flushes all pending changes to database within current transaction.
        /// INSERT, UPDATE, DELETE statements are executed.
        /// OPERATION: FLUSH (send SQL to database)
        /// PATTERN: Unit of Work Pattern - Batch write operations
        /// </summary>
        int SaveChanges();
    }
}