using FluentNHibernate.Mapping;
using SBP_VideoStreaming.Entiteti;

namespace SBP_VideoStreaming.Mapiranja
{
    public class OgranicenjeDistribucijeMap : ClassMap<OgranicenjeDistribucije>
    {
        public OgranicenjeDistribucijeMap()
        {
            Table("OGRANICENJA_DISTRIBUCIJE");

            CompositeId()
                .KeyProperty(x => x.ID_licence, "ID_licence")
                .KeyProperty(x => x.Naziv_ogranicenja, "Naziv_ogranicenja");

            References(x => x.Licenca)
                .Column("ID_licence")
                .Not.Insert()
                .Not.Update();
        }
    }
}
