using System;
using System.Collections.Generic;

namespace EnterpriseWPFApp.Domain.Entities
{
    public class Department : BaseEntity
    {
        public virtual string Name { get; set; } = string.Empty;
        public virtual string Description { get; set; } = string.Empty;
        public virtual string Code { get; set; } = string.Empty;

        // Navigation Properties
        public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}