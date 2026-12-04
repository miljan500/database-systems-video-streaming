using FluentNHibernate.Mapping;
using SBP2.Entiteti;

namespace SBP2.Mapiranja
{
    public class ZanrMap : ClassMap<Zanr>
    {
        public ZanrMap()
        {
            Table("ZANROVI");

            CompositeId()
                .KeyProperty(x => x.ID_sadrzaja, "ID_sadrzaja")
                .KeyProperty(x => x.Zanr_naziv, "Zanr");

            References(x => x.Sadrzaj)
                .Column("ID_sadrzaja")
                .Not.Insert()
                .Not.Update();
        }
    }
}
