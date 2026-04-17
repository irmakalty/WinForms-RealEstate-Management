# Emlak-WinForms-CRUD

C# ile geliştirilmiş, Windows Forms tabanlı basit bir emlak (gayrimenkul) yönetim uygulamasıdır.  
Uygulama, SQL Server veritabanı ile bağlantı kurarak konut bilgilerini listeleme ve ekleme işlemlerini gerçekleştirir.

##  Kullanılan Teknolojiler

- C#
- .NET Framework (WinForms)
- SQL Server
- ADO.NET

##  Temel Özellikler

- Veritabanındaki emlak kayıtlarını listeleme
- Yeni konut ekleme
- Semt, fiyat, metrekare ve oda sayısı bilgilerini kaydetme
- DataGridView ile verileri görüntüleme

##  Veritabanı Bilgisi

Uygulama aşağıdaki SQL Server bağlantısını kullanır:

```csharp
Server=.\SQLEXPRESS;Database=EMLAK_BD;Trusted_Connection=True;
```

### Örnek Tablo Yapısı:

```sql
CREATE TABLE Emlak (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Semt NVARCHAR(50),
    Fiyat DECIMAL(18,2),
    Metrekare INT,
    OdaSayisi NVARCHAR(10)
);
```

##  Kurulum

```bash
1. Repoyu klonlayın:
   git clone https://github.com/github_irmakalty/Emlak-WinForms-CRUD.git

2. SQL Server'da EMLAK_BD adında bir veritabanı oluşturun

3. Yukarıdaki tabloyu oluşturun

4. Visual Studio ile projeyi açın

5. Projeyi çalıştırın (F5)
```

##  Kullanım

1. Uygulama açıldığında mevcut emlak kayıtları listelenir.
2. Form üzerindeki alanlara:
   - Semt
   - Fiyat
   - Metrekare
   - Oda Sayısı
   bilgilerini girin.
3. "Ekle" butonuna tıklayarak yeni kayıt oluşturun.
4. Liste otomatik olarak güncellenir.

##  Notlar

- Fiyat ve metrekare alanlarına sayısal veri girilmelidir.
- SQL Server Express kurulu olmalıdır.
- Bağlantı string'i ihtiyaca göre güncellenebilir.

## Geliştirici

- **Irmak Altay**  
  Yazılım Mühendisliği Öğrencisi  
  GitHub: https://github.com/github_irmakalty
