using System;
using System.Linq;
using System.Windows.Forms;
using OtomasyonYbs.Data;
using OtomasyonYbs.Models;

namespace OtomasyonYbs
{
    // ARACI tablo formu: Customer + Product tablolarını birlikte işleyen CustomerProduct tablosu.
    // Madde 6 (puanlama): aracı tablo için 3 temel işlem (Ekle / Listele / Sil) -> GÜNCELLEME YOK.
    // Madde 7 (puanlama): en az 2 LINQ sorgusu radio button ile gösterilir, sonuç label'a yazılır.
    public partial class FormSiparis : Form
    {
        private readonly CustomerDbContext db = new CustomerDbContext();

        public FormSiparis()
        {
            InitializeComponent();
        }

        private void FormSiparis_Load(object sender, EventArgs e)
        {
            // Sipariş verebilmek için ürün gerekiyor; hiç ürün yoksa örnek ürünler ekle.
            if (!db.Products.Any())
            {
                db.Products.Add(new Product { Product_Name = "Klavye", Product_Price = 350m, Product_Stock = 100 });
                db.Products.Add(new Product { Product_Name = "Mouse", Product_Price = 250m, Product_Stock = 100 });
                db.Products.Add(new Product { Product_Name = "Monitör", Product_Price = 4500m, Product_Stock = 50 });
                db.SaveChanges();
            }

            ComboDoldur();
            rb_linq1.Checked = true;
            btn_listele.PerformClick();
        }

        private void ComboDoldur()
        {
            // Müşteri combobox'ı
            cmb_musteri.DataSource = db.Customers
                .Select(c => new { c.Customer_Id, AdSoyad = c.Customer_Name + " " + c.Customer_Surname })
                .ToList();
            cmb_musteri.DisplayMember = "AdSoyad";
            cmb_musteri.ValueMember = "Customer_Id";

            // Ürün combobox'ı
            cmb_urun.DataSource = db.Products
                .Select(p => new { p.Product_Id, p.Product_Name })
                .ToList();
            cmb_urun.DisplayMember = "Product_Name";
            cmb_urun.ValueMember = "Product_Id";
        }

        // ---- LISTELE (1. işlem) ----
        private void btn_listele_Click(object sender, EventArgs e)
        {
            // İki tablodan join ile okunur (müşteri adı + ürün adı birlikte gösterilir).
            var liste = (from cp in db.CustomerProducts
                         join c in db.Customers on cp.Customer_Id equals c.Customer_Id
                         join p in db.Products on cp.Product_Id equals p.Product_Id
                         select new
                         {
                             cp.CustomerProduct_Id,
                             Musteri = c.Customer_Name + " " + c.Customer_Surname,
                             Urun = p.Product_Name,
                             cp.Quantity,
                             Tutar = cp.Quantity * p.Product_Price,
                             cp.OrderDate
                         }).ToList();

            dataGridView1.DataSource = liste;
        }

        // ---- EKLE (2. işlem) ----
        private void btn_ekle_Click(object sender, EventArgs e)
        {
            if (cmb_musteri.SelectedValue == null || cmb_urun.SelectedValue == null)
            {
                MessageBox.Show("Lütfen müşteri ve ürün seçin. (Önce müşteri eklemelisiniz.)");
                return;
            }

            if (!int.TryParse(txt_adet.Text, out int adet) || adet <= 0)
            {
                MessageBox.Show("Geçerli bir adet girin.");
                return;
            }

            CustomerProduct siparis = new CustomerProduct
            {
                Customer_Id = (int)cmb_musteri.SelectedValue,
                Product_Id = (int)cmb_urun.SelectedValue,
                Quantity = adet,
                OrderDate = dtp_tarih.Value
            };

            db.CustomerProducts.Add(siparis);
            db.SaveChanges();

            MessageBox.Show("Sipariş Eklendi!");
            btn_listele.PerformClick();
        }

        // ---- SIL (3. işlem) ----
        private void btn_sil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silmek için bir satır seçin.");
                return;
            }

            int selectedId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["CustomerProduct_Id"].Value);
            CustomerProduct siparis = db.CustomerProducts.Find(selectedId);

            if (siparis != null)
            {
                db.CustomerProducts.Remove(siparis);
                db.SaveChanges();

                MessageBox.Show("Sipariş Silindi!");
                btn_listele.PerformClick();
            }
        }

        // ---- LINQ SORGULARI (Madde 7) ----
        private void btn_sorgula_Click(object sender, EventArgs e)
        {
            if (rb_linq1.Checked)
            {
                // 1. LINQ: Müşteri bazında toplam harcama tutarı (3 tablo join + group by + sum)
                var sonuc = (from cp in db.CustomerProducts
                             join c in db.Customers on cp.Customer_Id equals c.Customer_Id
                             join p in db.Products on cp.Product_Id equals p.Product_Id
                             group new { cp, p } by c.Customer_Name + " " + c.Customer_Surname into g
                             select new
                             {
                                 Musteri = g.Key,
                                 ToplamHarcama = g.Sum(x => x.cp.Quantity * x.p.Product_Price)
                             })
                             .OrderByDescending(x => x.ToplamHarcama)
                             .ToList();

                string metin = "MÜŞTERİ BAZINDA TOPLAM HARCAMA\r\n--------------------------------\r\n";
                foreach (var s in sonuc)
                    metin += $"{s.Musteri}: {s.ToplamHarcama:N2} TL\r\n";

                lbl_sonuc.Text = sonuc.Count == 0 ? "Kayıt yok." : metin;
            }
            else
            {
                // 2. LINQ: Ürün bazında toplam satılan adet (en çok satılan ürün)
                var sonuc = (from cp in db.CustomerProducts
                             join p in db.Products on cp.Product_Id equals p.Product_Id
                             group cp by p.Product_Name into g
                             select new
                             {
                                 Urun = g.Key,
                                 ToplamAdet = g.Sum(x => x.Quantity)
                             })
                             .OrderByDescending(x => x.ToplamAdet)
                             .ToList();

                string metin = "ÜRÜN BAZINDA TOPLAM SATIŞ ADEDİ\r\n--------------------------------\r\n";
                foreach (var s in sonuc)
                    metin += $"{s.Urun}: {s.ToplamAdet} adet\r\n";

                lbl_sonuc.Text = sonuc.Count == 0 ? "Kayıt yok." : metin;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db?.Dispose();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
