using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bibliotheksverwaltung.DTOs
{
    public class AusleiherDTO
    {
        public int Id { get; set; }

        public string Vorname  { get; set; }

        public string Nachname { get; set; }

        public int Kundennummer { get; set; }
    }
}
