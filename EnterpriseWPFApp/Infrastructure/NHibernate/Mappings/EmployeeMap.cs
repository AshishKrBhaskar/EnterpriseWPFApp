using NHibernate.Mapping.ByCode;
using NHibernate.Mapping.ByCode.Conformist;
using EnterpriseWPFApp.Domain.Entities;

namespace EnterpriseWPFApp.Infrastructure.NHibernate.Mappings
{
    public class EmployeeMap : ClassMapping<Employee>
    {
        public EmployeeMap()
        {
            Table("EMPLOYEES");
            Id(x => x.Id, map => map.Column("EMPLOYEE_ID"));

            Property(x => x.FirstName, map => map.Column("FIRST_NAME"));
            Property(x => x.LastName, map => map.Column("LAST_NAME"));
            Property(x => x.Email, map => map.Column("EMAIL"));
            Property(x => x.PhoneNumber, map => map.Column("PHONE_NUMBER"));
            Property(x => x.DateOfBirth, map => map.Column("DATE_OF_BIRTH"));
            Property(x => x.Address, map => map.Column("ADDRESS"));
            Property(x => x.EmployeeCode, map => map.Column("EMPLOYEE_CODE"));
            Property(x => x.HireDate, map => map.Column("HIRE_DATE"));
            Property(x => x.Salary, map => map.Column("SALARY"));
            Property(x => x.CreatedDate, map => map.Column("CREATED_DATE"));
            Property(x => x.ModifiedDate, map => map.Column("MODIFIED_DATE"));
            Property(x => x.IsActive, map => map.Column("IS_ACTIVE"));

            ManyToOne(x => x.Department, map =>
            {
                map.Column("DEPARTMENT_ID");
                map.Cascade(Cascade.None);
            });

            ManyToOne(x => x.Role, map =>
            {
                map.Column("ROLE_ID");
                map.Cascade(Cascade.None);
            });
        }
    }
}