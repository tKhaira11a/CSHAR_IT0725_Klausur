using Bibliotheksverwaltung.Enums;
using BibliotheksverwaltungInterface.Contracts;
using BibliotheksverwaltungsGUI.Controller;
using BibliotheksverwaltungsGUI.Modells;
using BibliotheksverwaltungsGUI.VOBs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IdentityModel.Metadata;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BibliotheksverwaltungsGUI
{
    public partial class FrmBibliothek : Form
    {
        BuchModell _buchModell;
        BibliothekController _controller;
        ICollection<BuchVOB> _buchListe;
        ICollection<AusleiherVOB> _ausleiherListe;

        public FrmBibliothek()
        {
            InitializeComponent();
            _controller = new BibliothekController();

            cbGenre.DataSource = Enum.GetValues(typeof(eGenre));
            cbSprache.DataSource = Enum.GetValues(typeof(eSprache));
            
            _ausleiherListe = _controller.LadeAlleAusleiherInListe();
            bsAusleiher.DataSource = _ausleiherListe;
            cbAusleiher.DisplayMember = "Nachname";
            cbAusleiher.SelectedIndex = -1;
          
            RefreshGrid();

        }

        private void RefreshGrid()
        {
            _buchListe = _controller.LadeAlleBuecherInGrid();
            bsBuecherliste.DataSource = _buchListe;
            SucheAusleiher();
            dgvBuecherliste.Columns[9].Visible = false;  // Column Namen ansprechen wäre irgendwie sinnvoller hab das leider nicht geschafft.
           
        }

        private void SucheAusleiher()
        {
            foreach (var item in _buchListe)
            {
                item.Ausleiher = _ausleiherListe.FirstOrDefault(a => a.Id == item.AusleiherId)?.Nachname ?? string.Empty;
            }
        }

        private void ResetForm() 
        {
            tbTitel.Text = string.Empty;
            tbAutor.Text = string.Empty;
            tbISBN.Text = string.Empty;
            dtpAnschaffungsdatum.Value = DateTime.Now;
            cbGenre.SelectedIndex = 0;
            cbSprache.SelectedIndex = 0;
            tbAnzahlExemplare.Text = string.Empty ;
            tbGewicht.Text = string.Empty ;
            chbRara.Checked = false;
            cbAusleiher.SelectedIndex = -1;
        }

        private void btnSpeichern_Click(object sender, EventArgs e)
        {
            var fehler = string.Empty;
            _buchModell = new BuchModell()
            {
                Titel = tbTitel.Text,
                Autor = tbAutor.Text,
                ISBN = tbISBN.Text,
                Anschaffungsdatum = dtpAnschaffungsdatum.Value,
                Genre = (eGenre)cbGenre.SelectedItem,
                Sprache = (eSprache)cbSprache.SelectedItem,
                AnzahlExemplare = int.Parse(tbAnzahlExemplare.Text),
                Gewicht = decimal.Parse(tbGewicht.Text),
                RaraSammlung = chbRara.Checked,
                AusleiherId = cbAusleiher.SelectedIndex,  // Nur zum Testen 
               
            };
            try
            {
                _controller.SpeichereNeuesBuch(_buchModell);
            }
            catch (Exception ex)
            {
                  fehler = ex.Message;
            }
            if (string.IsNullOrEmpty(fehler))
            {
                MessageBox.Show("Buch erfolgreich gespeichert.", "Erfolg", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshGrid();
                ResetForm();
            }
            else
            {
                MessageBox.Show("Fehler" + fehler, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
