# sinema-otomasyonu
Bu görev, sinema otomasyonu projesine ait temel yapıların oluşturulmasını içerir.
# Sinema Otomasyon (C# WinForms + SQL Server)

Bu proje, bir sinema işletmesinin temel işlemlerini yönetmek için geliştirilmiş **C# Windows Forms** ve **SQL Server** tabanlı bir otomasyon uygulamasıdır.

Uygulama üzerinden:

- Yetkili giriş yapabilir,
- Yönetmen ve oyuncu kaydı tutabilir,
- Salon tanımlayabilir ve salon ataması yapabilir,
- Filmleri kayıt altına alabilir ve listeleyebilir,
- Seanslar için bilet oluşturup bilet sorgulama yapabilir.

---

## Teknolojiler

- **Dil:** C# (.NET 8, WinForms)
- **Veritabanı:** SQL Server (`.\SQLEXPRESS01` varsayılmıştır)
- **UI:** Windows Forms, tamamen kod tarafında tasarım
- **Veritabanı Erişimi:** `System.Data.SqlClient` üzerinden kendi `DatabaseHelper` sınıfı

---

## Genel Mimari

Proje, her ana işlev için ayrı bir form kullanır:

- `GirisForm`  
  Yetkili giriş ekranı. Kullanıcı adı ve şifre kontrolü yapar.

- `AnaForm`  
  Uygulamanın ana menü ekranı. Sol taraftaki menü ile diğer tüm formlar açılır.

- Yönetmen / Oyuncu:
  - `YonetmenKayitForm` – Yönetmen kayıt ekranı (ad, soyad, doğum tarihi, cinsiyet, biyografi, fotoğraf).
  - `YonetmenListeForm` – Yönetmen listeleme, arama ve silme ekranı.
  - `OyuncuKayitForm` – Oyuncu kayıt ekranı.
  - `OyuncuListeForm` – Oyuncu listeleme, arama ve silme ekranı.

- Salon / Seans:
  - `SalonKayitForm` – Salon tanımlama (salon adı, koltuk sayısı).
  - `SalonAtamaForm` – Filmleri salonlara ve belirli bir tarihe atama (seans oluşturma).

- Film:
  - `FilmKayitForm` – Film kayıt ekranı (film adı, türler, özellikler, vizyon tarihi, yönetmen/oyuncu listesi, afiş).
  - `FilmListeForm` – Filmleri afişleriyle kart görünümünde listeleyen ekran.

- Bilet:
  - `BiletOlusturmaForm` – Koltuk seçerek bilet oluşturma ekranı. Seçilen her koltuk için veritabanına bilet kaydı açılır.
  - `BiletSorgulamaForm` – Bilet numarasına göre bilet sorgular ve detay ekranını açar.
  - `BiletDetayForm` – Biletin görsel detaylarını gösteren ekran (tasarım ağırlıklı).

- Veritabanı Yardımcısı:
  - `DatabaseHelper` – Tüm SQL bağlantı ve CRUD işlemlerinin geçtiği yardımcı sınıf.

---

## Veritabanı Kurulumu

Projede, SQL Server veritabanını oluşturmak için hazır bir script bulunur:

- Dosya: `DatabaseScript.sql`

**Adımlar:**

1. SQL Server Management Studio’yu açın.
2. Sunucuya bağlanın: `.\SQLEXPRESS01`  (gerekirse kendi instance adınıza göre değiştirin).
3. `DatabaseScript.sql` içeriğini yeni bir sorgu penceresine yapıştırın.
4. Scripti çalıştırın.

Oluşan başlıca tablolar:

- `Kullanicilar` – Giriş yapan kullanıcılar (varsayılan: `admin / 1907`)
- `Yonetmenler`
- `Oyuncular`
- `Salonlar`
- `Filmler`
- `Seanslar`
- `Biletler`

---

## Projeyi Çalıştırma

1. Bu projeyi klonlayın veya indirin:
   ```bash
   git clone <repo-linkiniz>
   ```
2. Proje klasörüne gidin:
   ```bash
   cd SinemaOtomasyon
   ```
3. Gerekliyse `DatabaseHelper.cs` içindeki bağlantı metnini kendi SQL Server ayarınıza göre güncelleyin:
   ```csharp
   private static string connectionString = @"Server=.\\SQLEXPRESS01;Database=SinemaDB;Trusted_Connection=True;";
   ```
4. Uygulamayı çalıştırın:
   ```bash
   dotnet run
   ```

---

## Giriş Bilgileri

Script çalıştırıldıktan sonra varsayılan kullanıcı:

- **Kullanıcı Adı:** `admin`
- **Şifre:** `1907`

---

## Temel Kullanım Akışı

1. **Giriş Ekranı**  
   `GirisForm` ile `admin / 1907` girilir, ardından `AnaForm` açılır.

2. **Yönetmen & Oyuncu Kaydı**  
   - Yönetmen ve oyuncular, fotoğraf ile birlikte kayıt edilir.
   - Liste ekranlarında arama, silme ve fotoğraf görüntüleme yapılabilir.

3. **Salon & Seans**  
   - Salonlar, koltuk kapasiteleri ile eklenir.
   - Film + salon + tarih seçilerek seans kaydı yapılır.

4. **Film Kaydı**  
   - Daha önce eklenen yönetmen ve oyuncular, film kayıt ekranında listbox üzerinden seçilir.
   - Film afişi dosya sisteminden seçilerek veritabanına yolu kaydedilir.

5. **Bilet Oluşturma & Sorgulama**  
   - Seans için koltuk seçilerek biletler veritabanına kaydedilir.
   - Bilet numarasına göre sorgulama yapılır ve bilet detayı gösterilir.

---

## Notlar

- Tüm CRUD işlemleri **SQL Server** üzerinde çalışır; in-memory listeler yalnızca UI tarafındaki geçici gösterim içindir.
- Resim/fotoğraf alanları, veritabanına **dosya yolu** olarak kaydedilir. Dosyanın taşınmaması/silinmemesi gerekir.
- Kod yapısı öğrenmek isteyenler için özellikle:
  - `DatabaseHelper.cs`
  - `*KayitForm.cs` dosyaları (INSERT)
  - `*ListeForm.cs` dosyaları (SELECT + DELETE)
  öğretici örnekler içerir.

---

## Lisans

Bu proje eğitim amaçlı hazırlanmıştır. Kendi projelerinizde örnek alabilir, üzerinde değişiklik yapabilirsiniz.
