using FluentNHibernate.Mapping;
using SBP_VideoStreaming.Entiteti;

namespace SBP_VideoStreaming.Mapiranja
{
    public class RegionPaketaMap : ClassMap<RegionPaketa>
    {
        public RegionPaketaMap()
        {
            Table("REGIONI_VAZENJA");

            CompositeId()
                .KeyProperty(x => x.ID_paketa, "ID_paketa")
                .KeyProperty(x => x.Region, "Region");

            References(x => x.Paket)
                .Column("ID_paketa")
                .Not.Insert()
                .Not.Update();
        }
    }
}
