using Bibliotheksverwaltung.DTOs;
using Bibliotheksverwaltung.Enums;
using BibliotheksverwaltungInterface.Contracts;
using BibliotheksverwaltungsWCFServer.AppService;
using BibliotheksverwaltungsWCFServer.Entitys;
using BibliotheksverwaltungsWCFServer.QueryService;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotheksverwaltungsWCFServer.WCFService
{
    internal class BibliotheksWCFService : IBibliotheksWCFService
    {

        BuchQueryService _buchQueryService;
        BuchAppService _buchAppService;
        AusleiherQueryService _ausleiherQueryService;

        public ICollection<AusleiherDTO> LadeAlleAusleiher()
        {
            ICollection<AusleiherDTO> dtoListe = new List<AusleiherDTO>();
            _ausleiherQueryService = new AusleiherQueryService();
            try
            {
                ICollection<Ausleiher> entityListe = _ausleiherQueryService.LadeAlleAusleiherAusDb();
                foreach (var entity in entityListe)
                {
                    AusleiherDTO dto = new AusleiherDTO()
                    {
                        Id = entity.Id,
                        Vorname = entity.Vorname,
                        Nachname = entity.Nachname,
                        Kundennummer = entity.Kundennummer,
                    };
                    dtoListe.Add(dto);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return dtoListe;
        }

        public ICollection<BuchDTO> LadeAlleBuecher()
        {
            ICollection<BuchDTO> dtoListe = new List<BuchDTO>();
            _buchQueryService = new BuchQueryService();
            try
            {
                ICollection<Buch> entityListe = _buchQueryService.LadeAlleBuecherAusDb();
                foreach (var entity in entityListe) 
                { 
                    BuchDTO dto = new BuchDTO()
                    {
                        Titel = entity.Titel,
                        Autor = entity.Autor,
                        ISBN = entity.ISBN,
                        Anschaffungsdatum = entity.Anschaffungsdatum,
                        Genre = (eGenre)entity.Genre,
                        Sprache = (eSprache)entity.Sprache,
                        AnzahlExemplare = entity.AnzahlExemplare,
                        Gewicht = entity.Gewicht,
                        RaraSammlung = entity.RaraSammlung,
                        AusleiherId = entity.AusleiherId,
                    };
                    dtoListe.Add(dto);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return dtoListe;
        }

        public BuchDTO LadeBuchMittels(int id)
        {
            BuchDTO dtoBuch = null;
            _buchQueryService = new BuchQueryService();
            try
            {
                Buch entityBuch = _buchQueryService.LadeBuchAusDbMittels(id);
                dtoBuch = new BuchDTO()
                    {
                        Titel = entityBuch.Titel,
                        Autor = entityBuch.Autor,
                        ISBN = entityBuch.ISBN,
                        Anschaffungsdatum = entityBuch.Anschaffungsdatum,
                        Genre = (eGenre)entityBuch.Genre,
                        Sprache = (eSprache)entityBuch.Sprache,
                        AnzahlExemplare = entityBuch.AnzahlExemplare,
                        Gewicht = entityBuch.Gewicht,
                        RaraSammlung = entityBuch.RaraSammlung,
                    };
                 
                }
            
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return dtoBuch;
        }

        public string SpeichereNeuesBuch(BuchDTO neuesBuch)
        {
            _buchAppService = new BuchAppService();
            var fehler = string.Empty;
            try
            {
                var entityBuch = new Buch()
                {
                    Titel = neuesBuch.Titel,
                    Autor = neuesBuch.Autor,
                    ISBN = neuesBuch.ISBN,
                    Anschaffungsdatum = neuesBuch.Anschaffungsdatum,
                    Genre = (int)neuesBuch.Genre,
                    Sprache = (int)neuesBuch.Sprache,
                    AnzahlExemplare = neuesBuch.AnzahlExemplare,
                    Gewicht = neuesBuch.Gewicht,
                    RaraSammlung = neuesBuch.RaraSammlung,
                    AusleiherId = neuesBuch.AusleiherId,
                };
                _buchAppService.SpeichereNeuesBuchInDb(entityBuch);

            }
            catch (Exception ex)
            {
                fehler = ex.Message;
            }
            return fehler;
        }
    }
}
