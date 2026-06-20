using NHibernate.Mapping.ByCode;
using NHibernate.Mapping.ByCode.Conformist;
using EnterpriseWPFApp.Domain.Entities;

namespace EnterpriseWPFApp.Infrastructure.NHibernate.Mappings
{
    public class RoleMap : ClassMapping<Role>
    {
        public RoleMap()
        {
            Table("ROLES");
            Id(x => x.Id, map => map.Column("ROLE_ID"));

            Property(x => x.Name, map => map.Column("NAME"));
            Property(x => x.Description, map => map.Column("DESCRIPTION"));
            Property(x => x.CreatedDate, map => map.Column("CREATED_DATE"));
            Property(x => x.ModifiedDate, map => map.Column("MODIFIED_DATE"));
            Property(x => x.IsActive, map => map.Column("IS_ACTIVE"));

            Bag(x => x.Employees, map =>
            {
                map.Cascade(Cascade.All);
                map.Inverse(true);
                map.Key(k => k.Column("ROLE_ID"));
            }, rel => rel.OneToMany());
        }
    }
}