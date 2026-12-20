namespace AvtomobilIcaresi
{
    partial class IcareForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlBaslig = new System.Windows.Forms.Panel();
            this.lblBaslig = new System.Windows.Forms.Label();
            this.lblBasligAlt = new System.Windows.Forms.Label();
            this.pnlAlt = new System.Windows.Forms.Panel();
            this.pnlAltXett = new System.Windows.Forms.Panel();
            this.btnLegv = new AvtomobilIcaresi.YumruDuyme();
            this.btnYaddaSaxla = new AvtomobilIcaresi.YumruDuyme();
            this.lblMasin = new System.Windows.Forms.Label();
            this.cmbMasin = new System.Windows.Forms.ComboBox();
            this.lblMusteri = new System.Windows.Forms.Label();
            this.cmbMusteri = new System.Windows.Forms.ComboBox();
            this.lblBaslama = new System.Windows.Forms.Label();
            this.dtpBaslama = new System.Windows.Forms.DateTimePicker();
            this.lblBitme = new System.Windows.Forms.Label();
            this.dtpBitme = new System.Windows.Forms.DateTimePicker();
            this.pnlOnizleme = new System.Windows.Forms.Panel();
            this.lblOnizlemeSekilYoxdur = new System.Windows.Forms.Label();
            this.pbOnizleme = new System.Windows.Forms.PictureBox();
            this.lblOnizlemeAd = new System.Windows.Forms.Label();
            this.lblOnizlemeMelumat = new System.Windows.Forms.Label();
            this.lblEndirimQeyd = new System.Windows.Forms.Label();
            this.pnlXulase = new AvtomobilIcaresi.YumruPanel();
            this.lblXulaseBaslig = new System.Windows.Forms.Label();
            this.lblGunlukQiymetAd = new System.Windows.Forms.Label();
            this.lblGunlukQiymetDeyer = new System.Windows.Forms.Label();
            this.lblGunSayiAd = new System.Windows.Forms.Label();
            this.lblGunSayiDeyer = new System.Windows.Forms.Label();
            this.lblAraCemAd = new System.Windows.Forms.Label();
            this.lblAraCemDeyer = new System.Windows.Forms.Label();
            this.lblEndirimAd = new System.Windows.Forms.Label();
            this.lblEndirimDeyer = new System.Windows.Forms.Label();
            this.pnlXulaseXett = new System.Windows.Forms.Panel();
            this.lblUmumiAd = new System.Windows.Forms.Label();
            this.lblUmumiMebleg = new System.Windows.Forms.Label();
            this.lblXulaseQeyd = new System.Windows.Forms.Label();
            this.pnlBaslig.SuspendLayout();
            this.pnlAlt.SuspendLayout();
            this.pnlOnizleme.SuspendLayout();
            this.pnlXulase.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbOnizleme)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlBaslig
            // 
            this.pnlBaslig.BackColor = AvtomobilIcaresi.Tema.Qara;
            this.pnlBaslig.Controls.Add(this.lblBaslig);
            this.pnlBaslig.Controls.Add(this.lblBasligAlt);
            this.pnlBaslig.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBaslig.Location = new System.Drawing.Point(0, 0);
            this.pnlBaslig.Name = "pnlBaslig";
            this.pnlBaslig.Size = new System.Drawing.Size(820, 76);
            this.pnlBaslig.TabIndex = 100;
            // 
            // lblBaslig
            // 
            this.lblBaslig.AutoSize = true;
            this.lblBaslig.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblBaslig.ForeColor = System.Drawing.Color.White;
            this.lblBaslig.Location = new System.Drawing.Point(24, 14);
            this.lblBaslig.Name = "lblBaslig";
            this.lblBaslig.TabIndex = 201;
            this.lblBaslig.Text = "Yeni icarə";
            // 
            // lblBasligAlt
            // 
            this.lblBasligAlt.AutoSize = true;
            this.lblBasligAlt.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblBasligAlt.ForeColor = AvtomobilIcaresi.Tema.YaziAcig;
            this.lblBasligAlt.Location = new System.Drawing.Point(26, 46);
            this.lblBasligAlt.Name = "lblBasligAlt";
            this.lblBasligAlt.TabIndex = 202;
            this.lblBasligAlt.Text = "Maşın, müştəri və tarixləri seçin — məbləğ avtomatik hesablanır";
            // 
            // pnlAlt
            // 
            this.pnlAlt.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.pnlAlt.Controls.Add(this.pnlAltXett);
            this.pnlAlt.Controls.Add(this.btnLegv);
            this.pnlAlt.Controls.Add(this.btnYaddaSaxla);
            this.pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAlt.Location = new System.Drawing.Point(0, 508);
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.Size = new System.Drawing.Size(820, 72);
            this.pnlAlt.TabIndex = 99;
            // 
            // pnlAltXett
            // 
            this.pnlAltXett.BackColor = AvtomobilIcaresi.Tema.Xett;
            this.pnlAltXett.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAltXett.Location = new System.Drawing.Point(0, 0);
            this.pnlAltXett.Name = "pnlAltXett";
            this.pnlAltXett.Size = new System.Drawing.Size(820, 1);
            this.pnlAltXett.TabIndex = 0;
            // 
            // btnLegv
            // 
            this.btnLegv.BackColor = AvtomobilIcaresi.Tema.Ag;
            this.btnLegv.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLegv.FlatAppearance.BorderColor = AvtomobilIcaresi.Tema.XettQalin;
            this.btnLegv.FlatAppearance.MouseDownBackColor = AvtomobilIcaresi.Tema.Xett;
            this.btnLegv.FlatAppearance.MouseOverBackColor = AvtomobilIcaresi.Tema.Fon;
            this.btnLegv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLegv.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnLegv.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.btnLegv.Location = new System.Drawing.Point(466, 15);
            this.btnLegv.Name = "btnLegv";
            this.btnLegv.Size = new System.Drawing.Size(120, 42);
            this.btnLegv.TabIndex = 50;
            this.btnLegv.Text = "Ləğv et";
            this.btnLegv.UseVisualStyleBackColor = false;
            // 
            // btnYaddaSaxla
            // 
            this.btnYaddaSaxla.BackColor = AvtomobilIcaresi.Tema.Esas;
            this.btnYaddaSaxla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYaddaSaxla.FlatAppearance.BorderSize = 0;
            this.btnYaddaSaxla.FlatAppearance.MouseDownBackColor = AvtomobilIcaresi.Tema.EsasBasili;
            this.btnYaddaSaxla.FlatAppearance.MouseOverBackColor = AvtomobilIcaresi.Tema.EsasHover;
            this.btnYaddaSaxla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYaddaSaxla.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnYaddaSaxla.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.btnYaddaSaxla.Location = new System.Drawing.Point(596, 15);
            this.btnYaddaSaxla.Name = "btnYaddaSaxla";
            this.btnYaddaSaxla.Size = new System.Drawing.Size(200, 42);
            this.btnYaddaSaxla.TabIndex = 50;
            this.btnYaddaSaxla.Text = "✔  İcarəni təsdiqlə";
            this.btnYaddaSaxla.UseVisualStyleBackColor = false;
            this.btnYaddaSaxla.Click += new System.EventHandler(this.btnYaddaSaxla_Click);
            // 
            // lblMasin
            // 
            this.lblMasin.AutoSize = true;
            this.lblMasin.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblMasin.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.lblMasin.Location = new System.Drawing.Point(23, 96);
            this.lblMasin.Name = "lblMasin";
            this.lblMasin.TabIndex = 207;
            this.lblMasin.Text = "Maşın (yalnız mövcud olanlar) *";
            // 
            // cmbMasin
            // 
            this.cmbMasin.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.cmbMasin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbMasin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMasin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbMasin.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbMasin.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.cmbMasin.FormattingEnabled = true;
            this.cmbMasin.Location = new System.Drawing.Point(24, 120);
            this.cmbMasin.Name = "cmbMasin";
            this.cmbMasin.Size = new System.Drawing.Size(440, 29);
            this.cmbMasin.TabIndex = 0;
            this.cmbMasin.SelectedIndexChanged += new System.EventHandler(this.cmbMasin_SelectedIndexChanged);
            // 
            // lblMusteri
            // 
            this.lblMusteri.AutoSize = true;
            this.lblMusteri.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblMusteri.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.lblMusteri.Location = new System.Drawing.Point(23, 164);
            this.lblMusteri.Name = "lblMusteri";
            this.lblMusteri.TabIndex = 209;
            this.lblMusteri.Text = "Müştəri *   (yeni müştəri qeydiyyatı yalnız Müştərilər bölməsindədir)";
            // 
            // cmbMusteri
            // 
            this.cmbMusteri.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.cmbMusteri.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbMusteri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMusteri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbMusteri.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbMusteri.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.cmbMusteri.FormattingEnabled = true;
            this.cmbMusteri.Location = new System.Drawing.Point(24, 188);
            this.cmbMusteri.Name = "cmbMusteri";
            this.cmbMusteri.Size = new System.Drawing.Size(440, 29);
            this.cmbMusteri.TabIndex = 1;
            // 
            // 
            // lblBaslama
            // 
            this.lblBaslama.AutoSize = true;
            this.lblBaslama.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblBaslama.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.lblBaslama.Location = new System.Drawing.Point(23, 232);
            this.lblBaslama.Name = "lblBaslama";
            this.lblBaslama.TabIndex = 212;
            this.lblBaslama.Text = "Başlama tarixi";
            // 
            // dtpBaslama
            // 
            this.dtpBaslama.CustomFormat = "dd.MM.yyyy";
            this.dtpBaslama.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.dtpBaslama.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBaslama.Location = new System.Drawing.Point(24, 256);
            this.dtpBaslama.Name = "dtpBaslama";
            this.dtpBaslama.Size = new System.Drawing.Size(210, 28);
            this.dtpBaslama.TabIndex = 3;
            this.dtpBaslama.ValueChanged += new System.EventHandler(this.cmbMasin_SelectedIndexChanged);
            // 
            // lblBitme
            // 
            this.lblBitme.AutoSize = true;
            this.lblBitme.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblBitme.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.lblBitme.Location = new System.Drawing.Point(253, 232);
            this.lblBitme.Name = "lblBitme";
            this.lblBitme.TabIndex = 214;
            this.lblBitme.Text = "Qaytarılma tarixi";
            // 
            // dtpBitme
            // 
            this.dtpBitme.CustomFormat = "dd.MM.yyyy";
            this.dtpBitme.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.dtpBitme.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBitme.Location = new System.Drawing.Point(254, 256);
            this.dtpBitme.Name = "dtpBitme";
            this.dtpBitme.Size = new System.Drawing.Size(210, 28);
            this.dtpBitme.TabIndex = 4;
            this.dtpBitme.ValueChanged += new System.EventHandler(this.cmbMasin_SelectedIndexChanged);
            // 
            // pnlOnizleme
            // 
            this.pnlOnizleme.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.pnlOnizleme.Controls.Add(this.lblOnizlemeSekilYoxdur);
            this.pnlOnizleme.Controls.Add(this.pbOnizleme);
            this.pnlOnizleme.Controls.Add(this.lblOnizlemeAd);
            this.pnlOnizleme.Controls.Add(this.lblOnizlemeMelumat);
            this.pnlOnizleme.Location = new System.Drawing.Point(24, 304);
            this.pnlOnizleme.Name = "pnlOnizleme";
            this.pnlOnizleme.Size = new System.Drawing.Size(440, 150);
            this.pnlOnizleme.TabIndex = 316;
            // 
            // lblOnizlemeSekilYoxdur
            // 
            this.lblOnizlemeSekilYoxdur.BackColor = AvtomobilIcaresi.Tema.Xett;
            this.lblOnizlemeSekilYoxdur.Font = new System.Drawing.Font("Segoe UI Emoji", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblOnizlemeSekilYoxdur.ForeColor = AvtomobilIcaresi.Tema.YaziAcig;
            this.lblOnizlemeSekilYoxdur.Location = new System.Drawing.Point(0, 0);
            this.lblOnizlemeSekilYoxdur.Name = "lblOnizlemeSekilYoxdur";
            this.lblOnizlemeSekilYoxdur.Size = new System.Drawing.Size(200, 150);
            this.lblOnizlemeSekilYoxdur.TabIndex = 217;
            this.lblOnizlemeSekilYoxdur.Text = "🚗";
            this.lblOnizlemeSekilYoxdur.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pbOnizleme
            // 
            this.pbOnizleme.BackColor = AvtomobilIcaresi.Tema.Fon;
            this.pbOnizleme.Location = new System.Drawing.Point(0, 0);
            this.pbOnizleme.Name = "pbOnizleme";
            this.pbOnizleme.Size = new System.Drawing.Size(200, 150);
            this.pbOnizleme.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbOnizleme.TabIndex = 318;
            this.pbOnizleme.TabStop = false;
            // 
            // lblOnizlemeAd
            // 
            this.lblOnizlemeAd.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblOnizlemeAd.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.lblOnizlemeAd.Location = new System.Drawing.Point(214, 14);
            this.lblOnizlemeAd.Name = "lblOnizlemeAd";
            this.lblOnizlemeAd.Size = new System.Drawing.Size(216, 26);
            this.lblOnizlemeAd.TabIndex = 219;
            this.lblOnizlemeAd.Text = "Maşın seçilməyib";
            // 
            // lblOnizlemeMelumat
            // 
            this.lblOnizlemeMelumat.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblOnizlemeMelumat.ForeColor = AvtomobilIcaresi.Tema.YaziBoz;
            this.lblOnizlemeMelumat.Location = new System.Drawing.Point(215, 44);
            this.lblOnizlemeMelumat.Name = "lblOnizlemeMelumat";
            this.lblOnizlemeMelumat.Size = new System.Drawing.Size(215, 96);
            this.lblOnizlemeMelumat.TabIndex = 220;
            this.lblOnizlemeMelumat.Text = "Siyahıdan maşın seçin";
            // 
            // lblEndirimQeyd
            // 
            this.lblEndirimQeyd.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblEndirimQeyd.ForeColor = AvtomobilIcaresi.Tema.YaziBoz;
            this.lblEndirimQeyd.Location = new System.Drawing.Point(24, 464);
            this.lblEndirimQeyd.Name = "lblEndirimQeyd";
            this.lblEndirimQeyd.Size = new System.Drawing.Size(440, 40);
            this.lblEndirimQeyd.TabIndex = 221;
            this.lblEndirimQeyd.Text = "💡  7 gündən çox icarədə 10%, 30 gündən çox icarədə 20% endirim avtomatik tətbiq olunur.";
            // 
            // pnlXulase
            // 
            this.pnlXulase.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.pnlXulase.Controls.Add(this.lblXulaseBaslig);
            this.pnlXulase.Controls.Add(this.lblGunlukQiymetAd);
            this.pnlXulase.Controls.Add(this.lblGunlukQiymetDeyer);
            this.pnlXulase.Controls.Add(this.lblGunSayiAd);
            this.pnlXulase.Controls.Add(this.lblGunSayiDeyer);
            this.pnlXulase.Controls.Add(this.lblAraCemAd);
            this.pnlXulase.Controls.Add(this.lblAraCemDeyer);
            this.pnlXulase.Controls.Add(this.lblEndirimAd);
            this.pnlXulase.Controls.Add(this.lblEndirimDeyer);
            this.pnlXulase.Controls.Add(this.pnlXulaseXett);
            this.pnlXulase.Controls.Add(this.lblUmumiAd);
            this.pnlXulase.Controls.Add(this.lblUmumiMebleg);
            this.pnlXulase.Controls.Add(this.lblXulaseQeyd);
            this.pnlXulase.Location = new System.Drawing.Point(488, 96);
            this.pnlXulase.Name = "pnlXulase";
            this.pnlXulase.Size = new System.Drawing.Size(308, 408);
            this.pnlXulase.TabIndex = 322;
            // 
            // lblXulaseBaslig
            // 
            this.lblXulaseBaslig.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblXulaseBaslig.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.lblXulaseBaslig.Location = new System.Drawing.Point(18, 16);
            this.lblXulaseBaslig.Name = "lblXulaseBaslig";
            this.lblXulaseBaslig.Size = new System.Drawing.Size(272, 28);
            this.lblXulaseBaslig.TabIndex = 223;
            this.lblXulaseBaslig.Text = "🧾  Ödəniş xülasəsi";
            // 
            // lblGunlukQiymetAd
            // 
            this.lblGunlukQiymetAd.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblGunlukQiymetAd.ForeColor = AvtomobilIcaresi.Tema.YaziBoz;
            this.lblGunlukQiymetAd.Location = new System.Drawing.Point(18, 64);
            this.lblGunlukQiymetAd.Name = "lblGunlukQiymetAd";
            this.lblGunlukQiymetAd.Size = new System.Drawing.Size(140, 26);
            this.lblGunlukQiymetAd.TabIndex = 224;
            this.lblGunlukQiymetAd.Text = "Günlük qiymət";
            this.lblGunlukQiymetAd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGunlukQiymetDeyer
            // 
            this.lblGunlukQiymetDeyer.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblGunlukQiymetDeyer.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.lblGunlukQiymetDeyer.Location = new System.Drawing.Point(158, 64);
            this.lblGunlukQiymetDeyer.Name = "lblGunlukQiymetDeyer";
            this.lblGunlukQiymetDeyer.Size = new System.Drawing.Size(132, 26);
            this.lblGunlukQiymetDeyer.TabIndex = 225;
            this.lblGunlukQiymetDeyer.Text = "0 ₼";
            this.lblGunlukQiymetDeyer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblGunSayiAd
            // 
            this.lblGunSayiAd.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblGunSayiAd.ForeColor = AvtomobilIcaresi.Tema.YaziBoz;
            this.lblGunSayiAd.Location = new System.Drawing.Point(18, 100);
            this.lblGunSayiAd.Name = "lblGunSayiAd";
            this.lblGunSayiAd.Size = new System.Drawing.Size(140, 26);
            this.lblGunSayiAd.TabIndex = 226;
            this.lblGunSayiAd.Text = "Gün sayı";
            this.lblGunSayiAd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGunSayiDeyer
            // 
            this.lblGunSayiDeyer.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblGunSayiDeyer.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.lblGunSayiDeyer.Location = new System.Drawing.Point(158, 100);
            this.lblGunSayiDeyer.Name = "lblGunSayiDeyer";
            this.lblGunSayiDeyer.Size = new System.Drawing.Size(132, 26);
            this.lblGunSayiDeyer.TabIndex = 227;
            this.lblGunSayiDeyer.Text = "0";
            this.lblGunSayiDeyer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblAraCemAd
            // 
            this.lblAraCemAd.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblAraCemAd.ForeColor = AvtomobilIcaresi.Tema.YaziBoz;
            this.lblAraCemAd.Location = new System.Drawing.Point(18, 136);
            this.lblAraCemAd.Name = "lblAraCemAd";
            this.lblAraCemAd.Size = new System.Drawing.Size(140, 26);
            this.lblAraCemAd.TabIndex = 228;
            this.lblAraCemAd.Text = "Ara cəm";
            this.lblAraCemAd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAraCemDeyer
            // 
            this.lblAraCemDeyer.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblAraCemDeyer.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.lblAraCemDeyer.Location = new System.Drawing.Point(158, 136);
            this.lblAraCemDeyer.Name = "lblAraCemDeyer";
            this.lblAraCemDeyer.Size = new System.Drawing.Size(132, 26);
            this.lblAraCemDeyer.TabIndex = 229;
            this.lblAraCemDeyer.Text = "0 ₼";
            this.lblAraCemDeyer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblEndirimAd
            // 
            this.lblEndirimAd.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblEndirimAd.ForeColor = AvtomobilIcaresi.Tema.YaziBoz;
            this.lblEndirimAd.Location = new System.Drawing.Point(18, 172);
            this.lblEndirimAd.Name = "lblEndirimAd";
            this.lblEndirimAd.Size = new System.Drawing.Size(140, 26);
            this.lblEndirimAd.TabIndex = 230;
            this.lblEndirimAd.Text = "Endirim";
            this.lblEndirimAd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblEndirimDeyer
            // 
            this.lblEndirimDeyer.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblEndirimDeyer.ForeColor = AvtomobilIcaresi.Tema.YasilOrta;
            this.lblEndirimDeyer.Location = new System.Drawing.Point(158, 172);
            this.lblEndirimDeyer.Name = "lblEndirimDeyer";
            this.lblEndirimDeyer.Size = new System.Drawing.Size(132, 26);
            this.lblEndirimDeyer.TabIndex = 231;
            this.lblEndirimDeyer.Text = "0 ₼";
            this.lblEndirimDeyer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlXulaseXett
            // 
            this.pnlXulaseXett.BackColor = AvtomobilIcaresi.Tema.XettQalin;
            this.pnlXulaseXett.Location = new System.Drawing.Point(18, 216);
            this.pnlXulaseXett.Name = "pnlXulaseXett";
            this.pnlXulaseXett.Size = new System.Drawing.Size(272, 1);
            this.pnlXulaseXett.TabIndex = 332;
            // 
            // lblUmumiAd
            // 
            this.lblUmumiAd.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblUmumiAd.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.lblUmumiAd.Location = new System.Drawing.Point(18, 232);
            this.lblUmumiAd.Name = "lblUmumiAd";
            this.lblUmumiAd.Size = new System.Drawing.Size(272, 22);
            this.lblUmumiAd.TabIndex = 233;
            this.lblUmumiAd.Text = "Ödəniləcək məbləğ";
            // 
            // lblUmumiMebleg
            // 
            this.lblUmumiMebleg.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblUmumiMebleg.ForeColor = AvtomobilIcaresi.Tema.EsasHover;
            this.lblUmumiMebleg.Location = new System.Drawing.Point(14, 256);
            this.lblUmumiMebleg.Name = "lblUmumiMebleg";
            this.lblUmumiMebleg.Size = new System.Drawing.Size(280, 56);
            this.lblUmumiMebleg.TabIndex = 234;
            this.lblUmumiMebleg.Text = "0 ₼";
            this.lblUmumiMebleg.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblXulaseQeyd
            // 
            this.lblXulaseQeyd.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblXulaseQeyd.ForeColor = AvtomobilIcaresi.Tema.YaziAcig;
            this.lblXulaseQeyd.Location = new System.Drawing.Point(18, 330);
            this.lblXulaseQeyd.Name = "lblXulaseQeyd";
            this.lblXulaseQeyd.Size = new System.Drawing.Size(272, 60);
            this.lblXulaseQeyd.TabIndex = 235;
            this.lblXulaseQeyd.Text = "Ödəniş maşın təhvil veriləndə alınır. Gecikmə zamanı hər əlavə gün üçün günlük qiymət tətbiq olunur.";
            // 
            // IcareForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = AvtomobilIcaresi.Tema.Ag;
            this.CancelButton = this.btnLegv;
            this.ClientSize = new System.Drawing.Size(820, 580);
            this.Controls.Add(this.pnlBaslig);
            this.Controls.Add(this.pnlAlt);
            this.Controls.Add(this.lblMasin);
            this.Controls.Add(this.cmbMasin);
            this.Controls.Add(this.lblMusteri);
            this.Controls.Add(this.cmbMusteri);
            this.Controls.Add(this.lblBaslama);
            this.Controls.Add(this.dtpBaslama);
            this.Controls.Add(this.lblBitme);
            this.Controls.Add(this.dtpBitme);
            this.Controls.Add(this.pnlOnizleme);
            this.Controls.Add(this.lblEndirimQeyd);
            this.Controls.Add(this.pnlXulase);
            this.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "IcareForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Yeni icarə";
            this.pnlBaslig.ResumeLayout(false);
            this.pnlBaslig.PerformLayout();
            this.pnlAlt.ResumeLayout(false);
            this.pnlAlt.PerformLayout();
            this.pnlOnizleme.ResumeLayout(false);
            this.pnlOnizleme.PerformLayout();
            this.pnlXulase.ResumeLayout(false);
            this.pnlXulase.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbOnizleme)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlBaslig;
        private System.Windows.Forms.Label lblBaslig;
        private System.Windows.Forms.Label lblBasligAlt;
        private System.Windows.Forms.Panel pnlAlt;
        private System.Windows.Forms.Panel pnlAltXett;
        private AvtomobilIcaresi.YumruDuyme btnLegv;
        private AvtomobilIcaresi.YumruDuyme btnYaddaSaxla;
        private System.Windows.Forms.Label lblMasin;
        private System.Windows.Forms.ComboBox cmbMasin;
        private System.Windows.Forms.Label lblMusteri;
        private System.Windows.Forms.ComboBox cmbMusteri;
        private System.Windows.Forms.Label lblBaslama;
        private System.Windows.Forms.DateTimePicker dtpBaslama;
        private System.Windows.Forms.Label lblBitme;
        private System.Windows.Forms.DateTimePicker dtpBitme;
        private System.Windows.Forms.Panel pnlOnizleme;
        private System.Windows.Forms.Label lblOnizlemeSekilYoxdur;
        private System.Windows.Forms.PictureBox pbOnizleme;
        private System.Windows.Forms.Label lblOnizlemeAd;
        private System.Windows.Forms.Label lblOnizlemeMelumat;
        private System.Windows.Forms.Label lblEndirimQeyd;
        private AvtomobilIcaresi.YumruPanel pnlXulase;
        private System.Windows.Forms.Label lblXulaseBaslig;
        private System.Windows.Forms.Label lblGunlukQiymetAd;
        private System.Windows.Forms.Label lblGunlukQiymetDeyer;
        private System.Windows.Forms.Label lblGunSayiAd;
        private System.Windows.Forms.Label lblGunSayiDeyer;
        private System.Windows.Forms.Label lblAraCemAd;
        private System.Windows.Forms.Label lblAraCemDeyer;
        private System.Windows.Forms.Label lblEndirimAd;
        private System.Windows.Forms.Label lblEndirimDeyer;
        private System.Windows.Forms.Panel pnlXulaseXett;
        private System.Windows.Forms.Label lblUmumiAd;
        private System.Windows.Forms.Label lblUmumiMebleg;
        private System.Windows.Forms.Label lblXulaseQeyd;
    }
}
