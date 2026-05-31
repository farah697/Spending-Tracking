namespace WindowsFormsApp6
{
    partial class Form1
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.txtGun = new System.Windows.Forms.TextBox();
            this.txtTutar = new System.Windows.Forms.TextBox();
            this.txtKategori = new System.Windows.Forms.TextBox();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvHarcamalar = new System.Windows.Forms.DataGridView();
            this.colAd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKategori = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTutar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGun = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblMesaj = new System.Windows.Forms.Label();
            this.btnRecursive = new System.Windows.Forms.Button();
            this.btnRapor = new System.Windows.Forms.Button();
            this.btnToplam = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.rbLinear = new System.Windows.Forms.RadioButton();
            this.btnOrtalama = new System.Windows.Forms.Button();
            this.btnEnYuksek = new System.Windows.Forms.Button();
            this.btnAra = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.rbBinary = new System.Windows.Forms.RadioButton();
            this.btnGunRaporu = new System.Windows.Forms.Button();
            this.btnKategoriHistogram = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHarcamalar)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnKaydet);
            this.groupBox1.Controls.Add(this.txtGun);
            this.groupBox1.Controls.Add(this.txtTutar);
            this.groupBox1.Controls.Add(this.txtKategori);
            this.groupBox1.Controls.Add(this.txtAd);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(52, 27);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(316, 265);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Yeni Harcama Bilgileri";
            // 
            // btnKaydet
            // 
            this.btnKaydet.Location = new System.Drawing.Point(127, 219);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(75, 40);
            this.btnKaydet.TabIndex = 8;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // txtGun
            // 
            this.txtGun.Location = new System.Drawing.Point(189, 162);
            this.txtGun.Name = "txtGun";
            this.txtGun.Size = new System.Drawing.Size(100, 26);
            this.txtGun.TabIndex = 7;
            // 
            // txtTutar
            // 
            this.txtTutar.Location = new System.Drawing.Point(189, 119);
            this.txtTutar.Name = "txtTutar";
            this.txtTutar.Size = new System.Drawing.Size(100, 26);
            this.txtTutar.TabIndex = 6;
            // 
            // txtKategori
            // 
            this.txtKategori.Location = new System.Drawing.Point(189, 78);
            this.txtKategori.Name = "txtKategori";
            this.txtKategori.Size = new System.Drawing.Size(100, 26);
            this.txtKategori.TabIndex = 5;
            // 
            // txtAd
            // 
            this.txtAd.Location = new System.Drawing.Point(189, 46);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(100, 26);
            this.txtAd.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(23, 162);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(68, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Gün No:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(27, 119);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(50, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Tutar:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(27, 84);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Kategori:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(27, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Harcama Adı:";
            // 
            // dgvHarcamalar
            // 
            this.dgvHarcamalar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHarcamalar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colAd,
            this.colKategori,
            this.colTutar,
            this.colGun});
            this.dgvHarcamalar.Location = new System.Drawing.Point(79, 413);
            this.dgvHarcamalar.Name = "dgvHarcamalar";
            this.dgvHarcamalar.RowHeadersWidth = 62;
            this.dgvHarcamalar.RowTemplate.Height = 28;
            this.dgvHarcamalar.Size = new System.Drawing.Size(935, 150);
            this.dgvHarcamalar.TabIndex = 1;
            // 
            // colAd
            // 
            this.colAd.HeaderText = "colAd";
            this.colAd.MinimumWidth = 8;
            this.colAd.Name = "colAd";
            this.colAd.Width = 150;
            // 
            // colKategori
            // 
            this.colKategori.HeaderText = "colKategori";
            this.colKategori.MinimumWidth = 8;
            this.colKategori.Name = "colKategori";
            this.colKategori.Width = 150;
            // 
            // colTutar
            // 
            this.colTutar.HeaderText = "colTutar";
            this.colTutar.MinimumWidth = 8;
            this.colTutar.Name = "colTutar";
            this.colTutar.Width = 150;
            // 
            // colGun
            // 
            this.colGun.HeaderText = "colGun";
            this.colGun.MinimumWidth = 8;
            this.colGun.Name = "colGun";
            this.colGun.Width = 150;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnKategoriHistogram);
            this.groupBox2.Controls.Add(this.btnGunRaporu);
            this.groupBox2.Controls.Add(this.btnEnYuksek);
            this.groupBox2.Controls.Add(this.btnOrtalama);
            this.groupBox2.Controls.Add(this.lblMesaj);
            this.groupBox2.Controls.Add(this.btnRecursive);
            this.groupBox2.Controls.Add(this.btnRapor);
            this.groupBox2.Controls.Add(this.btnToplam);
            this.groupBox2.Controls.Add(this.btnListele);
            this.groupBox2.Location = new System.Drawing.Point(418, 27);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(663, 265);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "İşlemler";
            // 
            // lblMesaj
            // 
            this.lblMesaj.AutoSize = true;
            this.lblMesaj.Location = new System.Drawing.Point(264, 160);
            this.lblMesaj.Name = "lblMesaj";
            this.lblMesaj.Size = new System.Drawing.Size(0, 20);
            this.lblMesaj.TabIndex = 4;
            // 
            // btnRecursive
            // 
            this.btnRecursive.Location = new System.Drawing.Point(311, 96);
            this.btnRecursive.Name = "btnRecursive";
            this.btnRecursive.Size = new System.Drawing.Size(204, 39);
            this.btnRecursive.TabIndex = 3;
            this.btnRecursive.Text = "Kayıt Sayısı";
            this.btnRecursive.UseVisualStyleBackColor = true;
            this.btnRecursive.Click += new System.EventHandler(this.btnRecursive_Click);
            // 
            // btnRapor
            // 
            this.btnRapor.Location = new System.Drawing.Point(311, 44);
            this.btnRapor.Name = "btnRapor";
            this.btnRapor.Size = new System.Drawing.Size(204, 46);
            this.btnRapor.TabIndex = 2;
            this.btnRapor.Text = "Kategori Raporu";
            this.btnRapor.UseVisualStyleBackColor = true;
            this.btnRapor.Click += new System.EventHandler(this.btnRapor_Click);
            // 
            // btnToplam
            // 
            this.btnToplam.Location = new System.Drawing.Point(48, 96);
            this.btnToplam.Name = "btnToplam";
            this.btnToplam.Size = new System.Drawing.Size(196, 39);
            this.btnToplam.TabIndex = 1;
            this.btnToplam.Text = "Toplam Harcama";
            this.btnToplam.UseVisualStyleBackColor = true;
            this.btnToplam.Click += new System.EventHandler(this.btnToplam_Click);
            // 
            // btnListele
            // 
            this.btnListele.Location = new System.Drawing.Point(48, 44);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(196, 46);
            this.btnListele.TabIndex = 0;
            this.btnListele.Text = "Harcamaları Listele";
            this.btnListele.UseVisualStyleBackColor = true;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            // 
            // rbLinear
            // 
            this.rbLinear.AutoSize = true;
            this.rbLinear.Location = new System.Drawing.Point(29, 40);
            this.rbLinear.Name = "rbLinear";
            this.rbLinear.Size = new System.Drawing.Size(129, 24);
            this.rbLinear.TabIndex = 4;
            this.rbLinear.TabStop = true;
            this.rbLinear.Text = "LinearSearch";
            this.rbLinear.UseVisualStyleBackColor = true;
            this.rbLinear.CheckedChanged += new System.EventHandler(this.btnAra_CheckedChanged);
            // 
            // btnOrtalama
            // 
            this.btnOrtalama.Location = new System.Drawing.Point(48, 141);
            this.btnOrtalama.Name = "btnOrtalama";
            this.btnOrtalama.Size = new System.Drawing.Size(196, 44);
            this.btnOrtalama.TabIndex = 5;
            this.btnOrtalama.Text = "Ortalama Hesapla";
            this.btnOrtalama.UseVisualStyleBackColor = true;
            this.btnOrtalama.Click += new System.EventHandler(this.btnOrtalama_Click);
            // 
            // btnEnYuksek
            // 
            this.btnEnYuksek.Location = new System.Drawing.Point(311, 141);
            this.btnEnYuksek.Name = "btnEnYuksek";
            this.btnEnYuksek.Size = new System.Drawing.Size(204, 41);
            this.btnEnYuksek.TabIndex = 6;
            this.btnEnYuksek.Text = "En Yüksek Tutar";
            this.btnEnYuksek.UseVisualStyleBackColor = true;
            this.btnEnYuksek.Click += new System.EventHandler(this.btnEnYuksek_Click);
            // 
            // btnAra
            // 
            this.btnAra.Location = new System.Drawing.Point(29, 112);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(75, 36);
            this.btnAra.TabIndex = 5;
            this.btnAra.Text = "Ara";
            this.btnAra.UseVisualStyleBackColor = true;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.rbBinary);
            this.groupBox3.Controls.Add(this.rbLinear);
            this.groupBox3.Controls.Add(this.btnAra);
            this.groupBox3.Location = new System.Drawing.Point(1097, 47);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(198, 245);
            this.groupBox3.TabIndex = 6;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Arama Yöntemi";
            // 
            // rbBinary
            // 
            this.rbBinary.AutoSize = true;
            this.rbBinary.Location = new System.Drawing.Point(29, 82);
            this.rbBinary.Name = "rbBinary";
            this.rbBinary.Size = new System.Drawing.Size(129, 24);
            this.rbBinary.TabIndex = 6;
            this.rbBinary.TabStop = true;
            this.rbBinary.Text = "BinarySearch";
            this.rbBinary.UseVisualStyleBackColor = true;
            // 
            // btnGunRaporu
            // 
            this.btnGunRaporu.Location = new System.Drawing.Point(48, 191);
            this.btnGunRaporu.Name = "btnGunRaporu";
            this.btnGunRaporu.Size = new System.Drawing.Size(196, 39);
            this.btnGunRaporu.TabIndex = 7;
            this.btnGunRaporu.Text = "Gün Histogram";
            this.btnGunRaporu.UseVisualStyleBackColor = true;
            this.btnGunRaporu.Click += new System.EventHandler(this.btnGunRaporu_Click);
            // 
            // btnKategoriHistogram
            // 
            this.btnKategoriHistogram.Location = new System.Drawing.Point(311, 191);
            this.btnKategoriHistogram.Name = "btnKategoriHistogram";
            this.btnKategoriHistogram.Size = new System.Drawing.Size(204, 39);
            this.btnKategoriHistogram.TabIndex = 8;
            this.btnKategoriHistogram.Text = "Kategori Histogram";
            this.btnKategoriHistogram.UseVisualStyleBackColor = true;
            this.btnKategoriHistogram.Click += new System.EventHandler(this.btnKategoriHistogram_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1383, 611);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.dgvHarcamalar);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHarcamalar)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtGun;
        private System.Windows.Forms.TextBox txtTutar;
        private System.Windows.Forms.TextBox txtKategori;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.DataGridView dgvHarcamalar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAd;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKategori;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTutar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGun;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnRecursive;
        private System.Windows.Forms.Button btnRapor;
        private System.Windows.Forms.Button btnToplam;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Label lblMesaj;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rbLinear;
        private System.Windows.Forms.Button btnEnYuksek;
        private System.Windows.Forms.Button btnOrtalama;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.RadioButton rbBinary;
        private System.Windows.Forms.Button btnGunRaporu;
        private System.Windows.Forms.Button btnKategoriHistogram;
    }
}

