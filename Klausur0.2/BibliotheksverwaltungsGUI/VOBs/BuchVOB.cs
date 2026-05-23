using Bibliotheksverwaltung.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotheksverwaltungsGUI.VOBs
{
    public class BuchVOB
    {
        public string Titel { get; set; }

        public string Autor { get; set; }

        public string ISBN { get; set; }

        public DateTime Anschaffungsdatum { get; set; }

        public eGenre Genre { get; set; }

        public eSprache Sprache { get; set; }

        public int AnzahlExemplare { get; set; }

        public decimal Gewicht { get; set; }

        public bool RaraSammlung { get; set; }

        public int? AusleiherId { get; set; }

        public string Ausleiher {  get; set; }


    }
}
