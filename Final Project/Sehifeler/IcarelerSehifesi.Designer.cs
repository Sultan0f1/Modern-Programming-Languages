namespace AvtomobilIcaresi
{
    partial class IcarelerSehifesi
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
            this.cmbFiltr = new System.Windows.Forms.ComboBox();
            this.lblSay = new System.Windows.Forms.Label();
            this.btnQaytar = new AvtomobilIcaresi.YumruDuyme();
            this.btnYeniIcare = new AvtomobilIcaresi.YumruDuyme();
            this.btnExcel = new AvtomobilIcaresi.YumruDuyme();
            this.pnlBosluq = new System.Windows.Forms.Panel();
            this.pnlCedvel = new AvtomobilIcaresi.YumruPanel();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMasin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNomre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMusteri = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBaslama = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBitme = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGun = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMebleg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblCedvelBasliq = new System.Windows.Forms.Label();
            this.pnlAlt = new System.Windows.Forms.Panel();
            this.lblCemi = new System.Windows.Forms.Label();
            this.pnlAltXett = new System.Windows.Forms.Panel();
            this.pnlAlet.SuspendLayout();
            this.pnlCedvel.SuspendLayout();
            this.pnlAlt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlAlet
            // 
            this.pnlAlet.BackColor = AvtomobilIcaresi.Tema.Ag;
            this.pnlAlet.Controls.Add(this.btnExcel);
            this.pnlAlet.Controls.Add(this.btnYeniIcare);
            this.pnlAlet.Controls.Add(this.btnQaytar);
            this.pnlAlet.Controls.Add(this.lblSay);
            this.pnlAlet.Controls.Add(this.cmbFiltr);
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
            this.txtAxtaris.PlaceholderText = "Maşın və ya müştəri axtar...";
            this.txtAxtaris.Size = new System.Drawing.Size(260, 29);
            this.txtAxtaris.TabIndex = 1;
            this.txtAxtaris.TextChanged += new System.EventHandler(this.IcarelerSehifesi_VisibleChanged);
            // 
            // cmbFiltr
            // 
            this.cmbFiltr.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbFiltr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbFiltr.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbFiltr.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.cmbFiltr.FormattingEnabled = true;
            this.cmbFiltr.Items.AddRange(new object[] {
            "Bütün icarələr",
            "Aktiv",
            "Bitmiş"});
            this.cmbFiltr.Location = new System.Drawing.Point(326, 19);
            this.cmbFiltr.Name = "cmbFiltr";
            this.cmbFiltr.Size = new System.Drawing.Size(150, 28);
            this.cmbFiltr.TabIndex = 2;
            this.cmbFiltr.SelectedIndexChanged += new System.EventHandler(this.IcarelerSehifesi_VisibleChanged);
            // 
            // lblSay
            // 
            this.lblSay.AutoSize = true;
            this.lblSay.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSay.ForeColor = AvtomobilIcaresi.Tema.YaziBoz;
            this.lblSay.Location = new System.Drawing.Point(486, 24);
            this.lblSay.Name = "lblSay";
            this.lblSay.Size = new System.Drawing.Size(70, 19);
            this.lblSay.TabIndex = 3;
            this.lblSay.Text = "0 icarə";
            // 
            // btnQaytar
            // 
            this.btnQaytar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnQaytar.BackColor = AvtomobilIcaresi.Tema.YasilAcig;
            this.btnQaytar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQaytar.FlatAppearance.BorderSize = 0;
            this.btnQaytar.FlatAppearance.MouseDownBackColor = AvtomobilIcaresi.Tema.YasilBasili;
            this.btnQaytar.FlatAppearance.MouseOverBackColor = AvtomobilIcaresi.Tema.YasilHover;
            this.btnQaytar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQaytar.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnQaytar.ForeColor = AvtomobilIcaresi.Tema.YasilTund;
            this.btnQaytar.Location = new System.Drawing.Point(672, 14);
            this.btnQaytar.Name = "btnQaytar";
            this.btnQaytar.Size = new System.Drawing.Size(190, 40);
            this.btnQaytar.TabIndex = 4;
            this.btnQaytar.Text = "↩  Maşını geri qəbul et";
            this.btnQaytar.UseVisualStyleBackColor = false;
            this.btnQaytar.Click += new System.EventHandler(this.btnQaytar_Click);
            // 
            // btnYeniIcare
            // 
            this.btnYeniIcare.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnYeniIcare.BackColor = AvtomobilIcaresi.Tema.Esas;
            this.btnYeniIcare.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYeniIcare.FlatAppearance.BorderSize = 0;
            this.btnYeniIcare.FlatAppearance.MouseDownBackColor = AvtomobilIcaresi.Tema.EsasBasili;
            this.btnYeniIcare.FlatAppearance.MouseOverBackColor = AvtomobilIcaresi.Tema.EsasHover;
            this.btnYeniIcare.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYeniIcare.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnYeniIcare.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.btnYeniIcare.Location = new System.Drawing.Point(872, 14);
            this.btnYeniIcare.Name = "btnYeniIcare";
            this.btnYeniIcare.Size = new System.Drawing.Size(170, 40);
            this.btnYeniIcare.TabIndex = 5;
            this.btnYeniIcare.Text = "+  Yeni icarə";
            this.btnYeniIcare.UseVisualStyleBackColor = false;
            this.btnYeniIcare.Click += new System.EventHandler(this.btnYeniIcare_Click);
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
            this.btnExcel.Location = new System.Drawing.Point(572, 14);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(92, 40);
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
            this.pnlCedvel.Controls.Add(this.pnlAlt);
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
            this.lblCedvelBasliq.Text = "📋  İcarələrin siyahısı";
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
            this.colMasin,
            this.colNomre,
            this.colMusteri,
            this.colBaslama,
            this.colBitme,
            this.colGun,
            this.colMebleg,
            this.colStatus});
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
            this.dgv.Size = new System.Drawing.Size(1022, 462);
            this.dgv.TabIndex = 1;
            // 
            // colId
            // 
            this.colId.FillWeight = 40F;
            this.colId.HeaderText = "№";
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            // 
            // colMasin
            // 
            this.colMasin.FillWeight = 160F;
            this.colMasin.HeaderText = "Maşın";
            this.colMasin.Name = "colMasin";
            this.colMasin.ReadOnly = true;
            // 
            // colNomre
            // 
            this.colNomre.FillWeight = 90F;
            this.colNomre.HeaderText = "Nömrə";
            this.colNomre.Name = "colNomre";
            this.colNomre.ReadOnly = true;
            // 
            // colMusteri
            // 
            this.colMusteri.FillWeight = 150F;
            this.colMusteri.HeaderText = "Müştəri";
            this.colMusteri.Name = "colMusteri";
            this.colMusteri.ReadOnly = true;
            // 
            // colBaslama
            // 
            this.colBaslama.FillWeight = 90F;
            this.colBaslama.HeaderText = "Başlama";
            this.colBaslama.Name = "colBaslama";
            this.colBaslama.ReadOnly = true;
            // 
            // colBitme
            // 
            this.colBitme.FillWeight = 90F;
            this.colBitme.HeaderText = "Bitmə";
            this.colBitme.Name = "colBitme";
            this.colBitme.ReadOnly = true;
            // 
            // colGun
            // 
            this.colGun.FillWeight = 50F;
            this.colGun.HeaderText = "Gün";
            this.colGun.Name = "colGun";
            this.colGun.ReadOnly = true;
            // 
            // colMebleg
            // 
            this.colMebleg.FillWeight = 90F;
            this.colMebleg.HeaderText = "Məbləğ";
            this.colMebleg.Name = "colMebleg";
            this.colMebleg.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 100F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // pnlAlt
            // 
            this.pnlAlt.Controls.Add(this.lblCemi);
            this.pnlAlt.Controls.Add(this.pnlAltXett);
            this.pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAlt.Location = new System.Drawing.Point(20, 522);
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.Size = new System.Drawing.Size(1022, 52);
            this.pnlAlt.TabIndex = 2;
            // 
            // pnlAltXett
            // 
            this.pnlAltXett.BackColor = AvtomobilIcaresi.Tema.Xett;
            this.pnlAltXett.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAltXett.Location = new System.Drawing.Point(0, 0);
            this.pnlAltXett.Name = "pnlAltXett";
            this.pnlAltXett.Size = new System.Drawing.Size(1022, 1);
            this.pnlAltXett.TabIndex = 0;
            // 
            // lblCemi
            // 
            this.lblCemi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCemi.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCemi.ForeColor = AvtomobilIcaresi.Tema.Tund;
            this.lblCemi.Location = new System.Drawing.Point(0, 1);
            this.lblCemi.Name = "lblCemi";
            this.lblCemi.Size = new System.Drawing.Size(1022, 51);
            this.lblCemi.TabIndex = 1;
            this.lblCemi.Text = "Göstərilən icarələrin cəmi:  0 ₼";
            this.lblCemi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // IcarelerSehifesi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = AvtomobilIcaresi.Tema.Fon;
            this.Controls.Add(this.pnlCedvel);
            this.Controls.Add(this.pnlBosluq);
            this.Controls.Add(this.pnlAlet);
            this.Font = new System.Drawing.Font(AvtomobilIcaresi.Tema.Yazi, 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Name = "IcarelerSehifesi";
            this.VisibleChanged += new System.EventHandler(this.IcarelerSehifesi_VisibleChanged);
            this.Size = new System.Drawing.Size(1062, 674);
            this.pnlAlet.ResumeLayout(false);
            this.pnlAlet.PerformLayout();
            this.pnlCedvel.ResumeLayout(false);
            this.pnlAlt.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private AvtomobilIcaresi.YumruPanel pnlAlet;
        private System.Windows.Forms.Label lblAxtarisIkon;
        private System.Windows.Forms.TextBox txtAxtaris;
        private System.Windows.Forms.ComboBox cmbFiltr;
        private System.Windows.Forms.Label lblSay;
        private AvtomobilIcaresi.YumruDuyme btnQaytar;
        private AvtomobilIcaresi.YumruDuyme btnYeniIcare;
        private AvtomobilIcaresi.YumruDuyme btnExcel;
        private System.Windows.Forms.Panel pnlBosluq;
        private AvtomobilIcaresi.YumruPanel pnlCedvel;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMasin;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNomre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMusteri;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBaslama;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBitme;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGun;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMebleg;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.Label lblCedvelBasliq;
        private System.Windows.Forms.Panel pnlAlt;
        private System.Windows.Forms.Label lblCemi;
        private System.Windows.Forms.Panel pnlAltXett;
    }
}
