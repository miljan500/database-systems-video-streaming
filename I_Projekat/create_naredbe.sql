CREATE TABLE SADRZAJ (
    ID_sadrzaja NUMBER(10) PRIMARY KEY,
    Naslov VARCHAR2(100) NOT NULL,
    Originalni_naslov VARCHAR2(100),
    Opis VARCHAR2(300),
    Godina_produkcije NUMBER(4),
    Originalni_jezik VARCHAR2(100),
    Zemlja_porekla VARCHAR2(100),
    Uzrastna_oznaka VARCHAR2(20) NOT NULL,
    Status_objave VARCHAR2(20) DEFAULT 'U_PRIPREMI' NOT NULL,
    CONSTRAINT CK_Uzrastne_Oznake CHECK(Uzrastna_oznaka IN ('SVI_UZRASTI', '7_PLUS', '12_PLUS', '15_PLUS', '18_PLUS')),
    CONSTRAINT CK_Status_Objave CHECK(Status_objave IN ('U_PRIPREMI', 'NA_CEKANJU', 'OBJAVLJEN', 'ARHIVIRAN'))
);

CREATE TABLE FILM (
    ID_sadrzaja NUMBER(10) PRIMARY KEY,
    Reziser VARCHAR2(200),
    Trajanje NUMBER(5),
    Scenarista VARCHAR2(200),
    CONSTRAINT FK_Film_Sadrzaj FOREIGN KEY (ID_sadrzaja) REFERENCES SADRZAJ(ID_sadrzaja)
);

CREATE TABLE PRENOS_UZIVO (
    ID_sadrzaja NUMBER(10) PRIMARY KEY,
    Vreme_pocetka TIMESTAMP,
    Kanal_emitovanja VARCHAR2(150),
    Status_prenosa VARCHAR2(20) DEFAULT 'ZAKAZAN' NOT NULL,
    Dostupnost_naknadnog_gledanja NUMBER(1) NOT NULL,
    CONSTRAINT FK_PU_Sadrzaj FOREIGN KEY (ID_sadrzaja) REFERENCES SADRZAJ(ID_sadrzaja),
    CONSTRAINT CK_Statusa_prenosa CHECK (Status_prenosa IN ('ZAKAZAN', 'U_PRIPREMI', 'U_TOKU', 'ZAVRSEN', 'OTKAZAN')),
    CONSTRAINT CK_Dostupnost_gl_b CHECK (Dostupnost_naknadnog_gledanja IN (0, 1))
);

CREATE TABLE SERIJA (
    ID_sadrzaja NUMBER(10) PRIMARY KEY,
    CONSTRAINT FK_Serija_Sadrzaj FOREIGN KEY (ID_sadrzaja) REFERENCES SADRZAJ(ID_sadrzaja)
);

CREATE TABLE PAKET (
    ID_paketa NUMBER(10) PRIMARY KEY,
    Naziv VARCHAR2(100) NOT NULL,
    Cena NUMBER(10,2),
    Valuta CHAR(3),
    Dostupnost_preuzimanja NUMBER(1) DEFAULT 1 NOT NULL,
    Tip_paketa VARCHAR2(50) NOT NULL,
    Broj_uredjaja NUMBER(3),
    Rezolucija VARCHAR2(30),
    CONSTRAINT CK_Tipa_Paketa CHECK(Tip_paketa IN ('OSNOVNI', 'STANDARDNI', 'PREMIUM', 'SPORTSKI', 'STUDENTSKI', 'PROMOTIVNI')),
    CONSTRAINT CK_Dostupnost_pr_b CHECK (Dostupnost_preuzimanja IN (0, 1)),
    CONSTRAINT CK_Rezolucije CHECK(Rezolucija IN ('HD', 'FULL_HD', '4K'))
);

CREATE TABLE NALOG (
    ID_naloga NUMBER(10) PRIMARY KEY,
    Email VARCHAR2(254) NOT NULL UNIQUE,
    Datum_registracije DATE,
    Drzava VARCHAR2(100),
    Nacin_registracije VARCHAR2(20) NOT NULL,
    Status VARCHAR2(20) NOT NULL,
    Jezik VARCHAR2(100),
    Tip_naloga VARCHAR2(20) NOT NULL,
    ID_trenutnog_paketa NUMBER(10),
    Tip_placanja VARCHAR2(20) NOT NULL,
    CONSTRAINT FK_Nalog_Paket FOREIGN KEY (ID_trenutnog_paketa) REFERENCES PAKET(ID_paketa),
    CONSTRAINT CK_Nacina_registracije CHECK(Nacin_registracije IN ('EMAJL', 'GOOGLE', 'APPLE', 'FACEBOOK')),
    CONSTRAINT CK_Statusa CHECK(Status IN ('NEAKTIVAN', 'AKTIVAN', 'SUSPENDOVAN', 'OBRISAN')),
    CONSTRAINT CK_Tipa_naloga CHECK(Tip_naloga IN ('INDIVIDUALNI', 'PORODICNI', 'STUDENTSKI', 'PROMOTIVNI', 'POSLOVNI')),
    CONSTRAINT CK_Tipa_placanja CHECK(Tip_placanja IN ('KARTICA', 'MOBILNI_OPERATER', 'VAUCER', 'BANKOVNI_RACUN', 'POSLOVNI_PARTNER'))
);

CREATE TABLE ISTORIJA_PRETPLATA (
    ID_istorije NUMBER(10) PRIMARY KEY,
    Tip_promene VARCHAR2(50) NOT NULL,
    Datum DATE,
    ID_naloga NUMBER(10) NOT NULL,
    ID_paketa NUMBER(10) NOT NULL,
    CONSTRAINT FK_IP_Nalog FOREIGN KEY (ID_naloga) REFERENCES NALOG(ID_naloga),
    CONSTRAINT FK_IP_Paket FOREIGN KEY (ID_paketa) REFERENCES PAKET(ID_paketa),
    CONSTRAINT CK_Tipa_promene CHECK(Tip_promene IN ('AKTIVACIJA', 'PAUZIRANJE', 'OTKAZIVANJE', 'PROMENA_PAKETA'))
);

CREATE TABLE PROFIL (
    ID_naloga NUMBER(10),
    Naziv_profila VARCHAR2(100),
    Tip_profila VARCHAR2(20) NOT NULL,
    CONSTRAINT PK_Profil PRIMARY KEY (ID_naloga, Naziv_profila),
    CONSTRAINT FK_Profil_Nalog FOREIGN KEY (ID_naloga) REFERENCES NALOG(ID_naloga),
    CONSTRAINT CK_Tipa_profila CHECK(Tip_profila IN ('STANDARDNI', 'DECIJI', 'GOSTUJUCI', 'UREDJIVACKI'))
);

CREATE TABLE GLEDANJE (
    ID_gledanja NUMBER(10) PRIMARY KEY,
    Kvalitet_rezolucije VARCHAR2(30),
    Tip_uredjaja VARCHAR2(30) NOT NULL,
    Lokacija_pristupa VARCHAR2(200),
    Vreme_pocetka TIMESTAMP,
    Vreme_zavrsetka TIMESTAMP,
    ID_sadrzaja NUMBER(10) NOT NULL,
    ID_naloga NUMBER(10) NOT NULL,
    Naziv_profila VARCHAR2(100) NOT NULL,
    CONSTRAINT FK_Gledanje_Sadrzaj FOREIGN KEY (ID_sadrzaja) REFERENCES SADRZAJ(ID_sadrzaja),
    CONSTRAINT FK_Gledanje_Profil FOREIGN KEY (ID_naloga, Naziv_profila) REFERENCES PROFIL(ID_naloga, Naziv_profila),
    CONSTRAINT CK_Tipa_uredjaja CHECK(Tip_uredjaja IN ('TELEFON', 'TABLET', 'RACUNAR', 'SMART_TV', 'SET_TOP_BOX', 'IGRACKA_KONZOLA'))
);

CREATE TABLE SEZONA (
    ID_serije NUMBER(10),
    Redni_broj_sezone NUMBER(4),
    Naslov VARCHAR2(300),
    Opis VARCHAR2(300),
    Datum_objave DATE,
    Datum_zavrsetka DATE,
    CONSTRAINT PK_Sezona PRIMARY KEY (ID_serije, Redni_broj_sezone),
    CONSTRAINT FK_Sezona_Serija FOREIGN KEY (ID_serije) REFERENCES SERIJA(ID_sadrzaja)
);

CREATE TABLE EPIZODA (
    ID_serije NUMBER(10),
    Redni_broj_sezone NUMBER(4),
    Redni_broj_epizode NUMBER(4),
    Naslov VARCHAR2(300),
    Opis VARCHAR2(300),
    Datum_objave DATE,
    Trajanje NUMBER(6),
    CONSTRAINT PK_Epizoda PRIMARY KEY (ID_serije, Redni_broj_sezone, Redni_broj_epizode),
    CONSTRAINT FK_Epizoda_Sezona FOREIGN KEY (ID_serije, Redni_broj_sezone)
        REFERENCES SEZONA(ID_serije, Redni_broj_sezone)
);

CREATE TABLE JEZICKI_PODATAK (
    ID_jezickog_podatka NUMBER(10) PRIMARY KEY,
    Fajl VARCHAR2(500),
    Tip_podatka VARCHAR2(50) NOT NULL,
    Jezik VARCHAR2(100),
    Verzija VARCHAR2(50),
    Tip_sadrzaja VARCHAR2(20) NOT NULL,
    ID_serije NUMBER(10),
    Redni_broj_sezone NUMBER(4),
    Redni_broj_epizode NUMBER(4),
    ID_filma NUMBER(10),
    ID_prenosa NUMBER(10),
    CONSTRAINT FK_JP_Film FOREIGN KEY (ID_filma) REFERENCES FILM(ID_sadrzaja),
    CONSTRAINT FK_JP_Prenos FOREIGN KEY (ID_prenosa) REFERENCES PRENOS_UZIVO(ID_sadrzaja),
    CONSTRAINT FK_JP_Epizoda FOREIGN KEY (ID_serije, Redni_broj_sezone, Redni_broj_epizode)
        REFERENCES EPIZODA(ID_serije, Redni_broj_sezone, Redni_broj_epizode),
    CONSTRAINT CK_JP_Tacno_jedan_FK CHECK (
        (CASE WHEN ID_filma IS NOT NULL THEN 1 ELSE 0 END) +
        (CASE WHEN ID_prenosa IS NOT NULL THEN 1 ELSE 0 END) +
        (CASE WHEN ID_serije IS NOT NULL AND Redni_broj_sezone IS NOT NULL AND Redni_broj_epizode IS NOT NULL THEN 1 ELSE 0 END) = 1
    ),
    CONSTRAINT CK_Tipa_podatka CHECK(Tip_podatka IN ('AUDIO_TRAKA', 'TEKSTUALNA_TRAKA', 'TITL', 'SINHRONIZACIJA')),
    CONSTRAINT CK_Tipa_sadrzaja CHECK(Tip_sadrzaja IN ('FILM', 'SERIJA', 'PRENOS_UZIVO'))
);

CREATE TABLE LICENCA (
    ID_licence NUMBER(10) PRIMARY KEY,
    Nosilac_prava VARCHAR2(200),
    Datum_od DATE,
    Datum_do DATE,
    Ekskluzivnost NUMBER(1),
    Vremenski_ograniceno NUMBER(1),
    Tip_prava VARCHAR2(30) NOT NULL,
    CONSTRAINT CK_Tipa_prava CHECK(Tip_prava IN ('ZA_STREAMING', 'ZA_PREUZIMANJE', 'ZA_EMITOVANJE_UZIVO')),
    CONSTRAINT CK_Ekskluzivnost_b CHECK (Ekskluzivnost IN (0, 1)),
    CONSTRAINT CK_Vremenski_ogr_b CHECK (Vremenski_ograniceno IN (0, 1))
);

CREATE TABLE DOGADJAJ (
    ID_gledanja NUMBER(10),
    Redni_broj_dogadjaja NUMBER(10),
    Vreme_dogadjaja TIMESTAMP,
    Tip_dogadjaja VARCHAR2(20) NOT NULL,
    Premotano_na TIMESTAMP,
    Prethodni_kvalitet VARCHAR2(30),
    Novi_kvalitet VARCHAR2(30),
    Opis_problema VARCHAR2(1000),
    CONSTRAINT PK_Dogadjaj PRIMARY KEY (ID_gledanja, Redni_broj_dogadjaja),
    CONSTRAINT FK_Dogadjaj_Gledanje FOREIGN KEY (ID_gledanja) REFERENCES GLEDANJE(ID_gledanja),
    CONSTRAINT CK_Tipa_dogadjaja CHECK(Tip_dogadjaja IN ('PAUZA', 'NASTAVAK', 'PREMOTAVANJE', 'PREKID', 'PROMENA_KVALITETA', 'PRIJAVA_PROBLEMA'))
);

CREATE TABLE LICENCIRAN (
    ID_sadrzaja NUMBER(10),
    ID_licence NUMBER(10),
    CONSTRAINT PK_Licenciran PRIMARY KEY (ID_sadrzaja, ID_licence),
    CONSTRAINT FK_Lic_Sadrzaj FOREIGN KEY (ID_sadrzaja) REFERENCES SADRZAJ(ID_sadrzaja),
    CONSTRAINT FK_Lic_Licenca FOREIGN KEY (ID_licence) REFERENCES LICENCA(ID_licence)
);

CREATE TABLE SE_PREPORUCUJE (
    ID_sadrzaja NUMBER(10),
    ID_naloga NUMBER(10),
    Naziv_profila VARCHAR2(100),
    CONSTRAINT PK_Se_preporucuje PRIMARY KEY (ID_sadrzaja, ID_naloga, Naziv_profila),
    CONSTRAINT FK_SP_Sadrzaj FOREIGN KEY (ID_sadrzaja) REFERENCES SADRZAJ(ID_sadrzaja),
    CONSTRAINT FK_SP_Profil FOREIGN KEY (ID_naloga, Naziv_profila) REFERENCES PROFIL(ID_naloga, Naziv_profila)
);

CREATE TABLE ZANROVI (
    ID_sadrzaja NUMBER(10),
    Zanr VARCHAR2(100),
    CONSTRAINT PK_Zanrovi PRIMARY KEY (ID_sadrzaja, Zanr),
    CONSTRAINT FK_Zanrovi_Sadrzaj FOREIGN KEY (ID_sadrzaja) REFERENCES SADRZAJ(ID_sadrzaja)
);

CREATE TABLE NAGRADE (
    ID_filma NUMBER(10),
    Naziv_nagrade VARCHAR2(200),
    CONSTRAINT PK_Nagrade PRIMARY KEY (ID_filma, Naziv_nagrade),
    CONSTRAINT FK_Nagrade_Film FOREIGN KEY (ID_filma) REFERENCES FILM(ID_sadrzaja)
);

CREATE TABLE REGIONI_VAZENJA (
    ID_paketa NUMBER(10),
    Region VARCHAR2(100),
    CONSTRAINT PK_Regioni_vazenja PRIMARY KEY (ID_paketa, Region),
    CONSTRAINT FK_RV_Paket FOREIGN KEY (ID_paketa) REFERENCES PAKET(ID_paketa)
);

CREATE TABLE OGRANICENJA_DISTRIBUCIJE (
    ID_licence NUMBER(10),
    Naziv_ogranicenja VARCHAR2(200),
    CONSTRAINT PK_Ogranicenja_distribucije PRIMARY KEY (ID_licence, Naziv_ogranicenja),
    CONSTRAINT FK_OD_Licenca FOREIGN KEY (ID_licence) REFERENCES LICENCA(ID_licence)
);

CREATE TABLE JEZICI (
    ID_licence NUMBER(10),
    Naziv_jezika VARCHAR2(100),
    CONSTRAINT PK_Ogranicenja_jezika PRIMARY KEY (ID_licence, Naziv_jezika),
    CONSTRAINT FK_OJ_Licenca FOREIGN KEY (ID_licence) REFERENCES LICENCA(ID_licence)
);

CREATE TABLE REGIONI_POKRIVANJA (
    ID_licence NUMBER(10),
    Naziv_regiona VARCHAR2(100),
    CONSTRAINT PK_Regioni_pokrivanja PRIMARY KEY (ID_licence, Naziv_regiona),
    CONSTRAINT FK_RP_Licenca FOREIGN KEY (ID_licence) REFERENCES LICENCA(ID_licence)
);

CREATE TABLE OGRANICENJA_SADRZAJA (
    ID_naloga NUMBER(10),
    Naziv_profila VARCHAR2(100),
    Naziv_ogranicenja VARCHAR2(200),
    CONSTRAINT PK_Ogranicenja_sadrzaja PRIMARY KEY (ID_naloga, Naziv_profila, Naziv_ogranicenja),
    CONSTRAINT FK_OS_Profil FOREIGN KEY (ID_naloga, Naziv_profila) REFERENCES PROFIL(ID_naloga, Naziv_profila)
);
