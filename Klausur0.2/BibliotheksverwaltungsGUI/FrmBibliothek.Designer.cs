namespace BibliotheksverwaltungsGUI
{
    partial class FrmBibliothek
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmBibliothek));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.dgvBuecherliste = new System.Windows.Forms.DataGridView();
            this.bsBuecherliste = new System.Windows.Forms.BindingSource(this.components);
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.tbGewicht = new System.Windows.Forms.TextBox();
            this.cbSprache = new System.Windows.Forms.ComboBox();
            this.tbISBN = new System.Windows.Forms.TextBox();
            this.tbAutor = new System.Windows.Forms.TextBox();
            this.lblTitel = new System.Windows.Forms.Label();
            this.lblAutor = new System.Windows.Forms.Label();
            this.lblISBN = new System.Windows.Forms.Label();
            this.lblAnschaffungsdatum = new System.Windows.Forms.Label();
            this.lblGenre = new System.Windows.Forms.Label();
            this.lblSprache = new System.Windows.Forms.Label();
            this.lblAnzahlExemplare = new System.Windows.Forms.Label();
            this.lblGewicht = new System.Windows.Forms.Label();
            this.lblRaraSammlung = new System.Windows.Forms.Label();
            this.lblAusleiher = new System.Windows.Forms.Label();
            this.btnSpeichern = new System.Windows.Forms.Button();
            this.tbTitel = new System.Windows.Forms.TextBox();
            this.dtpAnschaffungsdatum = new System.Windows.Forms.DateTimePicker();
            this.cbGenre = new System.Windows.Forms.ComboBox();
            this.tbAnzahlExemplare = new System.Windows.Forms.TextBox();
            this.chbRara = new System.Windows.Forms.CheckBox();
            this.cbAusleiher = new System.Windows.Forms.ComboBox();
            this.bsAusleiher = new System.Windows.Forms.BindingSource(this.components);
            this.titelDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.autorDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iSBNDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.anschaffungsdatumDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.genreDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.spracheDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.anzahlExemplareDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gewichtDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.raraSammlungDataGridViewCheckBoxColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ausleiherIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ausleiherDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBuecherliste)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsBuecherliste)).BeginInit();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bsAusleiher)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.dgvBuecherliste, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(12, 12);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1208, 802);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // dgvBuecherliste
            // 
            this.dgvBuecherliste.AutoGenerateColumns = false;
            this.dgvBuecherliste.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBuecherliste.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.titelDataGridViewTextBoxColumn,
            this.autorDataGridViewTextBoxColumn,
            this.iSBNDataGridViewTextBoxColumn,
            this.anschaffungsdatumDataGridViewTextBoxColumn,
            this.genreDataGridViewTextBoxColumn,
            this.spracheDataGridViewTextBoxColumn,
            this.anzahlExemplareDataGridViewTextBoxColumn,
            this.gewichtDataGridViewTextBoxColumn,
            this.raraSammlungDataGridViewCheckBoxColumn,
            this.ausleiherIdDataGridViewTextBoxColumn,
            this.ausleiherDataGridViewTextBoxColumn});
            this.dgvBuecherliste.DataSource = this.bsBuecherliste;
            this.dgvBuecherliste.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBuecherliste.Location = new System.Drawing.Point(3, 404);
            this.dgvBuecherliste.Name = "dgvBuecherliste";
            this.dgvBuecherliste.Size = new System.Drawing.Size(1202, 395);
            this.dgvBuecherliste.TabIndex = 0;
            // 
            // bsBuecherliste
            // 
            this.bsBuecherliste.DataSource = typeof(BibliotheksverwaltungsGUI.VOBs.BuchVOB);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 3;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel3, 1, 0);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1202, 395);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.tbGewicht, 1, 7);
            this.tableLayoutPanel3.Controls.Add(this.cbSprache, 1, 5);
            this.tableLayoutPanel3.Controls.Add(this.tbISBN, 1, 2);
            this.tableLayoutPanel3.Controls.Add(this.tbAutor, 1, 1);
            this.tableLayoutPanel3.Controls.Add(this.lblTitel, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.lblAutor, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.lblISBN, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.lblAnschaffungsdatum, 0, 3);
            this.tableLayoutPanel3.Controls.Add(this.lblGenre, 0, 4);
            this.tableLayoutPanel3.Controls.Add(this.lblSprache, 0, 5);
            this.tableLayoutPanel3.Controls.Add(this.lblAnzahlExemplare, 0, 6);
            this.tableLayoutPanel3.Controls.Add(this.lblGewicht, 0, 7);
            this.tableLayoutPanel3.Controls.Add(this.lblRaraSammlung, 0, 8);
            this.tableLayoutPanel3.Controls.Add(this.lblAusleiher, 0, 9);
            this.tableLayoutPanel3.Controls.Add(this.btnSpeichern, 1, 10);
            this.tableLayoutPanel3.Controls.Add(this.tbTitel, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.dtpAnschaffungsdatum, 1, 3);
            this.tableLayoutPanel3.Controls.Add(this.cbGenre, 1, 4);
            this.tableLayoutPanel3.Controls.Add(this.tbAnzahlExemplare, 1, 6);
            this.tableLayoutPanel3.Controls.Add(this.chbRara, 1, 8);
            this.tableLayoutPanel3.Controls.Add(this.cbAusleiher, 1, 9);
            this.tableLayoutPanel3.Location = new System.Drawing.Point(303, 3);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 11;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.Size = new System.Drawing.Size(595, 389);
            this.tableLayoutPanel3.TabIndex = 0;
            // 
            // tbGewicht
            // 
            this.tbGewicht.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbGewicht.Location = new System.Drawing.Point(300, 187);
            this.tbGewicht.Name = "tbGewicht";
            this.tbGewicht.Size = new System.Drawing.Size(292, 20);
            this.tbGewicht.TabIndex = 18;
            // 
            // cbSprache
            // 
            this.cbSprache.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbSprache.FormattingEnabled = true;
            this.cbSprache.Location = new System.Drawing.Point(300, 134);
            this.cbSprache.Name = "cbSprache";
            this.cbSprache.Size = new System.Drawing.Size(292, 21);
            this.cbSprache.TabIndex = 16;
            // 
            // tbISBN
            // 
            this.tbISBN.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbISBN.Location = new System.Drawing.Point(300, 55);
            this.tbISBN.Name = "tbISBN";
            this.tbISBN.Size = new System.Drawing.Size(292, 20);
            this.tbISBN.TabIndex = 13;
            // 
            // tbAutor
            // 
            this.tbAutor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbAutor.Location = new System.Drawing.Point(300, 29);
            this.tbAutor.Name = "tbAutor";
            this.tbAutor.Size = new System.Drawing.Size(292, 20);
            this.tbAutor.TabIndex = 12;
            // 
            // lblTitel
            // 
            this.lblTitel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTitel.AutoSize = true;
            this.lblTitel.Location = new System.Drawing.Point(3, 6);
            this.lblTitel.Name = "lblTitel";
            this.lblTitel.Size = new System.Drawing.Size(30, 13);
            this.lblTitel.TabIndex = 0;
            this.lblTitel.Text = "Titel:";
            // 
            // lblAutor
            // 
            this.lblAutor.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblAutor.AutoSize = true;
            this.lblAutor.Location = new System.Drawing.Point(3, 32);
            this.lblAutor.Name = "lblAutor";
            this.lblAutor.Size = new System.Drawing.Size(35, 13);
            this.lblAutor.TabIndex = 1;
            this.lblAutor.Text = "Autor:";
            // 
            // lblISBN
            // 
            this.lblISBN.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblISBN.AutoSize = true;
            this.lblISBN.Location = new System.Drawing.Point(3, 58);
            this.lblISBN.Name = "lblISBN";
            this.lblISBN.Size = new System.Drawing.Size(35, 13);
            this.lblISBN.TabIndex = 2;
            this.lblISBN.Text = "ISBN:";
            // 
            // lblAnschaffungsdatum
            // 
            this.lblAnschaffungsdatum.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblAnschaffungsdatum.AutoSize = true;
            this.lblAnschaffungsdatum.Location = new System.Drawing.Point(3, 84);
            this.lblAnschaffungsdatum.Name = "lblAnschaffungsdatum";
            this.lblAnschaffungsdatum.Size = new System.Drawing.Size(104, 13);
            this.lblAnschaffungsdatum.TabIndex = 3;
            this.lblAnschaffungsdatum.Text = "Anschaffungsdatum:";
            // 
            // lblGenre
            // 
            this.lblGenre.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblGenre.AutoSize = true;
            this.lblGenre.Location = new System.Drawing.Point(3, 111);
            this.lblGenre.Name = "lblGenre";
            this.lblGenre.Size = new System.Drawing.Size(39, 13);
            this.lblGenre.TabIndex = 4;
            this.lblGenre.Text = "Genre:";
            // 
            // lblSprache
            // 
            this.lblSprache.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSprache.AutoSize = true;
            this.lblSprache.Location = new System.Drawing.Point(3, 138);
            this.lblSprache.Name = "lblSprache";
            this.lblSprache.Size = new System.Drawing.Size(50, 13);
            this.lblSprache.TabIndex = 5;
            this.lblSprache.Text = "Sprache:";
            // 
            // lblAnzahlExemplare
            // 
            this.lblAnzahlExemplare.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblAnzahlExemplare.AutoSize = true;
            this.lblAnzahlExemplare.Location = new System.Drawing.Point(3, 164);
            this.lblAnzahlExemplare.Name = "lblAnzahlExemplare";
            this.lblAnzahlExemplare.Size = new System.Drawing.Size(94, 13);
            this.lblAnzahlExemplare.TabIndex = 6;
            this.lblAnzahlExemplare.Text = "Anzahl Exemplare:";
            // 
            // lblGewicht
            // 
            this.lblGewicht.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblGewicht.AutoSize = true;
            this.lblGewicht.Location = new System.Drawing.Point(3, 190);
            this.lblGewicht.Name = "lblGewicht";
            this.lblGewicht.Size = new System.Drawing.Size(49, 13);
            this.lblGewicht.TabIndex = 7;
            this.lblGewicht.Text = "Gewicht:";
            // 
            // lblRaraSammlung
            // 
            this.lblRaraSammlung.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblRaraSammlung.AutoSize = true;
            this.lblRaraSammlung.Location = new System.Drawing.Point(3, 215);
            this.lblRaraSammlung.Name = "lblRaraSammlung";
            this.lblRaraSammlung.Size = new System.Drawing.Size(82, 13);
            this.lblRaraSammlung.TabIndex = 8;
            this.lblRaraSammlung.Text = "RaraSammlung:";
            // 
            // lblAusleiher
            // 
            this.lblAusleiher.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblAusleiher.AutoSize = true;
            this.lblAusleiher.Location = new System.Drawing.Point(3, 240);
            this.lblAusleiher.Name = "lblAusleiher";
            this.lblAusleiher.Size = new System.Drawing.Size(53, 13);
            this.lblAusleiher.TabIndex = 9;
            this.lblAusleiher.Text = "Ausleiher:";
            // 
            // btnSpeichern
            // 
            this.btnSpeichern.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSpeichern.Location = new System.Drawing.Point(482, 363);
            this.btnSpeichern.Name = "btnSpeichern";
            this.btnSpeichern.Size = new System.Drawing.Size(110, 23);
            this.btnSpeichern.TabIndex = 10;
            this.btnSpeichern.Text = "Buch speichern";
            this.btnSpeichern.UseVisualStyleBackColor = true;
            this.btnSpeichern.Click += new System.EventHandler(this.btnSpeichern_Click);
            // 
            // tbTitel
            // 
            this.tbTitel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbTitel.Location = new System.Drawing.Point(300, 3);
            this.tbTitel.Name = "tbTitel";
            this.tbTitel.Size = new System.Drawing.Size(292, 20);
            this.tbTitel.TabIndex = 11;
            // 
            // dtpAnschaffungsdatum
            // 
            this.dtpAnschaffungsdatum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpAnschaffungsdatum.Location = new System.Drawing.Point(300, 81);
            this.dtpAnschaffungsdatum.Name = "dtpAnschaffungsdatum";
            this.dtpAnschaffungsdatum.Size = new System.Drawing.Size(292, 20);
            this.dtpAnschaffungsdatum.TabIndex = 14;
            // 
            // cbGenre
            // 
            this.cbGenre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbGenre.FormattingEnabled = true;
            this.cbGenre.Location = new System.Drawing.Point(300, 107);
            this.cbGenre.Name = "cbGenre";
            this.cbGenre.Size = new System.Drawing.Size(292, 21);
            this.cbGenre.TabIndex = 15;
            // 
            // tbAnzahlExemplare
            // 
            this.tbAnzahlExemplare.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbAnzahlExemplare.Location = new System.Drawing.Point(300, 161);
            this.tbAnzahlExemplare.Name = "tbAnzahlExemplare";
            this.tbAnzahlExemplare.Size = new System.Drawing.Size(292, 20);
            this.tbAnzahlExemplare.TabIndex = 17;
            // 
            // chbRara
            // 
            this.chbRara.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chbRara.AutoSize = true;
            this.chbRara.Location = new System.Drawing.Point(300, 213);
            this.chbRara.Name = "chbRara";
            this.chbRara.Size = new System.Drawing.Size(37, 17);
            this.chbRara.TabIndex = 19;
            this.chbRara.Text = "Ja";
            this.chbRara.UseVisualStyleBackColor = true;
            // 
            // cbAusleiher
            // 
            this.cbAusleiher.DataSource = this.bsAusleiher;
            this.cbAusleiher.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbAusleiher.FormattingEnabled = true;
            this.cbAusleiher.Location = new System.Drawing.Point(300, 236);
            this.cbAusleiher.Name = "cbAusleiher";
            this.cbAusleiher.Size = new System.Drawing.Size(292, 21);
            this.cbAusleiher.TabIndex = 20;
            // 
            // bsAusleiher
            // 
            this.bsAusleiher.DataSource = typeof(BibliotheksverwaltungsGUI.VOBs.AusleiherVOB);
            // 
            // titelDataGridViewTextBoxColumn
            // 
            this.titelDataGridViewTextBoxColumn.DataPropertyName = "Titel";
            this.titelDataGridViewTextBoxColumn.HeaderText = "Titel";
            this.titelDataGridViewTextBoxColumn.Name = "titelDataGridViewTextBoxColumn";
            // 
            // autorDataGridViewTextBoxColumn
            // 
            this.autorDataGridViewTextBoxColumn.DataPropertyName = "Autor";
            this.autorDataGridViewTextBoxColumn.HeaderText = "Autor";
            this.autorDataGridViewTextBoxColumn.Name = "autorDataGridViewTextBoxColumn";
            // 
            // iSBNDataGridViewTextBoxColumn
            // 
            this.iSBNDataGridViewTextBoxColumn.DataPropertyName = "ISBN";
            this.iSBNDataGridViewTextBoxColumn.HeaderText = "ISBN";
            this.iSBNDataGridViewTextBoxColumn.Name = "iSBNDataGridViewTextBoxColumn";
            // 
            // anschaffungsdatumDataGridViewTextBoxColumn
            // 
            this.anschaffungsdatumDataGridViewTextBoxColumn.DataPropertyName = "Anschaffungsdatum";
            this.anschaffungsdatumDataGridViewTextBoxColumn.HeaderText = "Anschaffungsdatum";
            this.anschaffungsdatumDataGridViewTextBoxColumn.Name = "anschaffungsdatumDataGridViewTextBoxColumn";
            // 
            // genreDataGridViewTextBoxColumn
            // 
            this.genreDataGridViewTextBoxColumn.DataPropertyName = "Genre";
            this.genreDataGridViewTextBoxColumn.HeaderText = "Genre";
            this.genreDataGridViewTextBoxColumn.Name = "genreDataGridViewTextBoxColumn";
            // 
            // spracheDataGridViewTextBoxColumn
            // 
            this.spracheDataGridViewTextBoxColumn.DataPropertyName = "Sprache";
            this.spracheDataGridViewTextBoxColumn.HeaderText = "Sprache";
            this.spracheDataGridViewTextBoxColumn.Name = "spracheDataGridViewTextBoxColumn";
            // 
            // anzahlExemplareDataGridViewTextBoxColumn
            // 
            this.anzahlExemplareDataGridViewTextBoxColumn.DataPropertyName = "AnzahlExemplare";
            this.anzahlExemplareDataGridViewTextBoxColumn.HeaderText = "AnzahlExemplare";
            this.anzahlExemplareDataGridViewTextBoxColumn.Name = "anzahlExemplareDataGridViewTextBoxColumn";
            // 
            // gewichtDataGridViewTextBoxColumn
            // 
            this.gewichtDataGridViewTextBoxColumn.DataPropertyName = "Gewicht";
            this.gewichtDataGridViewTextBoxColumn.HeaderText = "Gewicht";
            this.gewichtDataGridViewTextBoxColumn.Name = "gewichtDataGridViewTextBoxColumn";
            // 
            // raraSammlungDataGridViewCheckBoxColumn
            // 
            this.raraSammlungDataGridViewCheckBoxColumn.DataPropertyName = "RaraSammlung";
            this.raraSammlungDataGridViewCheckBoxColumn.HeaderText = "RaraSammlung";
            this.raraSammlungDataGridViewCheckBoxColumn.Name = "raraSammlungDataGridViewCheckBoxColumn";
            // 
            // ausleiherIdDataGridViewTextBoxColumn
            // 
            this.ausleiherIdDataGridViewTextBoxColumn.DataPropertyName = "AusleiherId";
            this.ausleiherIdDataGridViewTextBoxColumn.HeaderText = "AusleiherId";
            this.ausleiherIdDataGridViewTextBoxColumn.Name = "ausleiherIdDataGridViewTextBoxColumn";
            // 
            // ausleiherDataGridViewTextBoxColumn
            // 
            this.ausleiherDataGridViewTextBoxColumn.DataPropertyName = "Ausleiher";
            this.ausleiherDataGridViewTextBoxColumn.HeaderText = "Ausleiher";
            this.ausleiherDataGridViewTextBoxColumn.Name = "ausleiherDataGridViewTextBoxColumn";
            // 
            // FrmBibliothek
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1232, 826);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmBibliothek";
            this.Text = "Bibliothek";
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBuecherliste)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsBuecherliste)).EndInit();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bsAusleiher)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.DataGridView dgvBuecherliste;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.TextBox tbGewicht;
        private System.Windows.Forms.ComboBox cbSprache;
        private System.Windows.Forms.TextBox tbISBN;
        private System.Windows.Forms.TextBox tbAutor;
        private System.Windows.Forms.Label lblTitel;
        private System.Windows.Forms.Label lblAutor;
        private System.Windows.Forms.Label lblISBN;
        private System.Windows.Forms.Label lblAnschaffungsdatum;
        private System.Windows.Forms.Label lblGenre;
        private System.Windows.Forms.Label lblSprache;
        private System.Windows.Forms.Label lblAnzahlExemplare;
        private System.Windows.Forms.Label lblGewicht;
        private System.Windows.Forms.Label lblRaraSammlung;
        private System.Windows.Forms.Label lblAusleiher;
        private System.Windows.Forms.Button btnSpeichern;
        private System.Windows.Forms.TextBox tbTitel;
        private System.Windows.Forms.DateTimePicker dtpAnschaffungsdatum;
        private System.Windows.Forms.ComboBox cbGenre;
        private System.Windows.Forms.TextBox tbAnzahlExemplare;
        private System.Windows.Forms.CheckBox chbRara;
        private System.Windows.Forms.ComboBox cbAusleiher;
        private System.Windows.Forms.BindingSource bsBuecherliste;
        private System.Windows.Forms.BindingSource bsAusleiher;
        private System.Windows.Forms.DataGridViewTextBoxColumn titelDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn autorDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iSBNDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn anschaffungsdatumDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn genreDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn spracheDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn anzahlExemplareDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn gewichtDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn raraSammlungDataGridViewCheckBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ausleiherIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ausleiherDataGridViewTextBoxColumn;
    }
}

