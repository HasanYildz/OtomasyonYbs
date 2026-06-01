namespace OtomasyonYbs
{
    partial class FormMusteri
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btn_listele;
        private System.Windows.Forms.Button btn_ekle;
        private System.Windows.Forms.Button btn_sil;
        private System.Windows.Forms.Button btn_guncelle;
        private System.Windows.Forms.Button btn_siparisler;
        private System.Windows.Forms.Label lbl_isim;
        private System.Windows.Forms.Label lbl_soyisim;
        private System.Windows.Forms.Label lbl_mail;
        private System.Windows.Forms.Label lbl_telefon;
        private System.Windows.Forms.TextBox txt_isim;
        private System.Windows.Forms.TextBox txt_soyisim;
        private System.Windows.Forms.TextBox txt_mail;
        private System.Windows.Forms.TextBox txt_telefon;

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btn_listele = new System.Windows.Forms.Button();
            this.btn_ekle = new System.Windows.Forms.Button();
            this.btn_sil = new System.Windows.Forms.Button();
            this.btn_guncelle = new System.Windows.Forms.Button();
            this.btn_siparisler = new System.Windows.Forms.Button();
            this.lbl_isim = new System.Windows.Forms.Label();
            this.lbl_soyisim = new System.Windows.Forms.Label();
            this.lbl_mail = new System.Windows.Forms.Label();
            this.lbl_telefon = new System.Windows.Forms.Label();
            this.txt_isim = new System.Windows.Forms.TextBox();
            this.txt_soyisim = new System.Windows.Forms.TextBox();
            this.txt_mail = new System.Windows.Forms.TextBox();
            this.txt_telefon = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            //
            // dataGridView1
            //
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Size = new System.Drawing.Size(560, 220);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            //
            // lbl_isim
            //
            this.lbl_isim.AutoSize = true;
            this.lbl_isim.Location = new System.Drawing.Point(12, 255);
            this.lbl_isim.Name = "lbl_isim";
            this.lbl_isim.Size = new System.Drawing.Size(31, 13);
            this.lbl_isim.TabIndex = 1;
            this.lbl_isim.Text = "İsim";
            //
            // lbl_soyisim
            //
            this.lbl_soyisim.AutoSize = true;
            this.lbl_soyisim.Location = new System.Drawing.Point(12, 285);
            this.lbl_soyisim.Name = "lbl_soyisim";
            this.lbl_soyisim.Size = new System.Drawing.Size(47, 13);
            this.lbl_soyisim.TabIndex = 2;
            this.lbl_soyisim.Text = "Soyisim";
            //
            // lbl_mail
            //
            this.lbl_mail.AutoSize = true;
            this.lbl_mail.Location = new System.Drawing.Point(12, 315);
            this.lbl_mail.Name = "lbl_mail";
            this.lbl_mail.Size = new System.Drawing.Size(31, 13);
            this.lbl_mail.TabIndex = 3;
            this.lbl_mail.Text = "Mail";
            //
            // lbl_telefon
            //
            this.lbl_telefon.AutoSize = true;
            this.lbl_telefon.Location = new System.Drawing.Point(12, 345);
            this.lbl_telefon.Name = "lbl_telefon";
            this.lbl_telefon.Size = new System.Drawing.Size(46, 13);
            this.lbl_telefon.TabIndex = 4;
            this.lbl_telefon.Text = "Telefon";
            //
            // txt_isim
            //
            this.txt_isim.Location = new System.Drawing.Point(80, 252);
            this.txt_isim.Name = "txt_isim";
            this.txt_isim.Size = new System.Drawing.Size(200, 20);
            this.txt_isim.TabIndex = 5;
            //
            // txt_soyisim
            //
            this.txt_soyisim.Location = new System.Drawing.Point(80, 282);
            this.txt_soyisim.Name = "txt_soyisim";
            this.txt_soyisim.Size = new System.Drawing.Size(200, 20);
            this.txt_soyisim.TabIndex = 6;
            //
            // txt_mail
            //
            this.txt_mail.Location = new System.Drawing.Point(80, 312);
            this.txt_mail.Name = "txt_mail";
            this.txt_mail.Size = new System.Drawing.Size(200, 20);
            this.txt_mail.TabIndex = 7;
            //
            // txt_telefon
            //
            this.txt_telefon.Location = new System.Drawing.Point(80, 342);
            this.txt_telefon.Name = "txt_telefon";
            this.txt_telefon.Size = new System.Drawing.Size(200, 20);
            this.txt_telefon.TabIndex = 8;
            //
            // btn_listele
            //
            this.btn_listele.Location = new System.Drawing.Point(330, 252);
            this.btn_listele.Name = "btn_listele";
            this.btn_listele.Size = new System.Drawing.Size(110, 30);
            this.btn_listele.TabIndex = 9;
            this.btn_listele.Text = "Listele";
            this.btn_listele.UseVisualStyleBackColor = true;
            this.btn_listele.Click += new System.EventHandler(this.btn_listele_Click);
            //
            // btn_ekle
            //
            this.btn_ekle.Location = new System.Drawing.Point(460, 252);
            this.btn_ekle.Name = "btn_ekle";
            this.btn_ekle.Size = new System.Drawing.Size(110, 30);
            this.btn_ekle.TabIndex = 10;
            this.btn_ekle.Text = "Ekle";
            this.btn_ekle.UseVisualStyleBackColor = true;
            this.btn_ekle.Click += new System.EventHandler(this.btn_ekle_Click);
            //
            // btn_sil
            //
            this.btn_sil.Location = new System.Drawing.Point(330, 292);
            this.btn_sil.Name = "btn_sil";
            this.btn_sil.Size = new System.Drawing.Size(110, 30);
            this.btn_sil.TabIndex = 11;
            this.btn_sil.Text = "Sil";
            this.btn_sil.UseVisualStyleBackColor = true;
            this.btn_sil.Click += new System.EventHandler(this.btn_sil_Click);
            //
            // btn_guncelle
            //
            this.btn_guncelle.Location = new System.Drawing.Point(460, 292);
            this.btn_guncelle.Name = "btn_guncelle";
            this.btn_guncelle.Size = new System.Drawing.Size(110, 30);
            this.btn_guncelle.TabIndex = 12;
            this.btn_guncelle.Text = "Güncelle";
            this.btn_guncelle.UseVisualStyleBackColor = true;
            this.btn_guncelle.Click += new System.EventHandler(this.btn_guncelle_Click);
            //
            // btn_siparisler
            //
            this.btn_siparisler.Location = new System.Drawing.Point(330, 332);
            this.btn_siparisler.Name = "btn_siparisler";
            this.btn_siparisler.Size = new System.Drawing.Size(240, 30);
            this.btn_siparisler.TabIndex = 13;
            this.btn_siparisler.Text = "Siparişler (Çoklu Tablo + LINQ)";
            this.btn_siparisler.UseVisualStyleBackColor = true;
            this.btn_siparisler.Click += new System.EventHandler(this.btn_siparisler_Click);
            //
            // FormMusteri
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 381);
            this.Controls.Add(this.btn_siparisler);
            this.Controls.Add(this.btn_guncelle);
            this.Controls.Add(this.btn_sil);
            this.Controls.Add(this.btn_ekle);
            this.Controls.Add(this.btn_listele);
            this.Controls.Add(this.txt_telefon);
            this.Controls.Add(this.txt_mail);
            this.Controls.Add(this.txt_soyisim);
            this.Controls.Add(this.txt_isim);
            this.Controls.Add(this.lbl_telefon);
            this.Controls.Add(this.lbl_mail);
            this.Controls.Add(this.lbl_soyisim);
            this.Controls.Add(this.lbl_isim);
            this.Controls.Add(this.dataGridView1);
            this.Name = "FormMusteri";
            this.Text = "Müşteri Yönetimi (Table_Customer)";
            this.Load += new System.EventHandler(this.FormMusteri_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
