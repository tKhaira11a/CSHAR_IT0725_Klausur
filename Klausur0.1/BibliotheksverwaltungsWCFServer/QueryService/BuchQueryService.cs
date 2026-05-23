using BibliotheksverwaltungsWCFServer.Data;
using BibliotheksverwaltungsWCFServer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotheksverwaltungsWCFServer.QueryService
{
    public class BuchQueryService
    {
        internal ICollection<Buch> LadeAlleBuecherAusDb()
        {
            ICollection<Buch> entityListe = new List<Buch>();
            using (var db = new BibliothekContext())
            {
                entityListe = db.Buecher.ToList();
            }
            return entityListe;
        }

        internal Buch LadeBuchAusDbMittels(int id)
        {
            Buch entityBuch = new Buch();
            using (var db = new BibliothekContext())
            {
                entityBuch = db.Buecher.FirstOrDefault(b => b.Id == id);
            }
            return entityBuch;
        }
    }
}
