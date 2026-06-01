# Otomasyon_Ybs2b — Entity Framework Code First WinForms Projesi

C# (.NET Framework 4.8) Windows Forms + Entity Framework 6 (Code First) + SQL Server.
Bu döküman, projenin **adım adım nasıl yapıldığını** ve **puanlama maddelerinin her birinin nerede karşılandığını** anlatır.

---

## 0. Projeyi Çalıştırma

1. `OtomasyonYbs.sln` dosyasını Visual Studio ile açın.
2. **App.config** içindeki bağlantı dizesinde `Data Source` kısmını **kendi SQL Server örnek adınızla** değiştirin.
   - Bu projede `DESKTOP-LTNDBNI\SQLEXPRESS` kullanıldı. Sizde örn. `DESKTOP-7DAR20I\SQLEXPRESS` olabilir.
   - SQL Server örnek adınızı öğrenmek için SSMS açılışındaki sunucu adına bakın.
3. F5 ile çalıştırın. **Veritabanını elle oluşturmanıza gerek yok**: Code First ilk çalışmada
   `Otomasyon_Ybs2b` veritabanını ve tabloları otomatik oluşturur.

> Bu makinede proje derlendi (0 hata), çalıştırıldı ve veritabanı + 3 tablo + 2 foreign key
> Entity Framework tarafından otomatik üretildi. LINQ sorguları test edildi (aşağıda "Doğrulama").

---

## 1. Mimari Genel Bakış

```
OtomasyonYbs/
├── OtomasyonYbs.csproj      → .NET Framework 4.8, WinForms, EntityFramework 6.4.4
├── App.config               → connectionString ("CustomerDbContext") + EF sağlayıcı ayarları
├── Program.cs               → Uygulama girişi (FormMusteri açılır)
├── Models/
│   ├── Customer.cs          → Table_Customer  (müstakil/tekil tablo)
│   ├── Product.cs           → Table_Product
│   └── CustomerProduct.cs   → Table_CustomerProduct (ARACI tablo: Customer+Product)
├── Data/
│   └── CustomerDbContext.cs → Tek DbContext, 3 DbSet
├── FormMusteri.cs / .Designer.cs   → Müşteri CRUD (4 işlem)
└── FormSiparis.cs / .Designer.cs   → Sipariş (aracı tablo) 3 işlem + 2 LINQ
```

---

## 2. Temel Proje Maddelerinin Karşılanması (1–16)

| Madde | Ne istendi | Nerede / Nasıl yapıldı |
|------|-------------|------------------------|
| 1 | .NET Framework WinForms projesi | `OtomasyonYbs.csproj` (`net48`, `UseWindowsForms`) |
| 2 | 1 DataGridView, 4 buton, 4 label, 4 textbox | `FormMusteri.Designer.cs` |
| 3 | NuGet → EntityFramework | `csproj` içinde `PackageReference EntityFramework 6.4.4` |
| 4 | App.config connectionString | `App.config` (`name="CustomerDbContext"`) |
| 5 | Tabloya karşılık Class (Customer) | `Models/Customer.cs`, `[Table("Table_Customer")]` |
| 6 | DataAnnotations using satırları | `Customer.cs` üst kısmı |
| 7 | Property + `[Required]` + `[MaxLength]` + `[Key]` | `Customer.cs` |
| 8–9 | connectionString adıyla aynı DbContext sınıfı | `Data/CustomerDbContext.cs` (`base("name=CustomerDbContext")`) |
| 15 | Seçilen satırı textbox'lara aktar | `FormMusteri.dataGridView1_CellClick` |
| 16 | Güncelleme kodu | `FormMusteri.btn_guncelle_Click` |

**Müşteri formundaki 4 temel işlem (`FormMusteri.cs`):**
- **Listele** → `db.Customers.ToList()` ile DataGridView'e bağlama
- **Ekle** → `db.Customers.Add(...)` + `db.SaveChanges()`
- **Sil** → `db.Customers.Find(id)` → `Remove` + `SaveChanges()`
- **Güncelle** → `Find(id)` → property güncelle → `SaveChanges()`

---

## 3. Puanlama Maddelerinin Karşılanması (1–8)

| Madde | Ne istendi | Nerede karşılandı |
|------|-------------|-------------------|
| 1 | SQL'de en az 3 tablo | `Table_Customer`, `Table_Product`, `Table_CustomerProduct` (Code First üretti) |
| 2 | Tüm tablolar birbiriyle ilişkili, boşta tablo yok | Product↔CustomerProduct↔Customer zinciri (2 FK) |
| 3 | Tüm tabloların C# sınıfı | `Models/` altındaki 3 sınıf |
| 4 | Sınıflarda one-to-many / many-to-one ilişki | `ICollection<CustomerProduct>` (Customer & Product), `virtual Customer/Product` (CustomerProduct) |
| 5 | Tek ContextDb, tüm tablolar DbSet | `CustomerDbContext` → 3 `DbSet` |
| 6 | 1 müstakil tablo 4 işlem + 1 aracı tablo 3 işlem (update yok) | `FormMusteri` (4 işlem), `FormSiparis` (Ekle/Listele/Sil — güncelleme YOK) |
| 7 | Aracı tablo için ≥2 LINQ, radio/checkbox ile, sonuç label'a | `FormSiparis` — 2 RadioButton + `btn_sorgula` → `lbl_sonuc` |
| 8 | Her sınıf için UML | Bu dökümanın 5. bölümü |

**İlişki açıklaması (Madde 4):** "Boşta tablo" yoktur çünkü aracı tablo `CustomerProduct`
hem `Customer`'a hem `Product`'a foreign key ile bağlıdır:
- `Customer (1) ──< CustomerProduct (n)` → one-to-many
- `Product  (1) ──< CustomerProduct (n)` → one-to-many
- `CustomerProduct (n) >── (1) Customer` ve `(1) Product` → many-to-one

---

## 4. İki LINQ Sorgusu (Madde 7)

`FormSiparis.btn_sorgula_Click` içinde, seçili RadioButton'a göre:

**LINQ 1 — Müşteri bazında toplam harcama** (3 tablo join + group by + sum):
```csharp
from cp in db.CustomerProducts
join c in db.Customers on cp.Customer_Id equals c.Customer_Id
join p in db.Products  on cp.Product_Id  equals p.Product_Id
group new { cp, p } by c.Customer_Name + " " + c.Customer_Surname into g
select new { Musteri = g.Key, ToplamHarcama = g.Sum(x => x.cp.Quantity * x.p.Product_Price) }
```

**LINQ 2 — Ürün bazında toplam satış adedi** (join + group by + sum):
```csharp
from cp in db.CustomerProducts
join p in db.Products on cp.Product_Id equals p.Product_Id
group cp by p.Product_Name into g
select new { Urun = g.Key, ToplamAdet = g.Sum(x => x.Quantity) }
```

Sonuçlar `lbl_sonuc` adlı Label'a yazdırılır.

---

## 5. UML Diyagramları (Madde 8)

> Aşağıdaki diyagramlar **Mermaid** formatındadır (GitHub/VS Code'da otomatik çizilir).
> Altında ayrıca **PlantUML** kaynak kodu var — videodaki gibi bir editöre (plantuml.com,
> draw.io) yapıştırıp görsel üretebilirsiniz.

### 5.1 Sınıf Diyagramı (Mermaid)

```mermaid
classDiagram
    class Customer {
        +int Customer_Id «Key»
        +string Customer_Name
        +string Customer_Surname
        +string Customer_Email
        +string Customer_Telephone
        +ICollection~CustomerProduct~ CustomerProducts
    }
    class Product {
        +int Product_Id «Key»
        +string Product_Name
        +decimal Product_Price
        +int Product_Stock
        +ICollection~CustomerProduct~ CustomerProducts
    }
    class CustomerProduct {
        +int CustomerProduct_Id «Key»
        +int Customer_Id «FK»
        +int Product_Id «FK»
        +int Quantity
        +DateTime OrderDate
        +Customer Customer
        +Product Product
    }
    class CustomerDbContext {
        +DbSet~Customer~ Customers
        +DbSet~Product~ Products
        +DbSet~CustomerProduct~ CustomerProducts
    }
    Customer "1" --> "*" CustomerProduct : siparişleri
    Product  "1" --> "*" CustomerProduct : siparişlerde
    CustomerDbContext ..> Customer
    CustomerDbContext ..> Product
    CustomerDbContext ..> CustomerProduct
```

### 5.2 Varlık-İlişki (ER) Diyagramı (Mermaid)

```mermaid
erDiagram
    Table_Customer ||--o{ Table_CustomerProduct : "1-N"
    Table_Product  ||--o{ Table_CustomerProduct : "1-N"
    Table_Customer {
        int Customer_Id PK
        string Customer_Name
        string Customer_Surname
        string Customer_Email
        string Customer_Telephone
    }
    Table_Product {
        int Product_Id PK
        string Product_Name
        decimal Product_Price
        int Product_Stock
    }
    Table_CustomerProduct {
        int CustomerProduct_Id PK
        int Customer_Id FK
        int Product_Id FK
        int Quantity
        datetime OrderDate
    }
```

### 5.3 PlantUML Kaynağı (görsel üretmek için)

```plantuml
@startuml
class Customer {
  +int Customer_Id <<Key>>
  +string Customer_Name
  +string Customer_Surname
  +string Customer_Email
  +string Customer_Telephone
}
class Product {
  +int Product_Id <<Key>>
  +string Product_Name
  +decimal Product_Price
  +int Product_Stock
}
class CustomerProduct {
  +int CustomerProduct_Id <<Key>>
  +int Customer_Id <<FK>>
  +int Product_Id <<FK>>
  +int Quantity
  +DateTime OrderDate
}
class CustomerDbContext {
  +DbSet<Customer> Customers
  +DbSet<Product> Products
  +DbSet<CustomerProduct> CustomerProducts
}
Customer "1" --> "*" CustomerProduct
Product  "1" --> "*" CustomerProduct
CustomerDbContext ..> Customer
CustomerDbContext ..> Product
CustomerDbContext ..> CustomerProduct
@enduml
```

---

## 6. Doğrulama Sonuçları (bu makinede test edildi)

- **Derleme:** `dotnet build` → 0 Uyarı, 0 Hata.
- **Veritabanı:** EF Code First `Otomasyon_Ybs2b` veritabanını otomatik oluşturdu.
- **Oluşan tablolar:** `Table_Customer`, `Table_Product`, `Table_CustomerProduct`, `__MigrationHistory`.
- **Foreign Key'ler (SQL'de doğrulandı):**
  - `FK ... Table_CustomerProduct → Table_Customer (Customer_Id)`
  - `FK ... Table_CustomerProduct → Table_Product  (Product_Id)`
- **LINQ testi:** 3 adet × 350 TL ürün → "Toplam Harcama = 1050,00 TL" doğru hesaplandı.

---

## 7. Önemli Notlar

- **Bağlantı dizesi adı = DbContext sınıf adı** kuralı kritiktir. `name="CustomerDbContext"`
  olduğu için sınıf da `CustomerDbContext` adıyla yazıldı; aksi halde EF bağlantıyı bulamaz.
- Aracı tabloda **güncelleme (update) yoktur** — puanlama maddesi 6 gereği yalnızca
  Ekle/Listele/Sil işlemleri vardır.
- Müşteri formunda 4 zorunlu butona ek olarak "Siparişler (Çoklu Tablo + LINQ)" butonu
  ikinci formu açar; gereken 4 CRUD butonu aynen yerindedir.
```
