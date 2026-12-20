namespace AvtomobilIcaresi
{
    partial class AdminProfilSehifesi
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.pnlMelumat = new AvtomobilIcaresi.YumruPanel();
            this.lblMelumatBaslig = new System.Windows.Forms.Label();
            this.lblIstifadeciAd = new System.Windows.Forms.Label();
            this.lblIstifadeciDeyer = new System.Windows.Forms.Label();
            this.lblAdSoyad = new System.Windows.Forms.Label();
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblVezife = new System.Windows.Forms.Label();
            this.txtVezife = new System.Windows.Forms.TextBox();
            this.lblHaqqinda = new System.Windows.Forms.Label();
            this.txtHaqqinda = new System.Windows.Forms.TextBox();
            this.btnMelumatSaxla = new AvtomobilIcaresi.YumruDuyme();
            this.pnlSifre = new AvtomobilIcaresi.YumruPanel();
            this.lblSifreBaslig = new System.Windows.Forms.Label();
            this.lblKohne = new System.Windows.Forms.Label();
            this.txtKohneSifre = new System.Windows.Forms.TextBox();
            this.lblYeni = new System.Windows.Forms.Label();
            this.txtYeniSifre = new System.Windows.Forms.TextBox();
            this.lblTekrar = new System.Windows.Forms.Label();
            this.txtTekrarSifre = new System.Windows.Forms.TextBox();
            this.btnSifreDeyis = new AvtomobilIcaresi.YumruDuyme();
            this.pnlMelumat.SuspendLayout();
            this.pnlSifre.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMelumat
            // 
            this.pnlMelumat.BackColor = AvtomobilIcaresi.Tema.Ag;
            this.pnlMelumat.Controls.Add(this.lblMelumatBaslig);
            this.pnlMelumat.Controls.Add(this.lblIstifadeciAd);
            this.pnlMelumat.Controls.Add(this.lblIstifadeciDeyer);
            this.pnlMelumat.Controls.Add(this.lblAdSoyad);
            this.pnlMelumat.Controls.Add(this.txtAdSoyad);
            this.pnlMelumat.Controls.Add(this.lblTelefon);
            this.pnlMelumat.Controls.Add(this.txtTelefon);
            this.pnlMelumat.Controls.Add(this.lblEmail);
            this.pnlMelumat.Controls.Add(this.txtEmail);
            this.pnlMelumat.Controls.Add(this.lblVezife);
            this.pnlMelumat.Controls.Add(this.txtVezife);
            this.pnlMelumat.Controls.Add(this.lblHaqqinda);
            this.pnlMelumat.Controls.Add(this.txtHaqqinda);
            this.pnlMelumat.Controls.Add(this.btnMelumatSaxla);
            this.pnlMelumat.Location = new System.Drawing.Point(24, 24);
            this.pnlMelumat.Name = "pnlMelumat";
            this.pnlMelumat.Size = new System.Drawing.Size(560, 580);
            this.pnlMelumat.TabIndex = 0;
            // 
            // lblMelumatBaslig
            // 
            this.lblMelumatBaslig.AutoSize = true;
            this.lblMelumatBaslig.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblMelumatBaslig.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.lblMelumatBaslig.Location = new System.Drawing.Point(28, 22);
            this.lblMelumatBaslig.Name = "lblMelumatBaslig";
            this.lblMelumatBaslig.TabIndex = 0;
            this.lblMelumatBaslig.Text = "⚙  Mənim məlumatlarım";
            // 
            // lblIstifadeciAd
            // 
            this.lblIstifadeciAd.AutoSize = true;
            this.lblIstifadeciAd.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblIstifadeciAd.ForeColor = AvtomobilIcaresi.Tema.YaziBoz;
            this.lblIstifadeciAd.Location = new System.Drawing.Point(30, 70);
            this.lblIstifadeciAd.Name = "lblIstifadeciAd";
            this.lblIstifadeciAd.TabIndex = 1;
            this.lblIstifadeciAd.Text = "İstifadəçi adı (dəyişmir)";
            // 
            // lblIstifadeciDeyer
            // 
            this.lblIstifadeciDeyer.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblIstifadeciDeyer.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.lblIstifadeciDeyer.Location = new System.Drawing.Point(30, 90);
            this.lblIstifadeciDeyer.Name = "lblIstifadeciDeyer";
            this.lblIstifadeciDeyer.Size = new System.Drawing.Size(480, 24);
            this.lblIstifadeciDeyer.TabIndex = 2;
            this.lblIstifadeciDeyer.Text = "-";
            // 
            // lblAdSoyad
            // 
            this.lblAdSoyad.AutoSize = true;
            this.lblAdSoyad.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblAdSoyad.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.lblAdSoyad.Location = new System.Drawing.Point(29, 130);
            this.lblAdSoyad.Name = "lblAdSoyad";
            this.lblAdSoyad.TabIndex = 103;
            this.lblAdSoyad.Text = "Ad və soyad *";
            // 
            // txtAdSoyad
            // 
            this.txtAdSoyad.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.txtAdSoyad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAdSoyad.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtAdSoyad.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.txtAdSoyad.Location = new System.Drawing.Point(30, 154);
            this.txtAdSoyad.MaxLength = 40;
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.PlaceholderText = "məs. Vüqar Əliyev";
            this.txtAdSoyad.Size = new System.Drawing.Size(500, 28);
            this.txtAdSoyad.TabIndex = 3;
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTelefon.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.lblTelefon.Location = new System.Drawing.Point(29, 200);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.TabIndex = 104;
            this.lblTelefon.Text = "Əlaqə nömrəsi *";
            // 
            // txtTelefon
            // 
            this.txtTelefon.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.txtTelefon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTelefon.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtTelefon.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.txtTelefon.Location = new System.Drawing.Point(30, 224);
            this.txtTelefon.MaxLength = 25;
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.PlaceholderText = "050 123 45 67";
            this.txtTelefon.Size = new System.Drawing.Size(500, 28);
            this.txtTelefon.TabIndex = 4;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblEmail.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.lblEmail.Location = new System.Drawing.Point(29, 270);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 105;
            this.lblEmail.Text = "E-poçt";
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtEmail.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.txtEmail.Location = new System.Drawing.Point(30, 294);
            this.txtEmail.MaxLength = 50;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.PlaceholderText = "ad@mail.az";
            this.txtEmail.Size = new System.Drawing.Size(500, 28);
            this.txtEmail.TabIndex = 5;
            // 
            // lblVezife
            // 
            this.lblVezife.AutoSize = true;
            this.lblVezife.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblVezife.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.lblVezife.Location = new System.Drawing.Point(29, 340);
            this.lblVezife.Name = "lblVezife";
            this.lblVezife.TabIndex = 106;
            this.lblVezife.Text = "Vəzifə";
            // 
            // txtVezife
            // 
            this.txtVezife.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.txtVezife.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVezife.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtVezife.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.txtVezife.Location = new System.Drawing.Point(30, 364);
            this.txtVezife.MaxLength = 30;
            this.txtVezife.Name = "txtVezife";
            this.txtVezife.PlaceholderText = "məs. Filial meneceri";
            this.txtVezife.Size = new System.Drawing.Size(500, 28);
            this.txtVezife.TabIndex = 6;
            // 
            // lblHaqqinda
            // 
            this.lblHaqqinda.AutoSize = true;
            this.lblHaqqinda.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblHaqqinda.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.lblHaqqinda.Location = new System.Drawing.Point(29, 410);
            this.lblHaqqinda.Name = "lblHaqqinda";
            this.lblHaqqinda.TabIndex = 107;
            this.lblHaqqinda.Text = "Haqqında (qısa məlumat)";
            // 
            // txtHaqqinda
            // 
            this.txtHaqqinda.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.txtHaqqinda.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHaqqinda.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtHaqqinda.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.txtHaqqinda.Location = new System.Drawing.Point(30, 434);
            this.txtHaqqinda.MaxLength = 120;
            this.txtHaqqinda.Name = "txtHaqqinda";
            this.txtHaqqinda.PlaceholderText = "özünüz haqqında bir-iki cümlə";
            this.txtHaqqinda.Size = new System.Drawing.Size(500, 28);
            this.txtHaqqinda.TabIndex = 7;
            // 
            // btnMelumatSaxla
            // 
            this.btnMelumatSaxla.BackColor = AvtomobilIcaresi.Tema.Esas;
            this.btnMelumatSaxla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMelumatSaxla.FlatAppearance.BorderSize = 0;
            this.btnMelumatSaxla.FlatAppearance.MouseDownBackColor = AvtomobilIcaresi.Tema.EsasBasili;
            this.btnMelumatSaxla.FlatAppearance.MouseOverBackColor = AvtomobilIcaresi.Tema.EsasHover;
            this.btnMelumatSaxla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMelumatSaxla.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnMelumatSaxla.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.btnMelumatSaxla.Location = new System.Drawing.Point(30, 500);
            this.btnMelumatSaxla.Name = "btnMelumatSaxla";
            this.btnMelumatSaxla.Size = new System.Drawing.Size(500, 44);
            this.btnMelumatSaxla.TabIndex = 8;
            this.btnMelumatSaxla.Text = "✔  Məlumatları yadda saxla";
            this.btnMelumatSaxla.UseVisualStyleBackColor = false;
            this.btnMelumatSaxla.Click += new System.EventHandler(this.btnMelumatSaxla_Click);
            // 
            // pnlSifre
            // 
            this.pnlSifre.BackColor = AvtomobilIcaresi.Tema.Ag;
            this.pnlSifre.Controls.Add(this.lblSifreBaslig);
            this.pnlSifre.Controls.Add(this.lblKohne);
            this.pnlSifre.Controls.Add(this.txtKohneSifre);
            this.pnlSifre.Controls.Add(this.lblYeni);
            this.pnlSifre.Controls.Add(this.txtYeniSifre);
            this.pnlSifre.Controls.Add(this.lblTekrar);
            this.pnlSifre.Controls.Add(this.txtTekrarSifre);
            this.pnlSifre.Controls.Add(this.btnSifreDeyis);
            this.pnlSifre.Location = new System.Drawing.Point(608, 24);
            this.pnlSifre.Name = "pnlSifre";
            this.pnlSifre.Size = new System.Drawing.Size(430, 430);
            this.pnlSifre.TabIndex = 1;
            // 
            // lblSifreBaslig
            // 
            this.lblSifreBaslig.AutoSize = true;
            this.lblSifreBaslig.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblSifreBaslig.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.lblSifreBaslig.Location = new System.Drawing.Point(28, 22);
            this.lblSifreBaslig.Name = "lblSifreBaslig";
            this.lblSifreBaslig.TabIndex = 0;
            this.lblSifreBaslig.Text = "🔐  Şifrəni dəyiş";
            // 
            // lblKohne
            // 
            this.lblKohne.AutoSize = true;
            this.lblKohne.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblKohne.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.lblKohne.Location = new System.Drawing.Point(29, 78);
            this.lblKohne.Name = "lblKohne";
            this.lblKohne.TabIndex = 101;
            this.lblKohne.Text = "Köhnə şifrə";
            // 
            // txtKohneSifre
            // 
            this.txtKohneSifre.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.txtKohneSifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKohneSifre.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtKohneSifre.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.txtKohneSifre.Location = new System.Drawing.Point(30, 102);
            this.txtKohneSifre.MaxLength = 30;
            this.txtKohneSifre.Name = "txtKohneSifre";
            this.txtKohneSifre.PlaceholderText = "";
            this.txtKohneSifre.Size = new System.Drawing.Size(370, 28);
            this.txtKohneSifre.TabIndex = 1;
            this.txtKohneSifre.UseSystemPasswordChar = true;
            // 
            // lblYeni
            // 
            this.lblYeni.AutoSize = true;
            this.lblYeni.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblYeni.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.lblYeni.Location = new System.Drawing.Point(29, 152);
            this.lblYeni.Name = "lblYeni";
            this.lblYeni.TabIndex = 102;
            this.lblYeni.Text = "Yeni şifrə (ən azı 6 simvol, hərf + rəqəm)";
            // 
            // txtYeniSifre
            // 
            this.txtYeniSifre.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.txtYeniSifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtYeniSifre.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtYeniSifre.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.txtYeniSifre.Location = new System.Drawing.Point(30, 176);
            this.txtYeniSifre.MaxLength = 30;
            this.txtYeniSifre.Name = "txtYeniSifre";
            this.txtYeniSifre.PlaceholderText = "";
            this.txtYeniSifre.Size = new System.Drawing.Size(370, 28);
            this.txtYeniSifre.TabIndex = 2;
            this.txtYeniSifre.UseSystemPasswordChar = true;
            // 
            // lblTekrar
            // 
            this.lblTekrar.AutoSize = true;
            this.lblTekrar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTekrar.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.lblTekrar.Location = new System.Drawing.Point(29, 226);
            this.lblTekrar.Name = "lblTekrar";
            this.lblTekrar.TabIndex = 103;
            this.lblTekrar.Text = "Yeni şifrənin təkrarı";
            // 
            // txtTekrarSifre
            // 
            this.txtTekrarSifre.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.txtTekrarSifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTekrarSifre.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtTekrarSifre.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.txtTekrarSifre.Location = new System.Drawing.Point(30, 250);
            this.txtTekrarSifre.MaxLength = 30;
            this.txtTekrarSifre.Name = "txtTekrarSifre";
            this.txtTekrarSifre.PlaceholderText = "";
            this.txtTekrarSifre.Size = new System.Drawing.Size(370, 28);
            this.txtTekrarSifre.TabIndex = 3;
            this.txtTekrarSifre.UseSystemPasswordChar = true;
            // 
            // btnSifreDeyis
            // 
            this.btnSifreDeyis.BackColor = AvtomobilIcaresi.Tema.Esas;
            this.btnSifreDeyis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSifreDeyis.FlatAppearance.BorderSize = 0;
            this.btnSifreDeyis.FlatAppearance.MouseDownBackColor = AvtomobilIcaresi.Tema.EsasBasili;
            this.btnSifreDeyis.FlatAppearance.MouseOverBackColor = AvtomobilIcaresi.Tema.EsasHover;
            this.btnSifreDeyis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSifreDeyis.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnSifreDeyis.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.btnSifreDeyis.Location = new System.Drawing.Point(30, 324);
            this.btnSifreDeyis.Name = "btnSifreDeyis";
            this.btnSifreDeyis.Size = new System.Drawing.Size(370, 44);
            this.btnSifreDeyis.TabIndex = 4;
            this.btnSifreDeyis.Text = "✔  Şifrəni dəyiş";
            this.btnSifreDeyis.UseVisualStyleBackColor = false;
            this.btnSifreDeyis.Click += new System.EventHandler(this.btnSifreDeyis_Click);
            // 
            // AdminProfilSehifesi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = AvtomobilIcaresi.Tema.Fon;
            this.Controls.Add(this.pnlSifre);
            this.Controls.Add(this.pnlMelumat);
            this.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Name = "AdminProfilSehifesi";
            this.Size = new System.Drawing.Size(1062, 674);
            this.VisibleChanged += new System.EventHandler(this.AdminProfilSehifesi_VisibleChanged);
            this.pnlMelumat.ResumeLayout(false);
            this.pnlMelumat.PerformLayout();
            this.pnlSifre.ResumeLayout(false);
            this.pnlSifre.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private AvtomobilIcaresi.YumruPanel pnlMelumat;
        private System.Windows.Forms.Label lblMelumatBaslig;
        private System.Windows.Forms.Label lblIstifadeciAd;
        private System.Windows.Forms.Label lblIstifadeciDeyer;
        private System.Windows.Forms.Label lblAdSoyad;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblVezife;
        private System.Windows.Forms.TextBox txtVezife;
        private System.Windows.Forms.Label lblHaqqinda;
        private System.Windows.Forms.TextBox txtHaqqinda;
        private AvtomobilIcaresi.YumruDuyme btnMelumatSaxla;
        private AvtomobilIcaresi.YumruPanel pnlSifre;
        private System.Windows.Forms.Label lblSifreBaslig;
        private System.Windows.Forms.Label lblKohne;
        private System.Windows.Forms.TextBox txtKohneSifre;
        private System.Windows.Forms.Label lblYeni;
        private System.Windows.Forms.TextBox txtYeniSifre;
        private System.Windows.Forms.Label lblTekrar;
        private System.Windows.Forms.TextBox txtTekrarSifre;
        private AvtomobilIcaresi.YumruDuyme btnSifreDeyis;
    }
}
