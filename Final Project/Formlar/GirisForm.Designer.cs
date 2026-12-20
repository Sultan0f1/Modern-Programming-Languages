namespace AvtomobilIcaresi
{
    partial class GirisForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GirisForm));
            this.pnlBrend = new System.Windows.Forms.Panel();
            this.lblVersiya = new System.Windows.Forms.Label();
            this.lblBrendTesvir = new System.Windows.Forms.Label();
            this.pnlBrendXett = new System.Windows.Forms.Panel();
            this.lblBrendAlt = new System.Windows.Forms.Label();
            this.lblBrendAd = new System.Windows.Forms.Label();
            this.pbLogo = new System.Windows.Forms.PictureBox();
            this.lblXosGeldiniz = new System.Windows.Forms.Label();
            this.lblAltBaslig = new System.Windows.Forms.Label();
            this.lblIstifadeci = new System.Windows.Forms.Label();
            this.txtIstifadeci = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.chkSifreGoster = new System.Windows.Forms.CheckBox();
            this.lblXeta = new System.Windows.Forms.Label();
            this.btnDaxilOl = new AvtomobilIcaresi.YumruDuyme();
            this.btnQeydiyyat = new AvtomobilIcaresi.YumruDuyme();
            this.pnlBrend.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).BeginInit();
            this.SuspendLayout();
            //
            // pnlBrend
            //
            this.pnlBrend.BackColor = AvtomobilIcaresi.Tema.Qara;
            this.pnlBrend.Controls.Add(this.lblVersiya);
            this.pnlBrend.Controls.Add(this.lblBrendTesvir);
            this.pnlBrend.Controls.Add(this.pnlBrendXett);
            this.pnlBrend.Controls.Add(this.lblBrendAlt);
            this.pnlBrend.Controls.Add(this.lblBrendAd);
            this.pnlBrend.Controls.Add(this.pbLogo);
            this.pnlBrend.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBrend.Location = new System.Drawing.Point(0, 0);
            this.pnlBrend.Name = "pnlBrend";
            this.pnlBrend.Size = new System.Drawing.Size(400, 540);
            this.pnlBrend.TabIndex = 0;
            //
            // lblVersiya
            //
            this.lblVersiya.AutoSize = true;
            this.lblVersiya.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblVersiya.ForeColor = AvtomobilIcaresi.Tema.YaziBoz;
            this.lblVersiya.Location = new System.Drawing.Point(54, 490);
            this.lblVersiya.Name = "lblVersiya";
            this.lblVersiya.Size = new System.Drawing.Size(120, 15);
            this.lblVersiya.TabIndex = 5;
            this.lblVersiya.Text = "AutoRent v1.0  ·  2026";
            //
            // lblBrendTesvir
            //
            this.lblBrendTesvir.AutoSize = true;
            this.lblBrendTesvir.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblBrendTesvir.ForeColor = AvtomobilIcaresi.Tema.YaziAcig;
            this.lblBrendTesvir.Location = new System.Drawing.Point(54, 330);
            this.lblBrendTesvir.MaximumSize = new System.Drawing.Size(300, 0);
            this.lblBrendTesvir.Name = "lblBrendTesvir";
            this.lblBrendTesvir.Size = new System.Drawing.Size(296, 57);
            this.lblBrendTesvir.TabIndex = 4;
            this.lblBrendTesvir.Text = "Maşın parkınızı, müştərilərinizi və icarələrinizi bir yerdən rahat və sürətli idarə edin.";
            //
            // pnlBrendXett
            //
            this.pnlBrendXett.BackColor = AvtomobilIcaresi.Tema.Esas;
            this.pnlBrendXett.Location = new System.Drawing.Point(57, 305);
            this.pnlBrendXett.Name = "pnlBrendXett";
            this.pnlBrendXett.Size = new System.Drawing.Size(60, 4);
            this.pnlBrendXett.TabIndex = 3;
            //
            // lblBrendAlt
            //
            this.lblBrendAlt.AutoSize = true;
            this.lblBrendAlt.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblBrendAlt.ForeColor = AvtomobilIcaresi.Tema.Xett;
            this.lblBrendAlt.Location = new System.Drawing.Point(54, 250);
            this.lblBrendAlt.MaximumSize = new System.Drawing.Size(310, 0);
            this.lblBrendAlt.Name = "lblBrendAlt";
            this.lblBrendAlt.Size = new System.Drawing.Size(300, 50);
            this.lblBrendAlt.TabIndex = 2;
            this.lblBrendAlt.Text = "Avtomobil İcarəsi İdarəetmə Sistemi";
            //
            // lblBrendAd
            //
            this.lblBrendAd.AutoSize = true;
            this.lblBrendAd.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 32F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblBrendAd.ForeColor = System.Drawing.Color.White;
            this.lblBrendAd.Location = new System.Drawing.Point(46, 180);
            this.lblBrendAd.Name = "lblBrendAd";
            this.lblBrendAd.Size = new System.Drawing.Size(213, 59);
            this.lblBrendAd.TabIndex = 1;
            this.lblBrendAd.Text = "AutoRent";
            // 
            // pbLogo
            // 
            this.pbLogo.Image = ((System.Drawing.Image)(resources.GetObject("pbLogo.Image")));
            this.pbLogo.Location = new System.Drawing.Point(46, 16);
            this.pbLogo.Name = "pbLogo";
            this.pbLogo.Size = new System.Drawing.Size(204, 161);
            this.pbLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbLogo.TabIndex = 6;
            this.pbLogo.TabStop = false;
            //
            // lblXosGeldiniz
            //
            this.lblXosGeldiniz.AutoSize = true;
            this.lblXosGeldiniz.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblXosGeldiniz.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.lblXosGeldiniz.Location = new System.Drawing.Point(458, 80);
            this.lblXosGeldiniz.Name = "lblXosGeldiniz";
            this.lblXosGeldiniz.Size = new System.Drawing.Size(250, 41);
            this.lblXosGeldiniz.TabIndex = 1;
            this.lblXosGeldiniz.Text = "Xoş gəlmisiniz";
            //
            // lblAltBaslig
            //
            this.lblAltBaslig.AutoSize = true;
            this.lblAltBaslig.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblAltBaslig.ForeColor = AvtomobilIcaresi.Tema.YaziBoz;
            this.lblAltBaslig.Location = new System.Drawing.Point(463, 128);
            this.lblAltBaslig.Name = "lblAltBaslig";
            this.lblAltBaslig.Size = new System.Drawing.Size(270, 19);
            this.lblAltBaslig.TabIndex = 2;
            this.lblAltBaslig.Text = "Davam etmək üçün hesabınıza daxil olun";
            //
            // lblIstifadeci
            //
            this.lblIstifadeci.AutoSize = true;
            this.lblIstifadeci.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblIstifadeci.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.lblIstifadeci.Location = new System.Drawing.Point(463, 185);
            this.lblIstifadeci.Name = "lblIstifadeci";
            this.lblIstifadeci.Size = new System.Drawing.Size(90, 17);
            this.lblIstifadeci.TabIndex = 3;
            this.lblIstifadeci.Text = "İstifadəçi adı";
            //
            // txtIstifadeci
            //
            this.txtIstifadeci.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.txtIstifadeci.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIstifadeci.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtIstifadeci.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.txtIstifadeci.Location = new System.Drawing.Point(466, 208);
            this.txtIstifadeci.Name = "txtIstifadeci";
            this.txtIstifadeci.PlaceholderText = "İstifadəçi adınızı yazın";
            this.txtIstifadeci.Size = new System.Drawing.Size(370, 29);
            this.txtIstifadeci.TabIndex = 0;
            //
            // lblSifre
            //
            this.lblSifre.AutoSize = true;
            this.lblSifre.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSifre.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.lblSifre.Location = new System.Drawing.Point(463, 258);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(39, 17);
            this.lblSifre.TabIndex = 4;
            this.lblSifre.Text = "Şifrə";
            //
            // txtSifre
            //
            this.txtSifre.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.txtSifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSifre.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtSifre.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.txtSifre.Location = new System.Drawing.Point(466, 281);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.PlaceholderText = "Şifrənizi yazın";
            this.txtSifre.Size = new System.Drawing.Size(370, 29);
            this.txtSifre.TabIndex = 1;
            this.txtSifre.UseSystemPasswordChar = true;
            //
            // chkSifreGoster
            //
            this.chkSifreGoster.AutoSize = true;
            this.chkSifreGoster.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkSifreGoster.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.chkSifreGoster.ForeColor = AvtomobilIcaresi.Tema.YaziSoft;
            this.chkSifreGoster.Location = new System.Drawing.Point(467, 322);
            this.chkSifreGoster.Name = "chkSifreGoster";
            this.chkSifreGoster.Size = new System.Drawing.Size(110, 21);
            this.chkSifreGoster.TabIndex = 2;
            this.chkSifreGoster.Text = "Şifrəni göstər";
            this.chkSifreGoster.UseVisualStyleBackColor = true;
            this.chkSifreGoster.CheckedChanged += new System.EventHandler(this.chkSifreGoster_CheckedChanged);
            //
            // lblXeta
            //
            this.lblXeta.BackColor = AvtomobilIcaresi.Tema.QirmiziAcig;
            this.lblXeta.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblXeta.ForeColor = AvtomobilIcaresi.Tema.QirmiziTund;
            this.lblXeta.Location = new System.Drawing.Point(466, 352);
            this.lblXeta.Name = "lblXeta";
            this.lblXeta.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblXeta.Size = new System.Drawing.Size(370, 30);
            this.lblXeta.TabIndex = 5;
            this.lblXeta.Text = "⚠  İstifadəçi adı və ya şifrə yanlışdır";
            this.lblXeta.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblXeta.Visible = false;
            //
            // btnDaxilOl
            //
            this.btnDaxilOl.BackColor = AvtomobilIcaresi.Tema.Esas;
            this.btnDaxilOl.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDaxilOl.FlatAppearance.BorderSize = 0;
            this.btnDaxilOl.FlatAppearance.MouseDownBackColor = AvtomobilIcaresi.Tema.EsasBasili;
            this.btnDaxilOl.FlatAppearance.MouseOverBackColor = AvtomobilIcaresi.Tema.EsasHover;
            this.btnDaxilOl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDaxilOl.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnDaxilOl.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.btnDaxilOl.Location = new System.Drawing.Point(466, 395);
            this.btnDaxilOl.Name = "btnDaxilOl";
            this.btnDaxilOl.Size = new System.Drawing.Size(370, 48);
            this.btnDaxilOl.TabIndex = 3;
            this.btnDaxilOl.Text = "Daxil ol  →";
            this.btnDaxilOl.UseVisualStyleBackColor = false;
            this.btnDaxilOl.Click += new System.EventHandler(this.btnDaxilOl_Click);
            //
            // btnQeydiyyat
            //
            this.btnQeydiyyat.BackColor = AvtomobilIcaresi.Tema.Ag;
            this.btnQeydiyyat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQeydiyyat.FlatAppearance.BorderColor = AvtomobilIcaresi.Tema.XettQalin;
            this.btnQeydiyyat.FlatAppearance.MouseDownBackColor = AvtomobilIcaresi.Tema.Xett;
            this.btnQeydiyyat.FlatAppearance.MouseOverBackColor = AvtomobilIcaresi.Tema.Fon;
            this.btnQeydiyyat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQeydiyyat.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnQeydiyyat.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.btnQeydiyyat.Location = new System.Drawing.Point(466, 456);
            this.btnQeydiyyat.Name = "btnQeydiyyat";
            this.btnQeydiyyat.Size = new System.Drawing.Size(370, 44);
            this.btnQeydiyyat.TabIndex = 4;
            this.btnQeydiyyat.Text = "Hesabınız yoxdur?  Qeydiyyatdan keçin";
            this.btnQeydiyyat.UseVisualStyleBackColor = false;
            this.btnQeydiyyat.Click += new System.EventHandler(this.btnQeydiyyat_Click);
            //
            // GirisForm
            //
            this.AcceptButton = this.btnDaxilOl;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = AvtomobilIcaresi.Tema.Ag;
            this.ClientSize = new System.Drawing.Size(900, 540);
            this.Controls.Add(this.btnQeydiyyat);
            this.Controls.Add(this.btnDaxilOl);
            this.Controls.Add(this.lblXeta);
            this.Controls.Add(this.chkSifreGoster);
            this.Controls.Add(this.txtSifre);
            this.Controls.Add(this.lblSifre);
            this.Controls.Add(this.txtIstifadeci);
            this.Controls.Add(this.lblIstifadeci);
            this.Controls.Add(this.lblAltBaslig);
            this.Controls.Add(this.lblXosGeldiniz);
            this.Controls.Add(this.pnlBrend);
            this.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "GirisForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AutoRent — Giriş";
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).EndInit();
            this.pnlBrend.ResumeLayout(false);
            this.pnlBrend.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlBrend;
        private System.Windows.Forms.PictureBox pbLogo;
        private System.Windows.Forms.Label lblBrendAd;
        private System.Windows.Forms.Label lblBrendAlt;
        private System.Windows.Forms.Panel pnlBrendXett;
        private System.Windows.Forms.Label lblBrendTesvir;
        private System.Windows.Forms.Label lblVersiya;
        private System.Windows.Forms.Label lblXosGeldiniz;
        private System.Windows.Forms.Label lblAltBaslig;
        private System.Windows.Forms.Label lblIstifadeci;
        private System.Windows.Forms.TextBox txtIstifadeci;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.CheckBox chkSifreGoster;
        private System.Windows.Forms.Label lblXeta;
        private AvtomobilIcaresi.YumruDuyme btnDaxilOl;
        private AvtomobilIcaresi.YumruDuyme btnQeydiyyat;
    }
}
