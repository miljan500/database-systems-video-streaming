using FluentNHibernate.Mapping;
using SBP_VideoStreaming.Entiteti;

namespace SBP_VideoStreaming.Mapiranja
{
    public class PrenosUzivoMap : SubclassMap<PrenosUzivo>
    {
        public PrenosUzivoMap()
        {
            Table("PRENOS_UZIVO");

            KeyColumn("ID_sadrzaja");

            Map(x => x.Vreme_pocetka).Column("Vreme_pocetka");
            Map(x => x.Kanal_emitovanja).Column("Kanal_emitovanja");
            Map(x => x.Status_prenosa).Column("Status_prenosa");
            Map(x => x.Dostupnost_naknadnog_gledanja).Column("Dostupnost_naknadnog_gledanja");
        }
    }
}
