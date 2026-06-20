using System;

namespace EnterpriseWPFApp.Domain.Entities
{
    /// <summary>
    /// Abstract base entity class for all domain entities.
    /// Provides common properties like Id, audit dates, and soft delete functionality.
    /// 
    /// DESIGN PATTERNS:
    /// - Template Method Pattern: Defines common entity structure for subclasses
    /// - Inheritance Pattern: All entities inherit these base properties
    /// 
    /// SOLID PRINCIPLES:
    /// - Single Responsibility: BaseEntity only manages common entity properties
    /// - Liskov Substitution: Any entity can be treated as BaseEntity
    /// - Open/Closed: Open for extension (entities extend BaseEntity), closed for modification
    /// </summary>
    public abstract class BaseEntity
    {
        // ============================================
        // PRIMARY KEY
        // ============================================
        /// <summary>
        /// Unique identifier for the entity in database.
        /// Virtual allows NHibernate to override for lazy loading.
        /// </summary>
        public virtual int Id { get; set; }

        // ============================================
        // AUDIT PROPERTIES (Soft Delete Pattern)
        // ============================================
        /// <summary>
        /// Timestamp when entity was created.
        /// Useful for audit trails and sorting.
        /// PATTERN: Audit Trail Pattern - Track when entity was created
        /// </summary>
        public virtual DateTime CreatedDate { get; set; } = DateTime.Now;

        /// <summary>
        /// Timestamp when entity was last modified.
        /// Nullable because new entities haven't been modified yet.
        /// PATTERN: Audit Trail Pattern - Track modifications
        /// </summary>
        public virtual DateTime? ModifiedDate { get; set; }

        /// <summary>
        /// Soft delete flag. Instead of deleting records, mark as inactive.
        /// Benefit: Preserves data integrity, maintains audit trails, enables un-deletion.
        /// PATTERN: Soft Delete Pattern - Logical deletion instead of physical deletion
        /// PRINCIPLE: Single Responsibility - IsActive flag separates deleted concept from actual deletion
        /// </summary>
        public virtual bool IsActive { get; set; } = true;
    }
}