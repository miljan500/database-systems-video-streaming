using FluentNHibernate.Mapping;
using SBP_VideoStreaming.Entiteti;

namespace SBP_VideoStreaming.Mapiranja
{
    public class RegionLicenceMap : ClassMap<RegionLicence>
    {
        public RegionLicenceMap()
        {
            Table("REGIONI_POKRIVANJA");

            CompositeId()
                .KeyProperty(x => x.ID_licence, "ID_licence")
                .KeyProperty(x => x.Naziv_regiona, "Naziv_regiona");

            References(x => x.Licenca)
                .Column("ID_licence")
                .Not.Insert()
                .Not.Update();
        }
    }
}
