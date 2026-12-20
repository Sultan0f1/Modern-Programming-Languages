namespace AvtomobilIcaresi
{
    partial class MusterilerSehifesi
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlAlet = new AvtomobilIcaresi.YumruPanel();
            this.lblAxtarisIkon = new System.Windows.Forms.Label();
            this.txtAxtaris = new System.Windows.Forms.TextBox();
            this.lblSay = new System.Windows.Forms.Label();
            this.btnSil = new AvtomobilIcaresi.YumruDuyme();
            this.btnDuzelis = new AvtomobilIcaresi.YumruDuyme();
            this.btnYeniMusteri = new AvtomobilIcaresi.YumruDuyme();
            this.btnExcel = new AvtomobilIcaresi.YumruDuyme();
            this.pnlBosluq = new System.Windows.Forms.Panel();
            this.pnlCedvel = new AvtomobilIcaresi.YumruPanel();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAdSoyad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTelefon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVesiqe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIcareSayi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblCedvelBasliq = new System.Windows.Forms.Label();
            this.pnlAlet.SuspendLayout();
            this.pnlCedvel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlAlet
            // 
            this.pnlAlet.BackColor = AvtomobilIcaresi.Tema.Ag;
            this.pnlAlet.Controls.Add(this.btnExcel);
            this.pnlAlet.Controls.Add(this.btnYeniMusteri);
            this.pnlAlet.Controls.Add(this.btnDuzelis);
            this.pnlAlet.Controls.Add(this.btnSil);
            this.pnlAlet.Controls.Add(this.lblSay);
            this.pnlAlet.Controls.Add(this.txtAxtaris);
            this.pnlAlet.Controls.Add(this.lblAxtarisIkon);
            this.pnlAlet.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAlet.Location = new System.Drawing.Point(0, 0);
            this.pnlAlet.Name = "pnlAlet";
            this.pnlAlet.Size = new System.Drawing.Size(1062, 68);
            this.pnlAlet.TabIndex = 0;
            // 
            // lblAxtarisIkon
            // 
            this.lblAxtarisIkon.Font = new System.Drawing.Font("Segoe UI Emoji", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblAxtarisIkon.ForeColor = AvtomobilIcaresi.Tema.YaziAcig;
            this.lblAxtarisIkon.Location = new System.Drawing.Point(18, 19);
            this.lblAxtarisIkon.Name = "lblAxtarisIkon";
            this.lblAxtarisIkon.Size = new System.Drawing.Size(30, 29);
            this.lblAxtarisIkon.TabIndex = 0;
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
            this.txtAxtaris.PlaceholderText = "Ad, telefon və ya FİN ilə axtar...";
            this.txtAxtaris.Size = new System.Drawing.Size(330, 29);
            this.txtAxtaris.TabIndex = 1;
            this.txtAxtaris.TextChanged += new System.EventHandler(this.MusterilerSehifesi_VisibleChanged);
            // 
            // lblSay
            // 
            this.lblSay.AutoSize = true;
            this.lblSay.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSay.ForeColor = AvtomobilIcaresi.Tema.YaziBoz;
            this.lblSay.Location = new System.Drawing.Point(400, 24);
            this.lblSay.Name = "lblSay";
            this.lblSay.Size = new System.Drawing.Size(70, 19);
            this.lblSay.TabIndex = 2;
            this.lblSay.Text = "0 müştəri";
            // 
            // btnSil
            // 
            this.btnSil.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSil.BackColor = AvtomobilIcaresi.Tema.QirmiziAcig;
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatAppearance.MouseDownBackColor = AvtomobilIcaresi.Tema.QirmiziBasili;
            this.btnSil.FlatAppearance.MouseOverBackColor = AvtomobilIcaresi.Tema.QirmiziHover;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnSil.ForeColor = AvtomobilIcaresi.Tema.QirmiziTund;
            this.btnSil.Location = new System.Drawing.Point(632, 14);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(110, 40);
            this.btnSil.TabIndex = 3;
            this.btnSil.Text = "🗑  Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnDuzelis
            // 
            this.btnDuzelis.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDuzelis.BackColor = AvtomobilIcaresi.Tema.Fon;
            this.btnDuzelis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDuzelis.FlatAppearance.BorderSize = 0;
            this.btnDuzelis.FlatAppearance.MouseDownBackColor = AvtomobilIcaresi.Tema.XettQalin;
            this.btnDuzelis.FlatAppearance.MouseOverBackColor = AvtomobilIcaresi.Tema.Xett;
            this.btnDuzelis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDuzelis.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnDuzelis.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.btnDuzelis.Location = new System.Drawing.Point(752, 14);
            this.btnDuzelis.Name = "btnDuzelis";
            this.btnDuzelis.Size = new System.Drawing.Size(120, 40);
            this.btnDuzelis.TabIndex = 4;
            this.btnDuzelis.Text = "✏  Düzəliş";
            this.btnDuzelis.UseVisualStyleBackColor = false;
            this.btnDuzelis.Click += new System.EventHandler(this.btnDuzelis_Click);
            // 
            // btnYeniMusteri
            // 
            this.btnYeniMusteri.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnYeniMusteri.BackColor = AvtomobilIcaresi.Tema.Esas;
            this.btnYeniMusteri.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYeniMusteri.FlatAppearance.BorderSize = 0;
            this.btnYeniMusteri.FlatAppearance.MouseDownBackColor = AvtomobilIcaresi.Tema.EsasBasili;
            this.btnYeniMusteri.FlatAppearance.MouseOverBackColor = AvtomobilIcaresi.Tema.EsasHover;
            this.btnYeniMusteri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYeniMusteri.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnYeniMusteri.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.btnYeniMusteri.Location = new System.Drawing.Point(882, 14);
            this.btnYeniMusteri.Name = "btnYeniMusteri";
            this.btnYeniMusteri.Size = new System.Drawing.Size(160, 40);
            this.btnYeniMusteri.TabIndex = 5;
            this.btnYeniMusteri.Text = "+  Qeydiyyat";
            this.btnYeniMusteri.UseVisualStyleBackColor = false;
            this.btnYeniMusteri.Click += new System.EventHandler(this.btnYeniMusteri_Click);
            // 
            // btnExcel
            // 
            this.btnExcel.BackColor = AvtomobilIcaresi.Tema.Fon;
            this.btnExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExcel.FlatAppearance.BorderSize = 0;
            this.btnExcel.FlatAppearance.MouseDownBackColor = AvtomobilIcaresi.Tema.XettQalin;
            this.btnExcel.FlatAppearance.MouseOverBackColor = AvtomobilIcaresi.Tema.Xett;
            this.btnExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExcel.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnExcel.ForeColor = AvtomobilIcaresi.Tema.YaziOrta;
            this.btnExcel.Location = new System.Drawing.Point(500, 14);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(110, 40);
            this.btnExcel.TabIndex = 10;
            this.btnExcel.Text = "📤  Excel";
            this.btnExcel.UseVisualStyleBackColor = false;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // pnlBosluq
            // 
            this.pnlBosluq.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBosluq.Location = new System.Drawing.Point(0, 68);
            this.pnlBosluq.Name = "pnlBosluq";
            this.pnlBosluq.Size = new System.Drawing.Size(1062, 20);
            this.pnlBosluq.TabIndex = 1;
            // 
            // pnlCedvel
            // 
            this.pnlCedvel.BackColor = AvtomobilIcaresi.Tema.Ag;
            this.pnlCedvel.Controls.Add(this.dgv);
            this.pnlCedvel.Controls.Add(this.lblCedvelBasliq);
            this.pnlCedvel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCedvel.Location = new System.Drawing.Point(0, 88);
            this.pnlCedvel.Name = "pnlCedvel";
            this.pnlCedvel.Padding = new System.Windows.Forms.Padding(20, 16, 20, 12);
            this.pnlCedvel.Size = new System.Drawing.Size(1062, 586);
            this.pnlCedvel.TabIndex = 2;
            // 
            // lblCedvelBasliq
            // 
            this.lblCedvelBasliq.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCedvelBasliq.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCedvelBasliq.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.lblCedvelBasliq.Location = new System.Drawing.Point(20, 16);
            this.lblCedvelBasliq.Name = "lblCedvelBasliq";
            this.lblCedvelBasliq.Size = new System.Drawing.Size(1022, 44);
            this.lblCedvelBasliq.TabIndex = 0;
            this.lblCedvelBasliq.Text = "👥  Müştərilərin siyahısı";
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = AvtomobilIcaresi.Tema.Sahe;
            this.dgv.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor = System.Drawing.Color.White;
            this.dgv.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = AvtomobilIcaresi.Tema.Fon;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = AvtomobilIcaresi.Tema.YaziSoft;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = AvtomobilIcaresi.Tema.Fon;
            dataGridViewCellStyle2.SelectionForeColor = AvtomobilIcaresi.Tema.YaziSoft;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv.ColumnHeadersHeight = 44;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colAdSoyad,
            this.colTelefon,
            this.colFin,
            this.colVesiqe,
            this.colEmail,
            this.colIcareSayi});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = AvtomobilIcaresi.Tema.Ag;
            dataGridViewCellStyle3.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            dataGridViewCellStyle3.ForeColor = AvtomobilIcaresi.Tema.TundHover;
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = AvtomobilIcaresi.Tema.EsasAcig;
            dataGridViewCellStyle3.SelectionForeColor = AvtomobilIcaresi.Tema.Tund;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.GridColor = AvtomobilIcaresi.Tema.Xett;
            this.dgv.Location = new System.Drawing.Point(20, 60);
            this.dgv.MultiSelect = false;
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            this.dgv.RowHeadersVisible = false;
            this.dgv.RowTemplate.Height = 42;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(1022, 514);
            this.dgv.TabIndex = 1;
            this.dgv.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellDoubleClick);
            // 
            // colId
            // 
            this.colId.FillWeight = 40F;
            this.colId.HeaderText = "№";
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            // 
            // colAdSoyad
            // 
            this.colAdSoyad.FillWeight = 170F;
            this.colAdSoyad.HeaderText = "Ad Soyad";
            this.colAdSoyad.Name = "colAdSoyad";
            this.colAdSoyad.ReadOnly = true;
            // 
            // colTelefon
            // 
            this.colTelefon.FillWeight = 140F;
            this.colTelefon.HeaderText = "Telefon";
            this.colTelefon.Name = "colTelefon";
            this.colTelefon.ReadOnly = true;
            // 
            // colFin
            // 
            this.colFin.FillWeight = 90F;
            this.colFin.HeaderText = "FİN kod";
            this.colFin.Name = "colFin";
            this.colFin.ReadOnly = true;
            // 
            // colVesiqe
            // 
            this.colVesiqe.FillWeight = 130F;
            this.colVesiqe.HeaderText = "Sürücülük vəsiqəsi";
            this.colVesiqe.Name = "colVesiqe";
            this.colVesiqe.ReadOnly = true;
            // 
            // colEmail
            // 
            this.colEmail.FillWeight = 180F;
            this.colEmail.HeaderText = "E-poçt";
            this.colEmail.Name = "colEmail";
            this.colEmail.ReadOnly = true;
            // 
            // colIcareSayi
            // 
            this.colIcareSayi.FillWeight = 80F;
            this.colIcareSayi.HeaderText = "İcarə sayı";
            this.colIcareSayi.Name = "colIcareSayi";
            this.colIcareSayi.ReadOnly = true;
            // 
            // MusterilerSehifesi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = AvtomobilIcaresi.Tema.Fon;
            this.Controls.Add(this.pnlCedvel);
            this.Controls.Add(this.pnlBosluq);
            this.Controls.Add(this.pnlAlet);
            this.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Name = "MusterilerSehifesi";
            this.VisibleChanged += new System.EventHandler(this.MusterilerSehifesi_VisibleChanged);
            this.Size = new System.Drawing.Size(1062, 674);
            this.pnlAlet.ResumeLayout(false);
            this.pnlAlet.PerformLayout();
            this.pnlCedvel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private AvtomobilIcaresi.YumruPanel pnlAlet;
        private System.Windows.Forms.Label lblAxtarisIkon;
        private System.Windows.Forms.TextBox txtAxtaris;
        private System.Windows.Forms.Label lblSay;
        private AvtomobilIcaresi.YumruDuyme btnSil;
        private AvtomobilIcaresi.YumruDuyme btnDuzelis;
        private AvtomobilIcaresi.YumruDuyme btnYeniMusteri;
        private AvtomobilIcaresi.YumruDuyme btnExcel;
        private System.Windows.Forms.Panel pnlBosluq;
        private AvtomobilIcaresi.YumruPanel pnlCedvel;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAdSoyad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTelefon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFin;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVesiqe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIcareSayi;
        private System.Windows.Forms.Label lblCedvelBasliq;
    }
}
