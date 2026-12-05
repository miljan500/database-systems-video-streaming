using NHibernate;
using NHibernate.Linq;
using SBP_VideoStreaming.DTOs;
using SBP_VideoStreaming.Entiteti;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;

namespace SBP_VideoStreaming
{
    public class DTOManager
    {
        #region STATISTIKA
        public static StatistikaSadrzaja VratiPodatkeZaDashboard()
        {
            var podaci = new StatistikaSadrzaja();

            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    podaci.brFilmova = s.Query<Film>().Count();
                    podaci.brSerija = s.Query<Serija>().Count();
                    podaci.brPrenosa = s.Query<PrenosUzivo>().Count();
                }
            }
            catch (Exception ex)
            {
                podaci.brFilmova = 0;
                podaci.brSerija = 0;
                podaci.brPrenosa = 0;
            }
            return podaci;
        }

        public static (int ukupno, int aktivni, int neaktivni, int suspendovani) GetStatistikaNaloga()
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    int ukupno = s.Query<Nalog>().Count();
                    int aktivni = s.Query<Nalog>().Count(n => n.Status == "AKTIVAN");
                    int neaktivni = s.Query<Nalog>().Count(n => n.Status == "NEAKTIVAN");
                    int suspendovani = s.Query<Nalog>().Count(n => n.Status == "SUSPENDOVAN");
                    return (ukupno, aktivni, neaktivni, suspendovani);
                }
            }
            catch
            {
                return (0, 0, 0, 0);
            }
        }

        #endregion


        #region SADRZAJ (FILM, SERIJA, PRENOS UZIVO)

        public static List<SadrzajPregled> VratiSavSadrzaj()
        {
            List<SadrzajPregled> lista = new List<SadrzajPregled>();
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    foreach (var sad in s.Query<Sadrzaj>().ToList())
                        lista.Add(new SadrzajPregled(sad));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri učitavanju sadržaja: " + ex.Message);
            }
            return lista;
        }

        public static List<SadrzajPregled> PretraziSadrzaj(string naslov, string tipSadrzaja, string statusObjave)
        {
            List<SadrzajPregled> lista = new List<SadrzajPregled>();
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    var query = s.Query<Sadrzaj>().AsQueryable();

                    if (!string.IsNullOrWhiteSpace(naslov))
                        query = query.Where(x => x.Naslov.ToLower().Contains(naslov.Trim().ToLower()));

                    if (!string.IsNullOrWhiteSpace(statusObjave) && statusObjave != "SVI")
                        query = query.Where(x => x.Status_objave == statusObjave);

                    var rezultati = query.ToList();

                    if (!string.IsNullOrWhiteSpace(tipSadrzaja) && tipSadrzaja != "SVI")
                    {
                        if (tipSadrzaja == "FILM") rezultati = rezultati.Where(x => x is Film).ToList();
                        else if (tipSadrzaja == "SERIJA") rezultati = rezultati.Where(x => x is Serija).ToList();
                        else if (tipSadrzaja == "PRENOS_UZIVO") rezultati = rezultati.Where(x => x is PrenosUzivo).ToList();
                    }

                    foreach (var sad in rezultati)
                        lista.Add(new SadrzajPregled(sad));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri pretrazi sadržaja: " + ex.Message);
            }
            return lista;
        }

        public static FilmBasic VratiFilm(int idSadrzaja)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    Film f = s.Get<Film>(idSadrzaja);
                    if (f != null)
                    {
                        NHibernateUtil.Initialize(f.Zanrovi);
                        NHibernateUtil.Initialize(f.Nagrade);
                        return new FilmBasic(f);
                    }
                    return null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri učitavanju filma: " + ex.Message);
                return null;
            }
        }

        public static bool SacuvajFilm(FilmBasic dto)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                using (ITransaction tx = s.BeginTransaction())
                {
                    Film f = new Film
                    {
                        ID_sadrzaja = dto.ID_sadrzaja,
                        Naslov = dto.Naslov,
                        Originalni_naslov = dto.Originalni_naslov,
                        Opis = dto.Opis,
                        Godina_produkcije = dto.Godina_produkcije,
                        Originalni_jezik = dto.Originalni_jezik,
                        Zemlja_porekla = dto.Zemlja_porekla,
                        Uzrastna_oznaka = dto.Uzrastna_oznaka,
                        Status_objave = dto.Status_objave,
                        Reziser = dto.Reziser,
                        Trajanje = dto.Trajanje,
                        Scenarista = dto.Scenarista
                    };

                    s.Save(f);

                    if (dto.Zanrovi != null)
                    {
                        foreach (var z in dto.Zanrovi.Distinct())
                        {
                            s.Save(new Zanr { ID_sadrzaja = f.ID_sadrzaja, Zanr_naziv = z, Sadrzaj = f });
                        }
                    }

                    if (dto.Nagrade != null)
                    {
                        foreach (var nag in dto.Nagrade.Distinct())
                        {
                            s.Save(new Nagrada { ID_filma = f.ID_sadrzaja, Naziv_nagrade = nag, Film = f });
                        }
                    }

                    tx.Commit();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri čuvanju filma: " + (ex.InnerException?.Message ?? ex.Message));
                return false;
            }
        }

        public static bool IzmeniFilm(FilmBasic dto)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                using (ITransaction tx = s.BeginTransaction())
                {
                    Film f = s.Get<Film>(dto.ID_sadrzaja);
                    if (f == null) return false;

                    f.Naslov = dto.Naslov;
                    f.Originalni_naslov = dto.Originalni_naslov;
                    f.Opis = dto.Opis;
                    f.Godina_produkcije = dto.Godina_produkcije;
                    f.Originalni_jezik = dto.Originalni_jezik;
                    f.Zemlja_porekla = dto.Zemlja_porekla;
                    f.Uzrastna_oznaka = dto.Uzrastna_oznaka;
                    f.Status_objave = dto.Status_objave;
                    f.Reziser = dto.Reziser;
                    f.Trajanje = dto.Trajanje;
                    f.Scenarista = dto.Scenarista;

                    foreach (var z in f.Zanrovi.ToList()) s.Delete(z);
                    f.Zanrovi.Clear();

                    foreach (var n in f.Nagrade.ToList()) s.Delete(n);
                    f.Nagrade.Clear();

                    s.Flush();

                    if (dto.Zanrovi != null)
                    {
                        foreach (var z in dto.Zanrovi.Distinct())
                        {
                            var noviZ = new Zanr { ID_sadrzaja = f.ID_sadrzaja, Zanr_naziv = z, Sadrzaj = f };
                            f.Zanrovi.Add(noviZ);
                            s.Save(noviZ);
                        }
                    }

                    if (dto.Nagrade != null)
                    {
                        foreach (var nag in dto.Nagrade.Distinct())
                        {
                            var novaN = new Nagrada { ID_filma = f.ID_sadrzaja, Naziv_nagrade = nag, Film = f };
                            f.Nagrade.Add(novaN);
                            s.Save(novaN);
                        }
                    }

                    s.Update(f);
                    tx.Commit();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri izmeni filma: " + (ex.InnerException?.Message ?? ex.Message));
                return false;
            }
        }

        public static SerijaBasic VratiSeriju(int idSadrzaja)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    Serija ser = s.Get<Serija>(idSadrzaja);
                    if (ser != null)
                    {
                        NHibernateUtil.Initialize(ser.Zanrovi);
                        NHibernateUtil.Initialize(ser.Sezone);
                        return new SerijaBasic(ser);
                    }
                    return null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri učitavanju serije: " + ex.Message);
                return null;
            }
        }

        public static bool SacuvajSeriju(SerijaBasic dto)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                using (ITransaction tx = s.BeginTransaction())
                {
                    Serija ser = new Serija
                    {
                        ID_sadrzaja = dto.ID_sadrzaja,
                        Naslov = dto.Naslov,
                        Originalni_naslov = dto.Originalni_naslov,
                        Opis = dto.Opis,
                        Godina_produkcije = dto.Godina_produkcije,
                        Originalni_jezik = dto.Originalni_jezik,
                        Zemlja_porekla = dto.Zemlja_porekla,
                        Uzrastna_oznaka = dto.Uzrastna_oznaka,
                        Status_objave = dto.Status_objave
                    };

                    s.Save(ser);

                    if (dto.Zanrovi != null)
                    {
                        foreach (var z in dto.Zanrovi.Distinct())
                        {
                            s.Save(new Zanr { ID_sadrzaja = ser.ID_sadrzaja, Zanr_naziv = z, Sadrzaj = ser });
                        }
                    }

                    tx.Commit();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri čuvanju serije: " + (ex.InnerException?.Message ?? ex.Message));
                return false;
            }
        }

        public static PrenosUzivoBasic VratiPrenosUzivo(int idSadrzaja)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    PrenosUzivo pu = s.Get<PrenosUzivo>(idSadrzaja);
                    if (pu != null)
                    {
                        NHibernateUtil.Initialize(pu.Zanrovi);
                        return new PrenosUzivoBasic(pu);
                    }
                    return null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri učitavanju prenosa uživo: " + ex.Message);
                return null;
            }
        }

        public static bool SacuvajPrenosUzivo(PrenosUzivoBasic dto)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                using (ITransaction tx = s.BeginTransaction())
                {
                    PrenosUzivo pu = new PrenosUzivo
                    {
                        ID_sadrzaja = dto.ID_sadrzaja,
                        Naslov = dto.Naslov,
                        Originalni_naslov = dto.Originalni_naslov,
                        Opis = dto.Opis,
                        Godina_produkcije = dto.Godina_produkcije,
                        Originalni_jezik = dto.Originalni_jezik,
                        Zemlja_porekla = dto.Zemlja_porekla,
                        Uzrastna_oznaka = dto.Uzrastna_oznaka,
                        Status_objave = dto.Status_objave,
                        Vreme_pocetka = dto.Vreme_pocetka,
                        Kanal_emitovanja = dto.Kanal_emitovanja,
                        Status_prenosa = dto.Status_prenosa,
                        Dostupnost_naknadnog_gledanja = dto.Dostupnost_naknadnog_gledanja
                    };

                    s.Save(pu);

                    if (dto.Zanrovi != null)
                    {
                        foreach (var z in dto.Zanrovi.Distinct())
                        {
                            s.Save(new Zanr { ID_sadrzaja = pu.ID_sadrzaja, Zanr_naziv = z, Sadrzaj = pu });
                        }
                    }

                    tx.Commit();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri čuvanju prenosa uživo: " + (ex.InnerException?.Message ?? ex.Message));
                return false;
            }
        }

        public static bool ObrisiSadrzaj(int idSadrzaja)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                using (ITransaction tx = s.BeginTransaction())
                {
                    Sadrzaj sad = s.Get<Sadrzaj>(idSadrzaja);
                    if (sad == null) return false;

                    s.Delete(sad);
                    tx.Commit();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri brisanju sadržaja: " + (ex.InnerException?.Message ?? ex.Message));
                return false;
            }
        }

        #endregion



    }
}
