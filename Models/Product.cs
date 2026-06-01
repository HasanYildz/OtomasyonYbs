using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtomasyonYbs.Models
{
    // Table_Product tablosuna karşılık gelen sınıf.
    [Table("Table_Product")]
    public class Product
    {
        [Key]
        public int Product_Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Product_Name { get; set; }

        [Required]
        public decimal Product_Price { get; set; }

        [Required]
        public int Product_Stock { get; set; }

        // İLİŞKİ (one-to-many): Bir ürün birden çok siparişte (CustomerProduct) yer alabilir.
        public virtual ICollection<CustomerProduct> CustomerProducts { get; set; }
    }
}
