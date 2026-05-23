using BibliotheksverwaltungsWCFServer.Data;
using BibliotheksverwaltungsWCFServer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotheksverwaltungsWCFServer.QueryService
{
    public class AusleiherQueryService
    {
        internal ICollection<Ausleiher> LadeAlleAusleiherAusDb()
        {
            ICollection<Ausleiher> entityListe = new List<Ausleiher>();
            using (var db = new BibliothekContext())
            {
                entityListe = db.Ausleiher.ToList();
            }
            return entityListe;
        }
    }
}
