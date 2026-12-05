using FluentNHibernate.Mapping;
using SBP_VideoStreaming.Entiteti;

namespace SBP_VideoStreaming.Mapiranja
{
    public class JezikLicenceMap : ClassMap<JezikLicence>
    {
        public JezikLicenceMap()
        {
            Table("JEZICI");

            CompositeId()
                .KeyProperty(x => x.ID_licence, "ID_licence")
                .KeyProperty(x => x.Naziv_jezika, "Naziv_jezika");

            References(x => x.Licenca)
                .Column("ID_licence")
                .Not.Insert()
                .Not.Update();
        }
    }
}
