using FluentNHibernate.Mapping;
using SBP2.Entiteti;

namespace SBP2.Mapiranja
{
    public class SezonaMap : ClassMap<Sezona>
    {
        public SezonaMap()
        {
            Table("SEZONA");

            CompositeId()
                .KeyProperty(x => x.ID_serije, "ID_serije")
                .KeyProperty(x => x.Redni_broj_sezone, "Redni_broj_sezone");

            References(x => x.Serija)
                .Column("ID_serije")
                .Not.Insert()
                .Not.Update();

            Map(x => x.Naslov).Column("Naslov");
            Map(x => x.Opis).Column("Opis");
            Map(x => x.Datum_objave).Column("Datum_objave");
            Map(x => x.Datum_zavrsetka).Column("Datum_zavrsetka");

            HasMany(x => x.Epizode)
                .KeyColumns.Add("ID_serije", "Redni_broj_sezone")
                .Inverse()
                .Cascade.AllDeleteOrphan()
                .LazyLoad()
                .AsBag();
        }
    }
}
