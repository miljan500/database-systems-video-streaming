using FluentNHibernate.Mapping;
using SBP2.Entiteti;

namespace SBP2.Mapiranja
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
