using FluentNHibernate.Mapping;
using SBP_VideoStreaming.Entiteti;

namespace SBP_VideoStreaming.Mapiranja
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
