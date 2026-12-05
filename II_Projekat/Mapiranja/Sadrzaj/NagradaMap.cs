using FluentNHibernate.Mapping;
using SBP_VideoStreaming.Entiteti;

namespace SBP_VideoStreaming.Mapiranja
{
    public class NagradaMap : ClassMap<Nagrada>
    {
        public NagradaMap()
        {
            Table("NAGRADE");

            CompositeId()
                .KeyProperty(x => x.ID_filma, "ID_filma")
                .KeyProperty(x => x.Naziv_nagrade, "Naziv_nagrade");

            References(x => x.Film)
                .Column("ID_filma")
                .Not.Insert()
                .Not.Update();
        }
    }
}
