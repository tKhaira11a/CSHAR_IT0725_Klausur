using BibliotheksverwaltungsWCFServer.Data;
using BibliotheksverwaltungsWCFServer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotheksverwaltungsWCFServer.AppService
{
    public class BuchAppService
    {
        internal void SpeichereNeuesBuchInDb(Buch entityBuch)
        {
            using (var db = new BibliothekContext())
            {
                db.Buecher.Add(entityBuch);
                db.SaveChanges();
            }
        }
    }
}
