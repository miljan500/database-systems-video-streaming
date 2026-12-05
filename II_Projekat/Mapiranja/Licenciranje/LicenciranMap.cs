using FluentNHibernate.Mapping;
using SBP_VideoStreaming.Entiteti;

namespace SBP_VideoStreaming.Mapiranja
{
    public class LicenciranMap : ClassMap<Licenciran>
    {
        public LicenciranMap()
        {
            Table("LICENCIRAN");

            CompositeId()
                .KeyProperty(x => x.ID_sadrzaja, "ID_sadrzaja")
                .KeyProperty(x => x.ID_licence, "ID_licence");

            References(x => x.Sadrzaj)
                .Column("ID_sadrzaja")
                .Not.Insert()
                .Not.Update();

            References(x => x.Licenca)
                .Column("ID_licence")
                .Not.Insert()
                .Not.Update();
        }
    }
}
