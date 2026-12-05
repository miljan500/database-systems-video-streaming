using FluentNHibernate.Mapping;
using SBP_VideoStreaming.Entiteti;

namespace SBP_VideoStreaming.Mapiranja
{
    public class SePreporucujeMap : ClassMap<SePreporucuje>
    {
        public SePreporucujeMap()
        {
            Table("SE_PREPORUCUJE");

            CompositeId()
                .KeyProperty(x => x.ID_sadrzaja, "ID_sadrzaja")
                .KeyProperty(x => x.ID_naloga, "ID_naloga")
                .KeyProperty(x => x.Naziv_profila, "Naziv_profila");

            References(x => x.Sadrzaj)
                .Column("ID_sadrzaja")
                .Not.Insert()
                .Not.Update();

            References(x => x.Profil)
                .Columns("ID_naloga", "Naziv_profila")
                .Not.Insert()
                .Not.Update();
        }
    }
}
