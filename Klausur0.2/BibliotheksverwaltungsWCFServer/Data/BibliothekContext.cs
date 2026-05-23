using BibliotheksverwaltungsWCFServer.Entitys;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotheksverwaltungsWCFServer.Data
{
    internal class BibliothekContext : DbContext
    {
        public BibliothekContext() : base("name=Bibliotheksverwaltung")
        {
        }
        public DbSet<Buch> Buecher { get; set; }
        public DbSet<Ausleiher> Ausleiher { get; set; }
    }
}
