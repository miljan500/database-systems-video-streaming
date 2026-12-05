using FluentNHibernate.Mapping;
using SBP_VideoStreaming.Entiteti;

namespace SBP_VideoStreaming.Mapiranja
{
    public class DogadjajMap : ClassMap<Dogadjaj>
    {
        public DogadjajMap()
        {
            Table("DOGADJAJ");

            CompositeId()
                .KeyProperty(x => x.ID_gledanja, "ID_gledanja")
                .KeyProperty(x => x.Redni_broj_dogadjaja, "Redni_broj_dogadjaja");

            References(x => x.Gledanje)
                .Column("ID_gledanja")
                .Not.Insert()
                .Not.Update();

            Map(x => x.Vreme_dogadjaja).Column("Vreme_dogadjaja");
            Map(x => x.Tip_dogadjaja).Column("Tip_dogadjaja");
            Map(x => x.Premotano_na).Column("Premotano_na");
            Map(x => x.Prethodni_kvalitet).Column("Prethodni_kvalitet");
            Map(x => x.Novi_kvalitet).Column("Novi_kvalitet");
            Map(x => x.Opis_problema).Column("Opis_problema");
        }
    }
}
