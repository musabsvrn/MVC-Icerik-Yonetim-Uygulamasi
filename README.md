# MvcProjeKampi - C# ASP.NET MVC 5 N-Katmanlı Mimari Projesi

Bu proje, ASP.NET MVC 5 teknolojisi kullanılarak N-Katmanlı Mimari (N-Tier Architecture) yaklaşımıyla geliştirilmiş, yazar-başlık-içerik (sözlük/forum benzeri) mantığına dayanan dinamik bir web uygulamasıdır. Popüler eğitimci Murat Yücedağ'ın MVC Proje Kampı serisinden esinlenilmiş veya o kapsamda oluşturulmuştur.

## 🏗 Mimari Yapı (N-Katmanlı Mimari)

Proje, Sürdürülebilirlik (Maintainability), Yeniden Kullanılabilirlik (Reusability) ve Test Edilebilirlik (Testability) ilkelerine uygun olarak birbirine bağımlılığı en aza indirgeyecek (Loose Coupling) şekilde katmanlara ayrılmıştır:

1. **EntityLayer (Varlık Katmanı):**
   - Veritabanındaki tabloların C# class'ları (nesneleri) olarak modellendiği katmandır.
   - Projedeki temel varlıklar: `About`, `Category`, `Contact`, `Content`, `Heading`, `Writer`.
   - Diğer katmanlar verileri bu nesneler üzerinden taşır.

2. **DataAccessLayer (Veri Erişim Katmanı):**
   - Veritabanı (CRUD - Create, Read, Update, Delete) işlemlerinin gerçekleştirildiği katmandır.
   - **Entity Framework (Code First)** yaklaşımı kullanılmıştır.
   - `Context.cs` sınıfı aracılığıyla veritabanı bağlantısı ve DbSet tanımlamaları yapılmıştır.
   - Repository Design Pattern (Generic Repository) gibi desenlerin uygulandığı yerdir.

3. **BusinessLayer (İş Katmanı):**
   - Projenin asıl iş mantığının (Business Logic) yazıldığı katmandır.
   - Veri Erişim katmanından (DataAccessLayer) gelen veya o katmana giden verilerin doğrulanması (Validation), çeşitli kurallardan geçirilmesi bu katmanda sağlanır.
   - `ValidationRules` (Örn: FluentValidation) gibi yapılar bu katman içerisinde yer almaktadır.
   - Arayüzler (Abstract) ve somut sınıflar (Concrete) kullanılarak bağımlılıklar soyutlanmıştır.

4. **MvcProjeKampi (Sunum/UI Katmanı):**
   - Kullanıcının doğrudan etkileşime girdiği web arayüzüdür. ASP.NET MVC mimarisi kullanılarak geliştirilmiştir.
   - **Controllers:** (Örn: `AdminCategoryController`, `WriterController`, `HeadingController` vs.) Kullanıcı isteklerini yakalar, BusinessLayer'a iletir ve dönen veriyi Views'a aktarır.
   - **Views:** Kullanıcıya gösterilen HTML/CSS/JS arayüz sayfalarıdır. AdminLTE (v3.0.4) gibi popüler bir tema entegre edilmiştir.

## 🚀 Projedeki Temel Modüller / Özellikler

*   **Kategori Yönetimi (`CategoryController`, `AdminCategoryController`):** Sisteme kategorilerin eklenip, düzenlenmesi ve listelenmesi.
*   **Başlık ve İçerik Yönetimi (`HeadingController`, `ContentController`):** Yazarların sözlük/forum mantığında başlıklar (Heading) açabilmesi ve bu başlıklara içerik/entry (Content) girebilmesi.
*   **Yazar Yönetimi (`WriterController`):** Sisteme içerik üretecek yazarların kayıt ve yönetim işlemleri.
*   **İletişim ve Hakkımızda (`Contact`, `About`):** Site iletişim formları ve hakkında yazılarının yönetimi.
*   **İstatistikler (`StatisticsController`):** Admin panelinde sistemle alakalı istatistiksel verilerin listelenmesi.

## 🛠 Kullanılan Teknolojiler ve Araçlar

*   C# & ASP.NET MVC 5
*   Entity Framework 6 (Code First)
*   LINQ (Language Integrated Query)
*   MSSQL (Microsoft SQL Server)
*   AdminLTE (Admin Panel Teması)
*   Katmanlı Mimari (N-Tier Architecture)
*   Repository Design Pattern
*   SOLID Prensipleri

## ⚙ Kurulum ve Çalıştırma

1. Projeyi Visual Studio (veya uygun IDE) ile açın (`MvcProjeKampi.sln`).
2. `DataAccessLayer` içerisindeki `App.config` ve `MvcProjeKampi` katmanındaki `Web.config` dosyalarındaki **Connection String** (Veritabanı bağlantı dizesi) ayarlarını kendi lokal SQL Server'ınıza (veya kullanacağınız sunucuya) göre güncelleyin.
3. Package Manager Console (PMC) üzerinden Default Project olarak `DataAccessLayer`'ı seçin.
4. Sırasıyla `Enable-Migrations`, `Add-Migration <isim>` ve `Update-Database` komutlarını çalıştırarak Code First yaklaşımıyla veritabanının oluşmasını sağlayın.
5. `MvcProjeKampi` projesini başlangıç projesi (Startup Project) olarak ayarlayıp çalıştırın.


