# 🎓 C# ve SQL Tabanlı Öğrenci Yönetim Sistemi (E-Okul Simülasyonu)

Bu proje; öğrenci, öğretmen ve idari personelin akademik ve idari süreçleri dijital ortamda yönetebilmesi için geliştirilmiş ilişkisel bir masaüstü otomasyon sistemidir. Projede veri tutarlılığı, performans ve güvenli veri akışı için gelişmiş veritabanı mimarileri kullanılmıştır.

---

## 🚀 Projenin Amacı ve Temel Özellikleri

E-Okul sisteminin temel işlevlerini simüle eden bu yazılım, farklı kullanıcı rolleri için şu modülleri içerir:
* **İdari Personel Modülü:** Yeni öğrenci/öğretmen kaydı, ders tanımlama ve sınıf atama süreçlerinin yönetimi.
* **Öğretmen Modülü:** Sorumlu olunan derslere ait not girişi (Vize/Final), devamsızlık takibi ve karne süreçlerinin yönetilmesi.
* **Öğrenci Modülü:** Anlık not görüntüleme, devamsızlık durumu ve dönemlik ders kayıt ekranı.

---

## 🛠️ Kullanılan Teknolojiler ve Mimari

* **Programlama Dili:** C# (.NET)
* **Veritabanı:** MS SQL Server
* **Veri Erişim Teknolojisi:** ADO.NET / Entity Framework
* **Arayüz Tipi:** Windows Forms Application

### ⚙️ Uygulanan Veritabanı ve Mimari Teknikler

Projenin sadece arayüzden ibaret olmadığını göstermek ve arka planda veri tutarlılığını sağlamak adına MS SQL Server üzerinde şu yapılar kurgulanmıştır:

1. **İlişkisel Veritabanı Tasarımı:** Öğrenciler, Öğretmenler, Dersler ve Notlar tabloları mantıksal olarak birbirine bağlanmış, veri tekrarı (redundancy) önlenmiştir.
2. **Stored Procedure (Saklı Yordamlar):** Not hesaplama ve kayıt güncelleme gibi sık tekrarlanan ve performans gerektiren işlemler SQL Server tarafında saklı yordamlarla (Stored Procedure) çözülerek ağ trafiği azaltılmış ve güvenlik artırılmıştır.
3. **Trigger (Tetikleyiciler):** Bir öğrenci silindiğinde veya devamsızlık sınırı aşıldığında sistemin otomatik olarak tetiklenmesi ve ilişkili verileri (örneğin not geçmişini) güvenli bir şekilde güncellemesi sağlanarak veri bütünlüğü (Data Integrity) korunmuştur.

---

