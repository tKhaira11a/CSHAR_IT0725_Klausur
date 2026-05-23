using Bibliotheksverwaltung.DTOs;
using Bibliotheksverwaltung.Enums;
using BibliotheksverwaltungInterface.Contracts;
using BibliotheksverwaltungsGUI.Modells;
using BibliotheksverwaltungsGUI.VOBs;
using System;
using System.Collections.Generic;
using System.IdentityModel.Metadata;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BibliotheksverwaltungsGUI.Controller
{
    public class BibliothekController
    {

        IBibliotheksWCFService _client;
        public BibliothekController()
        {

            var binding = new NetTcpBinding();
            var endpoint = new EndpointAddress("net.tcp://localhost:9000/BibliotheksWCFService");

            var factory = new ChannelFactory<IBibliotheksWCFService>(binding, endpoint);
            _client = factory.CreateChannel();
            
        }

        public ICollection<BuchVOB> LadeAlleBuecherInGrid()
        {
            ICollection<BuchVOB> vobListe = new List<BuchVOB>();
            ICollection<BuchDTO> dtoListe = new List<BuchDTO>();
            try
            {
                dtoListe = _client.LadeAlleBuecher();
                foreach (var dto in dtoListe)
                {
                    BuchVOB vob = new BuchVOB()
                    {
                        Titel = dto.Titel,
                        Autor = dto.Autor,
                        ISBN = dto.ISBN,
                        Anschaffungsdatum = dto.Anschaffungsdatum,
                        Genre = dto.Genre,
                        Sprache = dto.Sprache,
                        AnzahlExemplare = dto.AnzahlExemplare,
                        Gewicht = dto.Gewicht,
                        RaraSammlung = dto.RaraSammlung,
                        AusleiherId = dto.AusleiherId,
                    };
                    vobListe.Add(vob);
                }
            }
            catch (Exception)
            {
                throw;
            }


            return vobListe;
        }

        public string SpeichereNeuesBuch(BuchModell buchModell)
        {
            var fehler = string.Empty;
            BuchDTO buchDTO = new BuchDTO()
            {
                Titel = buchModell.Titel,
                Autor = buchModell.Autor,
                ISBN = buchModell.ISBN,
                Anschaffungsdatum = buchModell.Anschaffungsdatum,
                Genre = buchModell.Genre,
                Sprache = buchModell.Sprache,
                AnzahlExemplare = buchModell.AnzahlExemplare,
                Gewicht = buchModell.Gewicht,
                RaraSammlung = buchModell.RaraSammlung,
                AusleiherId = buchModell.AusleiherId,
            };
            try
            {
                fehler = _client.SpeichereNeuesBuch(buchDTO);
            }
            catch (Exception ex)
            {
                fehler = ex.Message;
            }
            return fehler;
        }
    

        public ICollection<AusleiherVOB> LadeAlleAusleiherInListe()
            {
                ICollection<AusleiherVOB> vobListe = new List<AusleiherVOB>();
                ICollection<AusleiherDTO> dtoListe = new List<AusleiherDTO>();
                try
                {
                    dtoListe = _client.LadeAlleAusleiher();
                    foreach (var dto in dtoListe)
                    {
                        AusleiherVOB vob = new AusleiherVOB()
                        {
                            Id = dto.Id,
                            Vorname = dto.Vorname,
                            Nachname = dto.Nachname,
                        };
                        vobListe.Add(vob);
                    }
                }
                catch (Exception)
                {
                    throw;
                }


                return vobListe;
            }


    }
}

