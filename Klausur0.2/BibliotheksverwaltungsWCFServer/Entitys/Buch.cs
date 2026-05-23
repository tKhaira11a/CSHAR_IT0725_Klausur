using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotheksverwaltungsWCFServer.Entitys
{
    [Table("Buecher")]
    public class Buch
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        public string Titel { get; set; }
        [Required]
        public string Autor { get; set; }
        [Required]
        public string ISBN { get; set; }
        [Required]
        public DateTime Anschaffungsdatum { get; set; }
        [Required]
        public int Genre { get; set; }
        [Required]
        public int Sprache { get; set; }
        [Required]
        public int AnzahlExemplare { get; set; }
        [Required]
        public decimal Gewicht { get; set; }
        [Required]
        public bool RaraSammlung { get; set; }
        [ForeignKey("Ausleiher")]
        public int? AusleiherId { get; set; }
        public Ausleiher Ausleiher { get; set; }
    }
}
