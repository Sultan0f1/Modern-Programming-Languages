namespace AvtomobilIcaresi
{
    partial class MasinForm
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
            this.lblSekilYoxdur = new System.Windows.Forms.Label();
            this.pbSekil = new System.Windows.Forms.PictureBox();
            this.btnSekilSec = new AvtomobilIcaresi.YumruDuyme();
            this.lblSekilQeyd = new System.Windows.Forms.Label();
            this.lblMarka = new System.Windows.Forms.Label();
            this.txtMarka = new System.Windows.Forms.TextBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.lblIl = new System.Windows.Forms.Label();
            this.nudIl = new System.Windows.Forms.NumericUpDown();
            this.lblReng = new System.Windows.Forms.Label();
            this.txtReng = new System.Windows.Forms.TextBox();
            this.lblNomre = new System.Windows.Forms.Label();
            this.txtNomre = new System.Windows.Forms.TextBox();
            this.lblQiymet = new System.Windows.Forms.Label();
            this.nudQiymet = new System.Windows.Forms.NumericUpDown();
            this.lblYanacaq = new System.Windows.Forms.Label();
            this.cmbYanacaq = new System.Windows.Forms.ComboBox();
            this.lblTransmissiya = new System.Windows.Forms.Label();
            this.cmbTransmissiya = new System.Windows.Forms.ComboBox();
            this.lblYerSayi = new System.Windows.Forms.Label();
            this.nudYerSayi = new System.Windows.Forms.NumericUpDown();
            this.lblVeziyyet = new System.Windows.Forms.Label();
            this.cmbVeziyyet = new System.Windows.Forms.ComboBox();
            this.ofdSekil = new System.Windows.Forms.OpenFileDialog();
            this.pnlBaslig.SuspendLayout();
            this.pnlAlt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbSekil)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQiymet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudYerSayi)).BeginInit();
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
            this.pnlBaslig.Size = new System.Drawing.Size(780, 76);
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
            this.lblBaslig.Text = "Yeni maşın əlavə et";
            // 
            // lblBasligAlt
            // 
            this.lblBasligAlt.AutoSize = true;
            this.lblBasligAlt.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblBasligAlt.ForeColor = AvtomobilIcaresi.Tema.YaziAcig;
            this.lblBasligAlt.Location = new System.Drawing.Point(26, 46);
            this.lblBasligAlt.Name = "lblBasligAlt";
            this.lblBasligAlt.TabIndex = 202;
            this.lblBasligAlt.Text = "Maşın haqqında məlumatları doldurun və şəklini seçin";
            // 
            // pnlAlt
            // 
            this.pnlAlt.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.pnlAlt.Controls.Add(this.pnlAltXett);
            this.pnlAlt.Controls.Add(this.btnLegv);
            this.pnlAlt.Controls.Add(this.btnYaddaSaxla);
            this.pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAlt.Location = new System.Drawing.Point(0, 488);
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.Size = new System.Drawing.Size(780, 72);
            this.pnlAlt.TabIndex = 99;
            // 
            // pnlAltXett
            // 
            this.pnlAltXett.BackColor = AvtomobilIcaresi.Tema.Xett;
            this.pnlAltXett.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAltXett.Location = new System.Drawing.Point(0, 0);
            this.pnlAltXett.Name = "pnlAltXett";
            this.pnlAltXett.Size = new System.Drawing.Size(780, 1);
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
            this.btnYaddaSaxla.Size = new System.Drawing.Size(160, 42);
            this.btnYaddaSaxla.TabIndex = 50;
            this.btnYaddaSaxla.Text = "💾  Yadda saxla";
            this.btnYaddaSaxla.UseVisualStyleBackColor = false;
            this.btnYaddaSaxla.Click += new System.EventHandler(this.btnYaddaSaxla_Click);
            // 
            // lblSekilYoxdur
            // 
            this.lblSekilYoxdur.BackColor = AvtomobilIcaresi.Tema.Xett;
            this.lblSekilYoxdur.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSekilYoxdur.ForeColor = AvtomobilIcaresi.Tema.YaziAcig;
            this.lblSekilYoxdur.Location = new System.Drawing.Point(24, 96);
            this.lblSekilYoxdur.Name = "lblSekilYoxdur";
            this.lblSekilYoxdur.Size = new System.Drawing.Size(290, 200);
            this.lblSekilYoxdur.TabIndex = 207;
            this.lblSekilYoxdur.Text = "🚗\r\nŞəkil seçilməyib";
            this.lblSekilYoxdur.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pbSekil
            // 
            this.pbSekil.BackColor = AvtomobilIcaresi.Tema.Fon;
            this.pbSekil.Location = new System.Drawing.Point(24, 96);
            this.pbSekil.Name = "pbSekil";
            this.pbSekil.Size = new System.Drawing.Size(290, 200);
            this.pbSekil.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbSekil.TabIndex = 308;
            this.pbSekil.TabStop = false;
            // 
            // btnSekilSec
            // 
            this.btnSekilSec.BackColor = AvtomobilIcaresi.Tema.Ag;
            this.btnSekilSec.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSekilSec.FlatAppearance.BorderColor = AvtomobilIcaresi.Tema.XettQalin;
            this.btnSekilSec.FlatAppearance.MouseDownBackColor = AvtomobilIcaresi.Tema.Xett;
            this.btnSekilSec.FlatAppearance.MouseOverBackColor = AvtomobilIcaresi.Tema.Fon;
            this.btnSekilSec.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSekilSec.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnSekilSec.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.btnSekilSec.Location = new System.Drawing.Point(24, 308);
            this.btnSekilSec.Name = "btnSekilSec";
            this.btnSekilSec.Size = new System.Drawing.Size(290, 40);
            this.btnSekilSec.TabIndex = 0;
            this.btnSekilSec.Text = "📷  Şəkil seç...";
            this.btnSekilSec.UseVisualStyleBackColor = false;
            this.btnSekilSec.Click += new System.EventHandler(this.btnSekilSec_Click);
            // 
            // lblSekilQeyd
            // 
            this.lblSekilQeyd.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSekilQeyd.ForeColor = AvtomobilIcaresi.Tema.YaziAcig;
            this.lblSekilQeyd.Location = new System.Drawing.Point(24, 356);
            this.lblSekilQeyd.Name = "lblSekilQeyd";
            this.lblSekilQeyd.Size = new System.Drawing.Size(290, 40);
            this.lblSekilQeyd.TabIndex = 210;
            this.lblSekilQeyd.Text = "JPG və ya PNG. Tövsiyə olunan ölçü: 1200 × 800. Şəkil avtomatik Sekiller qovluğuna kopyalanır.";
            // 
            // lblMarka
            // 
            this.lblMarka.AutoSize = true;
            this.lblMarka.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblMarka.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.lblMarka.Location = new System.Drawing.Point(339, 96);
            this.lblMarka.Name = "lblMarka";
            this.lblMarka.TabIndex = 211;
            this.lblMarka.Text = "Marka *";
            // 
            // txtMarka
            // 
            this.txtMarka.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.txtMarka.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMarka.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtMarka.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.txtMarka.Location = new System.Drawing.Point(340, 120);
            this.txtMarka.Name = "txtMarka";
            this.txtMarka.PlaceholderText = "Toyota";
            this.txtMarka.Size = new System.Drawing.Size(196, 28);
            this.txtMarka.TabIndex = 1;
            // 
            // lblModel
            // 
            this.lblModel.AutoSize = true;
            this.lblModel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblModel.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.lblModel.Location = new System.Drawing.Point(559, 96);
            this.lblModel.Name = "lblModel";
            this.lblModel.TabIndex = 213;
            this.lblModel.Text = "Model *";
            // 
            // txtModel
            // 
            this.txtModel.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.txtModel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtModel.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtModel.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.txtModel.Location = new System.Drawing.Point(560, 120);
            this.txtModel.Name = "txtModel";
            this.txtModel.PlaceholderText = "Camry";
            this.txtModel.Size = new System.Drawing.Size(196, 28);
            this.txtModel.TabIndex = 2;
            // 
            // lblIl
            // 
            this.lblIl.AutoSize = true;
            this.lblIl.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblIl.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.lblIl.Location = new System.Drawing.Point(339, 164);
            this.lblIl.Name = "lblIl";
            this.lblIl.TabIndex = 215;
            this.lblIl.Text = "Buraxılış ili";
            // 
            // nudIl
            // 
            this.nudIl.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.nudIl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudIl.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.nudIl.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.nudIl.Location = new System.Drawing.Point(340, 188);
            this.nudIl.Maximum = new decimal(new int[] {
            2030,
            0,
            0,
            0});
            this.nudIl.Minimum = new decimal(new int[] {
            1990,
            0,
            0,
            0});
            this.nudIl.Name = "nudIl";
            this.nudIl.Size = new System.Drawing.Size(196, 28);
            this.nudIl.TabIndex = 3;
            this.nudIl.Value = new decimal(new int[] {
            2024,
            0,
            0,
            0});
            // 
            // lblReng
            // 
            this.lblReng.AutoSize = true;
            this.lblReng.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblReng.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.lblReng.Location = new System.Drawing.Point(559, 164);
            this.lblReng.Name = "lblReng";
            this.lblReng.TabIndex = 217;
            this.lblReng.Text = "Rəng";
            // 
            // txtReng
            // 
            this.txtReng.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.txtReng.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtReng.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtReng.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.txtReng.Location = new System.Drawing.Point(560, 188);
            this.txtReng.Name = "txtReng";
            this.txtReng.PlaceholderText = "Ağ";
            this.txtReng.Size = new System.Drawing.Size(196, 28);
            this.txtReng.TabIndex = 4;
            // 
            // lblNomre
            // 
            this.lblNomre.AutoSize = true;
            this.lblNomre.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNomre.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.lblNomre.Location = new System.Drawing.Point(339, 232);
            this.lblNomre.Name = "lblNomre";
            this.lblNomre.TabIndex = 219;
            this.lblNomre.Text = "Nömrə nişanı * (10-AB-123)";
            // 
            // txtNomre
            // 
            this.txtNomre.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.txtNomre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNomre.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtNomre.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtNomre.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.txtNomre.Location = new System.Drawing.Point(340, 256);
            this.txtNomre.Name = "txtNomre";
            this.txtNomre.PlaceholderText = "10-AB-123";
            this.txtNomre.Size = new System.Drawing.Size(196, 28);
            this.txtNomre.TabIndex = 5;
            // 
            // lblQiymet
            // 
            this.lblQiymet.AutoSize = true;
            this.lblQiymet.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblQiymet.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.lblQiymet.Location = new System.Drawing.Point(559, 232);
            this.lblQiymet.Name = "lblQiymet";
            this.lblQiymet.TabIndex = 221;
            this.lblQiymet.Text = "Günlük qiymət (₼)";
            // 
            // nudQiymet
            // 
            this.nudQiymet.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.nudQiymet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudQiymet.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.nudQiymet.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.nudQiymet.Location = new System.Drawing.Point(560, 256);
            this.nudQiymet.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudQiymet.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQiymet.Name = "nudQiymet";
            this.nudQiymet.Size = new System.Drawing.Size(196, 28);
            this.nudQiymet.TabIndex = 6;
            this.nudQiymet.ThousandsSeparator = true;
            this.nudQiymet.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // lblYanacaq
            // 
            this.lblYanacaq.AutoSize = true;
            this.lblYanacaq.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblYanacaq.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.lblYanacaq.Location = new System.Drawing.Point(339, 300);
            this.lblYanacaq.Name = "lblYanacaq";
            this.lblYanacaq.TabIndex = 223;
            this.lblYanacaq.Text = "Yanacaq növü";
            // 
            // cmbYanacaq
            // 
            this.cmbYanacaq.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.cmbYanacaq.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbYanacaq.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbYanacaq.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbYanacaq.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbYanacaq.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.cmbYanacaq.FormattingEnabled = true;
            this.cmbYanacaq.Items.AddRange(new object[] {
            "Benzin",
            "Dizel",
            "Hibrid",
            "Elektrik",
            "Qaz"});
            this.cmbYanacaq.Location = new System.Drawing.Point(340, 324);
            this.cmbYanacaq.Name = "cmbYanacaq";
            this.cmbYanacaq.Size = new System.Drawing.Size(196, 29);
            this.cmbYanacaq.TabIndex = 7;
            // 
            // lblTransmissiya
            // 
            this.lblTransmissiya.AutoSize = true;
            this.lblTransmissiya.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTransmissiya.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.lblTransmissiya.Location = new System.Drawing.Point(559, 300);
            this.lblTransmissiya.Name = "lblTransmissiya";
            this.lblTransmissiya.TabIndex = 225;
            this.lblTransmissiya.Text = "Sürətlər qutusu";
            // 
            // cmbTransmissiya
            // 
            this.cmbTransmissiya.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.cmbTransmissiya.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbTransmissiya.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTransmissiya.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbTransmissiya.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbTransmissiya.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.cmbTransmissiya.FormattingEnabled = true;
            this.cmbTransmissiya.Items.AddRange(new object[] {
            "Avtomat",
            "Mexaniki"});
            this.cmbTransmissiya.Location = new System.Drawing.Point(560, 324);
            this.cmbTransmissiya.Name = "cmbTransmissiya";
            this.cmbTransmissiya.Size = new System.Drawing.Size(196, 29);
            this.cmbTransmissiya.TabIndex = 8;
            // 
            // lblYerSayi
            // 
            this.lblYerSayi.AutoSize = true;
            this.lblYerSayi.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblYerSayi.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.lblYerSayi.Location = new System.Drawing.Point(339, 368);
            this.lblYerSayi.Name = "lblYerSayi";
            this.lblYerSayi.TabIndex = 227;
            this.lblYerSayi.Text = "Oturacaq sayı";
            // 
            // nudYerSayi
            // 
            this.nudYerSayi.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.nudYerSayi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudYerSayi.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.nudYerSayi.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.nudYerSayi.Location = new System.Drawing.Point(340, 392);
            this.nudYerSayi.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudYerSayi.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudYerSayi.Name = "nudYerSayi";
            this.nudYerSayi.Size = new System.Drawing.Size(196, 28);
            this.nudYerSayi.TabIndex = 9;
            this.nudYerSayi.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // lblVeziyyet
            // 
            this.lblVeziyyet.AutoSize = true;
            this.lblVeziyyet.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblVeziyyet.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.lblVeziyyet.Location = new System.Drawing.Point(559, 368);
            this.lblVeziyyet.Name = "lblVeziyyet";
            this.lblVeziyyet.TabIndex = 229;
            this.lblVeziyyet.Text = "Vəziyyət";
            // 
            // cmbVeziyyet
            // 
            this.cmbVeziyyet.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.cmbVeziyyet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbVeziyyet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVeziyyet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbVeziyyet.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbVeziyyet.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.cmbVeziyyet.FormattingEnabled = true;
            this.cmbVeziyyet.Items.AddRange(new object[] {
            "Mövcud",
            "Təmirdə",
            "İcarədə"});
            this.cmbVeziyyet.Location = new System.Drawing.Point(560, 392);
            this.cmbVeziyyet.Name = "cmbVeziyyet";
            this.cmbVeziyyet.Size = new System.Drawing.Size(196, 29);
            this.cmbVeziyyet.TabIndex = 10;
            // 
            // MasinForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = AvtomobilIcaresi.Tema.Ag;
            this.CancelButton = this.btnLegv;
            this.ClientSize = new System.Drawing.Size(780, 560);
            this.Controls.Add(this.pnlBaslig);
            this.Controls.Add(this.pnlAlt);
            this.Controls.Add(this.lblSekilYoxdur);
            this.Controls.Add(this.pbSekil);
            this.Controls.Add(this.btnSekilSec);
            this.Controls.Add(this.lblSekilQeyd);
            this.Controls.Add(this.lblMarka);
            this.Controls.Add(this.txtMarka);
            this.Controls.Add(this.lblModel);
            this.Controls.Add(this.txtModel);
            this.Controls.Add(this.lblIl);
            this.Controls.Add(this.nudIl);
            this.Controls.Add(this.lblReng);
            this.Controls.Add(this.txtReng);
            this.Controls.Add(this.lblNomre);
            this.Controls.Add(this.txtNomre);
            this.Controls.Add(this.lblQiymet);
            this.Controls.Add(this.nudQiymet);
            this.Controls.Add(this.lblYanacaq);
            this.Controls.Add(this.cmbYanacaq);
            this.Controls.Add(this.lblTransmissiya);
            this.Controls.Add(this.cmbTransmissiya);
            this.Controls.Add(this.lblYerSayi);
            this.Controls.Add(this.nudYerSayi);
            this.Controls.Add(this.lblVeziyyet);
            this.Controls.Add(this.cmbVeziyyet);
            this.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MasinForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Yeni maşın əlavə et";
            // 
            // ofdSekil
            // 
            this.ofdSekil.Filter = "Şəkil faylları|*.jpg;*.jpeg;*.png;*.bmp;*.webp";
            this.ofdSekil.Title = "Maşının şəklini seçin";
            this.pnlBaslig.ResumeLayout(false);
            this.pnlBaslig.PerformLayout();
            this.pnlAlt.ResumeLayout(false);
            this.pnlAlt.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbSekil)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQiymet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudYerSayi)).EndInit();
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
        private System.Windows.Forms.Label lblSekilYoxdur;
        private System.Windows.Forms.PictureBox pbSekil;
        private AvtomobilIcaresi.YumruDuyme btnSekilSec;
        private System.Windows.Forms.Label lblSekilQeyd;
        private System.Windows.Forms.Label lblMarka;
        private System.Windows.Forms.TextBox txtMarka;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label lblIl;
        private System.Windows.Forms.NumericUpDown nudIl;
        private System.Windows.Forms.Label lblReng;
        private System.Windows.Forms.TextBox txtReng;
        private System.Windows.Forms.Label lblNomre;
        private System.Windows.Forms.TextBox txtNomre;
        private System.Windows.Forms.Label lblQiymet;
        private System.Windows.Forms.NumericUpDown nudQiymet;
        private System.Windows.Forms.Label lblYanacaq;
        private System.Windows.Forms.ComboBox cmbYanacaq;
        private System.Windows.Forms.Label lblTransmissiya;
        private System.Windows.Forms.ComboBox cmbTransmissiya;
        private System.Windows.Forms.Label lblYerSayi;
        private System.Windows.Forms.NumericUpDown nudYerSayi;
        private System.Windows.Forms.Label lblVeziyyet;
        private System.Windows.Forms.ComboBox cmbVeziyyet;
        private System.Windows.Forms.OpenFileDialog ofdSekil;
    }
}
