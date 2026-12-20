namespace AvtomobilIcaresi
{
    partial class MusteriPaneliForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MusteriPaneliForm));
            this.pnlSol = new System.Windows.Forms.Panel();
            this.btnCixis = new AvtomobilIcaresi.YumruDuyme();
            this.pnlGosterici = new System.Windows.Forms.Panel();
            this.btnIcareler = new AvtomobilIcaresi.YumruDuyme();
            this.btnProfil = new AvtomobilIcaresi.YumruDuyme();
            this.btnMasinlar = new AvtomobilIcaresi.YumruDuyme();
            this.lblMenyu = new System.Windows.Forms.Label();
            this.lblLogoAlt = new System.Windows.Forms.Label();
            this.lblLogoAd = new System.Windows.Forms.Label();
            this.pbLogo = new System.Windows.Forms.PictureBox();
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblAdmin = new System.Windows.Forms.Label();
            this.lblTarix = new System.Windows.Forms.Label();
            this.lblSehifeAlt = new System.Windows.Forms.Label();
            this.lblSehifeBasligi = new System.Windows.Forms.Label();
            this.pnlUstXett = new System.Windows.Forms.Panel();
            this.pnlMezmun = new System.Windows.Forms.Panel();
            this.masinlarSehifesi = new AvtomobilIcaresi.MasinlarSehifesi();
            this.profilSehifesi = new AvtomobilIcaresi.ProfilSehifesi();
            this.icarelerSehifesi = new AvtomobilIcaresi.IcarelerSehifesi();
            this.pnlSol.SuspendLayout();
            this.pnlUst.SuspendLayout();
            this.pnlMezmun.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).BeginInit();
            this.SuspendLayout();
            //
            // pnlSol
            //
            this.pnlSol.BackColor = AvtomobilIcaresi.Tema.Qara;
            this.pnlSol.Controls.Add(this.btnCixis);
            this.pnlSol.Controls.Add(this.pnlGosterici);
            this.pnlSol.Controls.Add(this.btnIcareler);
            this.pnlSol.Controls.Add(this.btnProfil);
            this.pnlSol.Controls.Add(this.btnMasinlar);
            this.pnlSol.Controls.Add(this.lblMenyu);
            this.pnlSol.Controls.Add(this.lblLogoAlt);
            this.pnlSol.Controls.Add(this.lblLogoAd);
            this.pnlSol.Controls.Add(this.pbLogo);
            this.pnlSol.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSol.Location = new System.Drawing.Point(0, 0);
            this.pnlSol.Name = "pnlSol";
            this.pnlSol.Size = new System.Drawing.Size(250, 800);
            this.pnlSol.TabIndex = 0;
            //
            // btnCixis
            //
            this.btnCixis.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCixis.BackColor = AvtomobilIcaresi.Tema.Qara;
            this.btnCixis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCixis.FlatAppearance.BorderSize = 0;
            this.btnCixis.FlatAppearance.MouseDownBackColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.btnCixis.FlatAppearance.MouseOverBackColor = AvtomobilIcaresi.Tema.TundHover;
            this.btnCixis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCixis.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnCixis.ForeColor = AvtomobilIcaresi.Tema.QirmiziYumsaq;
            this.btnCixis.Location = new System.Drawing.Point(0, 730);
            this.btnCixis.Name = "btnCixis";
            this.btnCixis.Yumruluq = 0;
            this.btnCixis.Padding = new System.Windows.Forms.Padding(28, 0, 0, 0);
            this.btnCixis.Size = new System.Drawing.Size(250, 50);
            this.btnCixis.TabIndex = 4;
            this.btnCixis.Text = "⏻   Hesabdan çıx";
            this.btnCixis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCixis.UseVisualStyleBackColor = false;
            this.btnCixis.Click += new System.EventHandler(this.btnCixis_Click);
            //
            // pnlGosterici
            //
            this.pnlGosterici.BackColor = AvtomobilIcaresi.Tema.Esas;
            this.pnlGosterici.Location = new System.Drawing.Point(0, 140);
            this.pnlGosterici.Name = "pnlGosterici";
            this.pnlGosterici.Size = new System.Drawing.Size(5, 50);
            this.pnlGosterici.TabIndex = 9;
            //
            // btnIcareler
            //
            this.btnIcareler.BackColor = AvtomobilIcaresi.Tema.Qara;
            this.btnIcareler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIcareler.FlatAppearance.BorderSize = 0;
            this.btnIcareler.FlatAppearance.MouseDownBackColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.btnIcareler.FlatAppearance.MouseOverBackColor = AvtomobilIcaresi.Tema.TundHover;
            this.btnIcareler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIcareler.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnIcareler.ForeColor = AvtomobilIcaresi.Tema.Xett;
            this.btnIcareler.Location = new System.Drawing.Point(0, 195);
            this.btnIcareler.Name = "btnIcareler";
            this.btnIcareler.Yumruluq = 0;
            this.btnIcareler.Padding = new System.Windows.Forms.Padding(28, 0, 0, 0);
            this.btnIcareler.Size = new System.Drawing.Size(250, 50);
            this.btnIcareler.TabIndex = 3;
            this.btnIcareler.Text = "📋   İcarələrim";
            this.btnIcareler.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIcareler.UseVisualStyleBackColor = false;
            this.btnIcareler.Click += new System.EventHandler(this.btnIcareler_Click);
            //
            // btnProfil
            //
            this.btnProfil.BackColor = AvtomobilIcaresi.Tema.Qara;
            this.btnProfil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProfil.FlatAppearance.BorderSize = 0;
            this.btnProfil.FlatAppearance.MouseDownBackColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.btnProfil.FlatAppearance.MouseOverBackColor = AvtomobilIcaresi.Tema.TundHover;
            this.btnProfil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProfil.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnProfil.ForeColor = AvtomobilIcaresi.Tema.Xett;
            this.btnProfil.Location = new System.Drawing.Point(0, 250);
            this.btnProfil.Name = "btnProfil";
            this.btnProfil.Yumruluq = 0;
            this.btnProfil.Padding = new System.Windows.Forms.Padding(28, 0, 0, 0);
            this.btnProfil.Size = new System.Drawing.Size(250, 50);
            this.btnProfil.TabIndex = 2;
            this.btnProfil.Text = "👤   Profilim";
            this.btnProfil.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProfil.UseVisualStyleBackColor = false;
            this.btnProfil.Click += new System.EventHandler(this.btnProfil_Click);
            //
            // btnMasinlar
            //
            this.btnMasinlar.BackColor = AvtomobilIcaresi.Tema.Qara;
            this.btnMasinlar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMasinlar.FlatAppearance.BorderSize = 0;
            this.btnMasinlar.FlatAppearance.MouseDownBackColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.btnMasinlar.FlatAppearance.MouseOverBackColor = AvtomobilIcaresi.Tema.TundHover;
            this.btnMasinlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMasinlar.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnMasinlar.ForeColor = AvtomobilIcaresi.Tema.Xett;
            this.btnMasinlar.Location = new System.Drawing.Point(0, 140);
            this.btnMasinlar.Name = "btnMasinlar";
            this.btnMasinlar.Yumruluq = 0;
            this.btnMasinlar.Padding = new System.Windows.Forms.Padding(28, 0, 0, 0);
            this.btnMasinlar.Size = new System.Drawing.Size(250, 50);
            this.btnMasinlar.TabIndex = 1;
            this.btnMasinlar.Text = "🚗   Maşınlar";
            this.btnMasinlar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMasinlar.UseVisualStyleBackColor = false;
            this.btnMasinlar.Click += new System.EventHandler(this.btnMasinlar_Click);
            //
            // lblMenyu
            //
            this.lblMenyu.AutoSize = true;
            this.lblMenyu.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblMenyu.ForeColor = AvtomobilIcaresi.Tema.YaziBoz;
            this.lblMenyu.Location = new System.Drawing.Point(28, 112);
            this.lblMenyu.Name = "lblMenyu";
            this.lblMenyu.Size = new System.Drawing.Size(50, 15);
            this.lblMenyu.TabIndex = 8;
            this.lblMenyu.Text = "MENYU";
            //
            // lblLogoAlt
            //
            this.lblLogoAlt.AutoSize = true;
            this.lblLogoAlt.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblLogoAlt.ForeColor = AvtomobilIcaresi.Tema.YaziAcig;
            this.lblLogoAlt.Location = new System.Drawing.Point(131, 46);
            this.lblLogoAlt.Name = "lblLogoAlt";
            this.lblLogoAlt.Size = new System.Drawing.Size(100, 15);
            this.lblLogoAlt.TabIndex = 7;
            this.lblLogoAlt.Text = "İcarə idarəetməsi";
            //
            // lblLogoAd
            //
            this.lblLogoAd.AutoSize = true;
            this.lblLogoAd.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblLogoAd.ForeColor = System.Drawing.Color.White;
            this.lblLogoAd.Location = new System.Drawing.Point(120, 12);
            this.lblLogoAd.Name = "lblLogoAd";
            this.lblLogoAd.Size = new System.Drawing.Size(110, 31);
            this.lblLogoAd.TabIndex = 6;
            this.lblLogoAd.Text = "AutoRent";
            // 
            // pbLogo
            // 
            this.pbLogo.Image = ((System.Drawing.Image)(resources.GetObject("pbLogo.Image")));
            this.pbLogo.Location = new System.Drawing.Point(3, 3);
            this.pbLogo.Name = "pbLogo";
            this.pbLogo.Size = new System.Drawing.Size(122, 106);
            this.pbLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbLogo.TabIndex = 10;
            this.pbLogo.TabStop = false;
            //
            // pnlUst
            //
            this.pnlUst.BackColor = AvtomobilIcaresi.Tema.Ag;
            this.pnlUst.Controls.Add(this.lblAdmin);
            this.pnlUst.Controls.Add(this.lblTarix);
            this.pnlUst.Controls.Add(this.lblSehifeAlt);
            this.pnlUst.Controls.Add(this.lblSehifeBasligi);
            this.pnlUst.Controls.Add(this.pnlUstXett);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(250, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(1110, 78);
            this.pnlUst.TabIndex = 1;
            //
            // lblAdmin
            //
            this.lblAdmin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAdmin.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblAdmin.ForeColor = AvtomobilIcaresi.Tema.YaziBoz;
            this.lblAdmin.Location = new System.Drawing.Point(780, 42);
            this.lblAdmin.Name = "lblAdmin";
            this.lblAdmin.Size = new System.Drawing.Size(300, 20);
            this.lblAdmin.TabIndex = 3;
            this.lblAdmin.Text = "👤  Müştəri";
            this.lblAdmin.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblTarix
            //
            this.lblTarix.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTarix.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTarix.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.lblTarix.Location = new System.Drawing.Point(780, 16);
            this.lblTarix.Name = "lblTarix";
            this.lblTarix.Size = new System.Drawing.Size(300, 24);
            this.lblTarix.TabIndex = 2;
            this.lblTarix.Text = "06 dekabr 2026";
            this.lblTarix.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblSehifeAlt
            //
            this.lblSehifeAlt.AutoSize = true;
            this.lblSehifeAlt.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSehifeAlt.ForeColor = AvtomobilIcaresi.Tema.YaziBoz;
            this.lblSehifeAlt.Location = new System.Drawing.Point(30, 46);
            this.lblSehifeAlt.Name = "lblSehifeAlt";
            this.lblSehifeAlt.Size = new System.Drawing.Size(200, 17);
            this.lblSehifeAlt.TabIndex = 1;
            this.lblSehifeAlt.Text = "Avtomobil parkı";
            //
            // lblSehifeBasligi
            //
            this.lblSehifeBasligi.AutoSize = true;
            this.lblSehifeBasligi.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblSehifeBasligi.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.lblSehifeBasligi.Location = new System.Drawing.Point(26, 12);
            this.lblSehifeBasligi.Name = "lblSehifeBasligi";
            this.lblSehifeBasligi.Size = new System.Drawing.Size(150, 31);
            this.lblSehifeBasligi.TabIndex = 0;
            this.lblSehifeBasligi.Text = "Maşınlar";
            //
            // pnlUstXett
            //
            this.pnlUstXett.BackColor = AvtomobilIcaresi.Tema.Xett;
            this.pnlUstXett.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlUstXett.Location = new System.Drawing.Point(0, 77);
            this.pnlUstXett.Name = "pnlUstXett";
            this.pnlUstXett.Size = new System.Drawing.Size(1110, 1);
            this.pnlUstXett.TabIndex = 4;
            //
            // pnlMezmun
            //
            this.pnlMezmun.BackColor = AvtomobilIcaresi.Tema.Fon;
            this.pnlMezmun.Controls.Add(this.masinlarSehifesi);
            this.pnlMezmun.Controls.Add(this.profilSehifesi);
            this.pnlMezmun.Controls.Add(this.icarelerSehifesi);
            this.pnlMezmun.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMezmun.Location = new System.Drawing.Point(250, 78);
            this.pnlMezmun.Name = "pnlMezmun";
            this.pnlMezmun.Padding = new System.Windows.Forms.Padding(24);
            this.pnlMezmun.Size = new System.Drawing.Size(1110, 722);
            this.pnlMezmun.TabIndex = 2;
            //
            // masinlarSehifesi
            //
            this.masinlarSehifesi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.masinlarSehifesi.Location = new System.Drawing.Point(24, 24);
            this.masinlarSehifesi.Name = "masinlarSehifesi";
            this.masinlarSehifesi.Size = new System.Drawing.Size(1062, 674);
            this.masinlarSehifesi.TabIndex = 1;
            this.masinlarSehifesi.Visible = false;
            //
            // profilSehifesi
            //
            this.profilSehifesi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.profilSehifesi.Location = new System.Drawing.Point(24, 24);
            this.profilSehifesi.Name = "profilSehifesi";
            this.profilSehifesi.Size = new System.Drawing.Size(1062, 674);
            this.profilSehifesi.TabIndex = 2;
            this.profilSehifesi.Visible = false;
            //
            // icarelerSehifesi
            //
            this.icarelerSehifesi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.icarelerSehifesi.Location = new System.Drawing.Point(24, 24);
            this.icarelerSehifesi.Name = "icarelerSehifesi";
            this.icarelerSehifesi.Size = new System.Drawing.Size(1062, 674);
            this.icarelerSehifesi.TabIndex = 3;
            this.icarelerSehifesi.Visible = false;
            //
            // MusteriPaneliForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = AvtomobilIcaresi.Tema.Fon;
            this.ClientSize = new System.Drawing.Size(1360, 800);
            this.Controls.Add(this.pnlMezmun);
            this.Controls.Add(this.pnlUst);
            this.Controls.Add(this.pnlSol);
            this.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.MinimumSize = new System.Drawing.Size(1200, 720);
            this.Name = "MusteriPaneliForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AutoRent — Müştəri paneli";
            this.Load += new System.EventHandler(this.MusteriPaneliForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).EndInit();
            this.pnlSol.ResumeLayout(false);
            this.pnlSol.PerformLayout();
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlMezmun.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlSol;
        private System.Windows.Forms.PictureBox pbLogo;
        private System.Windows.Forms.Label lblLogoAd;
        private System.Windows.Forms.Label lblLogoAlt;
        private System.Windows.Forms.Label lblMenyu;
        private System.Windows.Forms.Panel pnlGosterici;
        private AvtomobilIcaresi.YumruDuyme btnMasinlar;
        private AvtomobilIcaresi.YumruDuyme btnProfil;
        private AvtomobilIcaresi.YumruDuyme btnIcareler;
        private AvtomobilIcaresi.YumruDuyme btnCixis;
        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblSehifeBasligi;
        private System.Windows.Forms.Label lblSehifeAlt;
        private System.Windows.Forms.Label lblTarix;
        private System.Windows.Forms.Label lblAdmin;
        private System.Windows.Forms.Panel pnlUstXett;
        private System.Windows.Forms.Panel pnlMezmun;
        private AvtomobilIcaresi.MasinlarSehifesi masinlarSehifesi;
        private AvtomobilIcaresi.ProfilSehifesi profilSehifesi;
        private AvtomobilIcaresi.IcarelerSehifesi icarelerSehifesi;
    }
}
