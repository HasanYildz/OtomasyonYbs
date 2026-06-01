using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtomasyonYbs.Models
{
    // Table_CustomerProduct: İKİ tablonun (Customer + Product) işleme sokulduğu ARACI tablo.
    // Müşteri ile ürünü bir sipariş satırı üzerinden birbirine bağlar.
    [Table("Table_CustomerProduct")]
    public class CustomerProduct
    {
        [Key]
        public int CustomerProduct_Id { get; set; }

        // Customer tablosuna foreign key
        [Required]
        public int Customer_Id { get; set; }

        // Product tablosuna foreign key
        [Required]
        public int Product_Id { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public DateTime OrderDate { get; set; }

        // İLİŞKİ (many-to-one): Bu sipariş satırı TEK bir müşteriye aittir.
        [ForeignKey("Customer_Id")]
        public virtual Customer Customer { get; set; }

        // İLİŞKİ (many-to-one): Bu sipariş satırı TEK bir ürüne aittir.
        [ForeignKey("Product_Id")]
        public virtual Product Product { get; set; }
    }
}
