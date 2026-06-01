namespace OtomasyonYbs
{
    partial class FormSiparis
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lbl_musteri;
        private System.Windows.Forms.Label lbl_urun;
        private System.Windows.Forms.Label lbl_adet;
        private System.Windows.Forms.Label lbl_tarih;
        private System.Windows.Forms.ComboBox cmb_musteri;
        private System.Windows.Forms.ComboBox cmb_urun;
        private System.Windows.Forms.TextBox txt_adet;
        private System.Windows.Forms.DateTimePicker dtp_tarih;
        private System.Windows.Forms.Button btn_listele;
        private System.Windows.Forms.Button btn_ekle;
        private System.Windows.Forms.Button btn_sil;
        private System.Windows.Forms.GroupBox grp_linq;
        private System.Windows.Forms.RadioButton rb_linq1;
        private System.Windows.Forms.RadioButton rb_linq2;
        private System.Windows.Forms.Button btn_sorgula;
        private System.Windows.Forms.Label lbl_sonuc;

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lbl_musteri = new System.Windows.Forms.Label();
            this.lbl_urun = new System.Windows.Forms.Label();
            this.lbl_adet = new System.Windows.Forms.Label();
            this.lbl_tarih = new System.Windows.Forms.Label();
            this.cmb_musteri = new System.Windows.Forms.ComboBox();
            this.cmb_urun = new System.Windows.Forms.ComboBox();
            this.txt_adet = new System.Windows.Forms.TextBox();
            this.dtp_tarih = new System.Windows.Forms.DateTimePicker();
            this.btn_listele = new System.Windows.Forms.Button();
            this.btn_ekle = new System.Windows.Forms.Button();
            this.btn_sil = new System.Windows.Forms.Button();
            this.grp_linq = new System.Windows.Forms.GroupBox();
            this.rb_linq1 = new System.Windows.Forms.RadioButton();
            this.rb_linq2 = new System.Windows.Forms.RadioButton();
            this.btn_sorgula = new System.Windows.Forms.Button();
            this.lbl_sonuc = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.grp_linq.SuspendLayout();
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
            this.dataGridView1.Size = new System.Drawing.Size(620, 200);
            this.dataGridView1.TabIndex = 0;
            //
            // lbl_musteri
            //
            this.lbl_musteri.AutoSize = true;
            this.lbl_musteri.Location = new System.Drawing.Point(12, 232);
            this.lbl_musteri.Name = "lbl_musteri";
            this.lbl_musteri.Size = new System.Drawing.Size(45, 13);
            this.lbl_musteri.TabIndex = 1;
            this.lbl_musteri.Text = "Müşteri";
            //
            // lbl_urun
            //
            this.lbl_urun.AutoSize = true;
            this.lbl_urun.Location = new System.Drawing.Point(12, 262);
            this.lbl_urun.Name = "lbl_urun";
            this.lbl_urun.Size = new System.Drawing.Size(31, 13);
            this.lbl_urun.TabIndex = 2;
            this.lbl_urun.Text = "Ürün";
            //
            // lbl_adet
            //
            this.lbl_adet.AutoSize = true;
            this.lbl_adet.Location = new System.Drawing.Point(12, 292);
            this.lbl_adet.Name = "lbl_adet";
            this.lbl_adet.Size = new System.Drawing.Size(31, 13);
            this.lbl_adet.TabIndex = 3;
            this.lbl_adet.Text = "Adet";
            //
            // lbl_tarih
            //
            this.lbl_tarih.AutoSize = true;
            this.lbl_tarih.Location = new System.Drawing.Point(12, 322);
            this.lbl_tarih.Name = "lbl_tarih";
            this.lbl_tarih.Size = new System.Drawing.Size(34, 13);
            this.lbl_tarih.TabIndex = 4;
            this.lbl_tarih.Text = "Tarih";
            //
            // cmb_musteri
            //
            this.cmb_musteri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_musteri.Location = new System.Drawing.Point(80, 229);
            this.cmb_musteri.Name = "cmb_musteri";
            this.cmb_musteri.Size = new System.Drawing.Size(200, 21);
            this.cmb_musteri.TabIndex = 5;
            //
            // cmb_urun
            //
            this.cmb_urun.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_urun.Location = new System.Drawing.Point(80, 259);
            this.cmb_urun.Name = "cmb_urun";
            this.cmb_urun.Size = new System.Drawing.Size(200, 21);
            this.cmb_urun.TabIndex = 6;
            //
            // txt_adet
            //
            this.txt_adet.Location = new System.Drawing.Point(80, 289);
            this.txt_adet.Name = "txt_adet";
            this.txt_adet.Size = new System.Drawing.Size(200, 20);
            this.txt_adet.TabIndex = 7;
            this.txt_adet.Text = "1";
            //
            // dtp_tarih
            //
            this.dtp_tarih.Location = new System.Drawing.Point(80, 319);
            this.dtp_tarih.Name = "dtp_tarih";
            this.dtp_tarih.Size = new System.Drawing.Size(200, 20);
            this.dtp_tarih.TabIndex = 8;
            //
            // btn_listele
            //
            this.btn_listele.Location = new System.Drawing.Point(300, 229);
            this.btn_listele.Name = "btn_listele";
            this.btn_listele.Size = new System.Drawing.Size(100, 28);
            this.btn_listele.TabIndex = 9;
            this.btn_listele.Text = "Listele";
            this.btn_listele.UseVisualStyleBackColor = true;
            this.btn_listele.Click += new System.EventHandler(this.btn_listele_Click);
            //
            // btn_ekle
            //
            this.btn_ekle.Location = new System.Drawing.Point(300, 263);
            this.btn_ekle.Name = "btn_ekle";
            this.btn_ekle.Size = new System.Drawing.Size(100, 28);
            this.btn_ekle.TabIndex = 10;
            this.btn_ekle.Text = "Ekle";
            this.btn_ekle.UseVisualStyleBackColor = true;
            this.btn_ekle.Click += new System.EventHandler(this.btn_ekle_Click);
            //
            // btn_sil
            //
            this.btn_sil.Location = new System.Drawing.Point(300, 297);
            this.btn_sil.Name = "btn_sil";
            this.btn_sil.Size = new System.Drawing.Size(100, 28);
            this.btn_sil.TabIndex = 11;
            this.btn_sil.Text = "Sil";
            this.btn_sil.UseVisualStyleBackColor = true;
            this.btn_sil.Click += new System.EventHandler(this.btn_sil_Click);
            //
            // rb_linq1
            //
            this.rb_linq1.AutoSize = true;
            this.rb_linq1.Location = new System.Drawing.Point(10, 20);
            this.rb_linq1.Name = "rb_linq1";
            this.rb_linq1.Size = new System.Drawing.Size(200, 17);
            this.rb_linq1.TabIndex = 0;
            this.rb_linq1.Text = "Müşteri bazında toplam harcama";
            this.rb_linq1.UseVisualStyleBackColor = true;
            //
            // rb_linq2
            //
            this.rb_linq2.AutoSize = true;
            this.rb_linq2.Location = new System.Drawing.Point(10, 43);
            this.rb_linq2.Name = "rb_linq2";
            this.rb_linq2.Size = new System.Drawing.Size(200, 17);
            this.rb_linq2.TabIndex = 1;
            this.rb_linq2.Text = "Ürün bazında toplam satış adedi";
            this.rb_linq2.UseVisualStyleBackColor = true;
            //
            // btn_sorgula
            //
            this.btn_sorgula.Location = new System.Drawing.Point(10, 66);
            this.btn_sorgula.Name = "btn_sorgula";
            this.btn_sorgula.Size = new System.Drawing.Size(210, 28);
            this.btn_sorgula.TabIndex = 2;
            this.btn_sorgula.Text = "Sorgula (LINQ)";
            this.btn_sorgula.UseVisualStyleBackColor = true;
            this.btn_sorgula.Click += new System.EventHandler(this.btn_sorgula_Click);
            //
            // grp_linq
            //
            this.grp_linq.Controls.Add(this.rb_linq1);
            this.grp_linq.Controls.Add(this.rb_linq2);
            this.grp_linq.Controls.Add(this.btn_sorgula);
            this.grp_linq.Location = new System.Drawing.Point(420, 229);
            this.grp_linq.Name = "grp_linq";
            this.grp_linq.Size = new System.Drawing.Size(232, 110);
            this.grp_linq.TabIndex = 12;
            this.grp_linq.TabStop = false;
            this.grp_linq.Text = "LINQ Sorguları";
            //
            // lbl_sonuc
            //
            this.lbl_sonuc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_sonuc.Location = new System.Drawing.Point(12, 350);
            this.lbl_sonuc.Name = "lbl_sonuc";
            this.lbl_sonuc.Size = new System.Drawing.Size(640, 150);
            this.lbl_sonuc.TabIndex = 13;
            this.lbl_sonuc.Text = "Sonuçlar burada görünecek...";
            //
            // FormSiparis
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(664, 511);
            this.Controls.Add(this.lbl_sonuc);
            this.Controls.Add(this.grp_linq);
            this.Controls.Add(this.btn_sil);
            this.Controls.Add(this.btn_ekle);
            this.Controls.Add(this.btn_listele);
            this.Controls.Add(this.dtp_tarih);
            this.Controls.Add(this.txt_adet);
            this.Controls.Add(this.cmb_urun);
            this.Controls.Add(this.cmb_musteri);
            this.Controls.Add(this.lbl_tarih);
            this.Controls.Add(this.lbl_adet);
            this.Controls.Add(this.lbl_urun);
            this.Controls.Add(this.lbl_musteri);
            this.Controls.Add(this.dataGridView1);
            this.Name = "FormSiparis";
            this.Text = "Sipariş Yönetimi (Table_CustomerProduct)";
            this.Load += new System.EventHandler(this.FormSiparis_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.grp_linq.ResumeLayout(false);
            this.grp_linq.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
