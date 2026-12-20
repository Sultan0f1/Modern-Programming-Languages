namespace AvtomobilIcaresi
{
    partial class MasinlarSehifesi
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlAlet = new AvtomobilIcaresi.YumruPanel();
            this.btnYeniMasin = new AvtomobilIcaresi.YumruDuyme();
            this.lblSay = new System.Windows.Forms.Label();
            this.cmbVeziyyet = new System.Windows.Forms.ComboBox();
            this.lblAxtarisIkon = new System.Windows.Forms.Label();
            this.txtAxtaris = new System.Windows.Forms.TextBox();
            this.pnlBosluq = new System.Windows.Forms.Panel();
            this.flpMasinlar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblBos = new System.Windows.Forms.Label();
            this.pnlAlet.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlAlet
            //
            this.pnlAlet.BackColor = AvtomobilIcaresi.Tema.Ag;
            this.pnlAlet.Controls.Add(this.btnYeniMasin);
            this.pnlAlet.Controls.Add(this.lblSay);
            this.pnlAlet.Controls.Add(this.cmbVeziyyet);
            this.pnlAlet.Controls.Add(this.lblAxtarisIkon);
            this.pnlAlet.Controls.Add(this.txtAxtaris);
            this.pnlAlet.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAlet.Location = new System.Drawing.Point(0, 0);
            this.pnlAlet.Name = "pnlAlet";
            this.pnlAlet.Size = new System.Drawing.Size(1062, 68);
            this.pnlAlet.TabIndex = 0;
            //
            // btnYeniMasin
            //
            this.btnYeniMasin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnYeniMasin.BackColor = AvtomobilIcaresi.Tema.Esas;
            this.btnYeniMasin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYeniMasin.FlatAppearance.BorderSize = 0;
            this.btnYeniMasin.FlatAppearance.MouseDownBackColor = AvtomobilIcaresi.Tema.EsasBasili;
            this.btnYeniMasin.FlatAppearance.MouseOverBackColor = AvtomobilIcaresi.Tema.EsasHover;
            this.btnYeniMasin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYeniMasin.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnYeniMasin.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.btnYeniMasin.Location = new System.Drawing.Point(862, 14);
            this.btnYeniMasin.Name = "btnYeniMasin";
            this.btnYeniMasin.Size = new System.Drawing.Size(180, 40);
            this.btnYeniMasin.TabIndex = 2;
            this.btnYeniMasin.Text = "+  Yeni maşın";
            this.btnYeniMasin.UseVisualStyleBackColor = false;
            this.btnYeniMasin.Click += new System.EventHandler(this.btnYeniMasin_Click);
            //
            // lblSay
            //
            this.lblSay.AutoSize = true;
            this.lblSay.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSay.ForeColor = AvtomobilIcaresi.Tema.YaziBoz;
            this.lblSay.Location = new System.Drawing.Point(580, 24);
            this.lblSay.Name = "lblSay";
            this.lblSay.Size = new System.Drawing.Size(70, 19);
            this.lblSay.TabIndex = 3;
            this.lblSay.Text = "0 maşın";
            //
            // cmbVeziyyet
            //
            this.cmbVeziyyet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbVeziyyet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVeziyyet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbVeziyyet.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbVeziyyet.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.cmbVeziyyet.FormattingEnabled = true;
            this.cmbVeziyyet.Items.AddRange(new object[] {
            "Bütün maşınlar",
            "Mövcud",
            "İcarədə",
            "Təmirdə"});
            this.cmbVeziyyet.Location = new System.Drawing.Point(380, 19);
            this.cmbVeziyyet.Name = "cmbVeziyyet";
            this.cmbVeziyyet.Size = new System.Drawing.Size(180, 28);
            this.cmbVeziyyet.TabIndex = 1;
            this.cmbVeziyyet.SelectedIndexChanged += new System.EventHandler(this.MasinlarSehifesi_VisibleChanged);
            //
            // lblAxtarisIkon
            //
            this.lblAxtarisIkon.Font = new System.Drawing.Font("Segoe UI Emoji", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblAxtarisIkon.ForeColor = AvtomobilIcaresi.Tema.YaziAcig;
            this.lblAxtarisIkon.Location = new System.Drawing.Point(18, 19);
            this.lblAxtarisIkon.Name = "lblAxtarisIkon";
            this.lblAxtarisIkon.Size = new System.Drawing.Size(30, 29);
            this.lblAxtarisIkon.TabIndex = 4;
            this.lblAxtarisIkon.Text = "🔍";
            this.lblAxtarisIkon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // txtAxtaris
            //
            this.txtAxtaris.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.txtAxtaris.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAxtaris.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtAxtaris.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.txtAxtaris.Location = new System.Drawing.Point(50, 19);
            this.txtAxtaris.Name = "txtAxtaris";
            this.txtAxtaris.PlaceholderText = "Marka, model və ya nömrə ilə axtar...";
            this.txtAxtaris.Size = new System.Drawing.Size(310, 29);
            this.txtAxtaris.TabIndex = 0;
            this.txtAxtaris.TextChanged += new System.EventHandler(this.MasinlarSehifesi_VisibleChanged);
            //
            // pnlBosluq
            //
            this.pnlBosluq.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBosluq.Location = new System.Drawing.Point(0, 68);
            this.pnlBosluq.Name = "pnlBosluq";
            this.pnlBosluq.Size = new System.Drawing.Size(1062, 20);
            this.pnlBosluq.TabIndex = 1;
            //
            // flpMasinlar
            //
            this.flpMasinlar.AutoScroll = true;
            this.flpMasinlar.BackColor = AvtomobilIcaresi.Tema.Fon;
            this.flpMasinlar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMasinlar.Location = new System.Drawing.Point(0, 88);
            this.flpMasinlar.Name = "flpMasinlar";
            this.flpMasinlar.Size = new System.Drawing.Size(1062, 586);
            this.flpMasinlar.TabIndex = 2;
            //
            // lblBos
            //
            this.lblBos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBos.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblBos.ForeColor = AvtomobilIcaresi.Tema.YaziAcig;
            this.lblBos.Location = new System.Drawing.Point(0, 88);
            this.lblBos.Name = "lblBos";
            this.lblBos.Size = new System.Drawing.Size(1062, 586);
            this.lblBos.TabIndex = 3;
            this.lblBos.Text = "🔎\r\nHeç bir maşın tapılmadı";
            this.lblBos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBos.Visible = false;
            //
            // MasinlarSehifesi
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = AvtomobilIcaresi.Tema.Fon;
            this.Controls.Add(this.lblBos);
            this.Controls.Add(this.flpMasinlar);
            this.Controls.Add(this.pnlBosluq);
            this.Controls.Add(this.pnlAlet);
            this.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Name = "MasinlarSehifesi";
            this.VisibleChanged += new System.EventHandler(this.MasinlarSehifesi_VisibleChanged);
            this.Size = new System.Drawing.Size(1062, 674);
            this.pnlAlet.ResumeLayout(false);
            this.pnlAlet.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private AvtomobilIcaresi.YumruPanel pnlAlet;
        private System.Windows.Forms.Label lblAxtarisIkon;
        private System.Windows.Forms.TextBox txtAxtaris;
        private System.Windows.Forms.ComboBox cmbVeziyyet;
        public System.Windows.Forms.Label lblSay;
        private AvtomobilIcaresi.YumruDuyme btnYeniMasin;
        private System.Windows.Forms.Panel pnlBosluq;
        public System.Windows.Forms.FlowLayoutPanel flpMasinlar;
        public System.Windows.Forms.Label lblBos;
    }
}
