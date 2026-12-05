using FluentNHibernate.Mapping;
using SBP_VideoStreaming.Entiteti;

namespace SBP_VideoStreaming.Mapiranja
{
    public class OgranicenjeSadrzajaMap : ClassMap<OgranicenjeSadrzaja>
    {
        public OgranicenjeSadrzajaMap()
        {
            Table("OGRANICENJA_SADRZAJA");

            CompositeId()
                .KeyProperty(x => x.ID_naloga, "ID_naloga")
                .KeyProperty(x => x.Naziv_profila, "Naziv_profila")
                .KeyProperty(x => x.Naziv_ogranicenja, "Naziv_ogranicenja");

            References(x => x.Profil)
                .Columns("ID_naloga", "Naziv_profila")
                .Not.Insert()
                .Not.Update();
        }
    }
}
