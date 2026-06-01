using System;
using System.Linq;
using System.Windows.Forms;
using OtomasyonYbs.Data;
using OtomasyonYbs.Models;

namespace OtomasyonYbs
{
    // MÜSTAKİL (tekil) tablo formu: sadece Customer tablosu üzerinde
    // 4 temel veritabanı işlemi (Listele / Ekle / Sil / Güncelle) yapılır.
    public partial class FormMusteri : Form
    {
        // Tüm form boyunca kullanılacak DbContext nesnesi.
        private readonly CustomerDbContext db = new CustomerDbContext();

        public FormMusteri()
        {
            InitializeComponent();
        }

        private void FormMusteri_Load(object sender, EventArgs e)
        {
            // Form açılınca mevcut kayıtları getir.
            btn_listele.PerformClick();
        }

        // ---- LISTELE ----
        private void btn_listele_Click(object sender, EventArgs e)
        {
            // ToList() ile veritabanından çekip DataGridView'e bağlıyoruz.
            dataGridView1.DataSource = db.Customers
                .Select(c => new
                {
                    c.Customer_Id,
                    c.Customer_Name,
                    c.Customer_Surname,
                    c.Customer_Email,
                    c.Customer_Telephone
                })
                .ToList();

            TemizleTextbox();
        }

        // ---- EKLE ----
        private void btn_ekle_Click(object sender, EventArgs e)
        {
            if (!AlanlarDolu()) return;

            Customer customer = new Customer
            {
                Customer_Name = txt_isim.Text.Trim(),
                Customer_Surname = txt_soyisim.Text.Trim(),
                Customer_Email = txt_mail.Text.Trim(),
                Customer_Telephone = txt_telefon.Text.Trim()
            };

            db.Customers.Add(customer);
            db.SaveChanges();

            MessageBox.Show("Kayıt Eklendi!");
            btn_listele.PerformClick();
        }

        // ---- SIL ----
        private void btn_sil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silmek için bir satır seçin.");
                return;
            }

            int selectedId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Customer_Id"].Value);
            Customer customer = db.Customers.Find(selectedId);

            if (customer != null)
            {
                db.Customers.Remove(customer);
                db.SaveChanges();

                MessageBox.Show("Kayıt Silindi!");
                btn_listele.PerformClick();
            }
        }

        // ---- GÜNCELLE (Madde 16) ----
        private void btn_guncelle_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int selectedId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Customer_Id"].Value);
                Customer customer = db.Customers.Find(selectedId);

                if (customer != null)
                {
                    customer.Customer_Name = txt_isim.Text;
                    customer.Customer_Surname = txt_soyisim.Text;
                    customer.Customer_Email = txt_mail.Text;
                    customer.Customer_Telephone = txt_telefon.Text;

                    db.SaveChanges();

                    MessageBox.Show("Kayıt Güncellendi!");

                    btn_listele.PerformClick();
                }
            }
        }

        // ---- Madde 15: Seçilen satırın textbox'lara aktarılması ----
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // bir hücre seçildiyse
            {
                txt_isim.Text = dataGridView1.Rows[e.RowIndex].Cells["Customer_Name"].Value.ToString();
                txt_soyisim.Text = dataGridView1.Rows[e.RowIndex].Cells["Customer_Surname"].Value.ToString();
                txt_mail.Text = dataGridView1.Rows[e.RowIndex].Cells["Customer_Email"].Value.ToString();
                txt_telefon.Text = dataGridView1.Rows[e.RowIndex].Cells["Customer_Telephone"].Value.ToString();
            }
        }

        // ---- Çoklu tablo (sipariş) formunu açar ----
        private void btn_siparisler_Click(object sender, EventArgs e)
        {
            FormSiparis form = new FormSiparis();
            form.ShowDialog();
        }

        private bool AlanlarDolu()
        {
            if (string.IsNullOrWhiteSpace(txt_isim.Text) ||
                string.IsNullOrWhiteSpace(txt_soyisim.Text) ||
                string.IsNullOrWhiteSpace(txt_mail.Text) ||
                string.IsNullOrWhiteSpace(txt_telefon.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return false;
            }
            return true;
        }

        private void TemizleTextbox()
        {
            txt_isim.Clear();
            txt_soyisim.Clear();
            txt_mail.Clear();
            txt_telefon.Clear();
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
