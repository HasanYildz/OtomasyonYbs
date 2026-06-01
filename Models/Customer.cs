using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtomasyonYbs.Models
{
    // Madde 5-7: Table_Customer tablosuna karşılık gelen müstakil (tekil) sınıf.
    [Table("Table_Customer")]
    public class Customer
    {
        [Key]
        public int Customer_Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Customer_Name { get; set; }

        [Required]
        [MaxLength(50)]
        public string Customer_Surname { get; set; }

        [Required]
        [MaxLength(50)]
        public string Customer_Email { get; set; }

        [Required]
        [MaxLength(50)]
        public string Customer_Telephone { get; set; }

        // İLİŞKİ (one-to-many): Bir müşterinin birden çok siparişi (CustomerProduct) olabilir.
        public virtual ICollection<CustomerProduct> CustomerProducts { get; set; }
    }
}
