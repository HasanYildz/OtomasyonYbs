using System.Data.Entity;
using OtomasyonYbs.Models;

namespace OtomasyonYbs.Data
{
    // Madde 8-9: App.config içindeki connectionString name değeri ("CustomerDbContext")
    // ile AYNI isimde olan DbContext sınıfı.
    // base("name=CustomerDbContext") diyerek hangi bağlantı dizesini kullanacağını belirtiyoruz.
    public class CustomerDbContext : DbContext
    {
        public CustomerDbContext() : base("name=CustomerDbContext")
        {
        }

        // Madde 5 (puanlama): Tüm tablolar burada DbSet olarak tanıtılır.
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<CustomerProduct> CustomerProducts { get; set; }
    }
}
