using FluentNHibernate.Mapping;
using SBP_VideoStreaming.Entiteti;

namespace SBP_VideoStreaming.Mapiranja
{
    public class EpizodaMap : ClassMap<Epizoda>
    {
        public EpizodaMap()
        {
            Table("EPIZODA");

            CompositeId()
                .KeyProperty(x => x.ID_serije, "ID_serije")
                .KeyProperty(x => x.Redni_broj_sezone, "Redni_broj_sezone")
                .KeyProperty(x => x.Redni_broj_epizode, "Redni_broj_epizode");

            References(x => x.Sezona)
                .Columns("ID_serije", "Redni_broj_sezone")
                .Not.Insert()
                .Not.Update();

            Map(x => x.Naslov).Column("Naslov");
            Map(x => x.Opis).Column("Opis");
            Map(x => x.Datum_objave).Column("Datum_objave");
            Map(x => x.Trajanje).Column("Trajanje");
        }
    }
}
