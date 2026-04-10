# IT Envanter ve Zimmet Takip Web Sitesi (ASP.NET MVC 5 - OOP)

Bu proje iskeleti, **Visual Studio 2017 (Türkçe)** ile geliştirilecek bir IT envanter web uygulaması için hazırlandı.

## Amaç

Aşağıdaki bilgileri tek bir sistemden takip etmek:
- Personel bilgileri
- Personele verilen el terminali seri numarası
- Uzak masaüstü bilgileri (kullanıcı adı / şifre)
- E-posta bilgileri
- Giriş-çıkış kartı seri numaraları
- Zimmetli bilgisayar ve diğer teknolojik ürünler
- Stok miktarı ve hareketleri (teslim, iade, arıza, hurda)

## Önerilen Teknoloji (VS 2017 ile uyumlu)

- ASP.NET MVC 5 (.NET Framework 4.7.2)
- Entity Framework 6 (Code First)
- SQL Server
- Katmanlı mimari (Domain / Services / Web)

## Ekranlar (Minimum)

1. **Dashboard**
   - Toplam ürün, stokta kalan, aktif zimmet, iade bekleyen
2. **Personel Yönetimi**
   - Ekle, güncelle, pasifleştir
3. **Envanter Yönetimi**
   - Ürün tipi, marka-model, seri no, durum
4. **Zimmet İşlemleri**
   - Teslim et, iade al, geçmiş hareketleri görüntüle
5. **Erişim Bilgileri**
   - Uzak masaüstü ve e-posta bilgilerinin güvenli saklanması
6. **Kart Takibi**
   - Kart seri no, aktif/pasif durumu

## Rol ve Yetkilendirme

- **Admin**: Tüm kayıtlar, kullanıcı yönetimi, raporlar
- **IT Operasyon**: Envanter, zimmet, kart işlemleri
- **Sadece Görüntüleme**: Raporları okuyabilir

## Proje Yapısı (Öneri)

```
/src
  /Domain
    Personel.cs
    EnvanterVarlik.cs
    ZimmetKaydi.cs
    ErisimBilgisi.cs
    GirisCikisKarti.cs
  /Services
    IEnvanterServisi.cs
    EnvanterServisi.cs
/docs
  veritabani.sql
```

## Güvenlik Notları

- Şifreleri **düz metin** saklamayın.
- Uygulama seviyesinde şifreleme kullanın (ör. DPAPI veya kurumsal anahtar yönetimi).
- Kritik işlemler için işlem logu (audit trail) tutun.

## Sonraki Adım

Bu repodaki model ve servis sınıflarını Visual Studio'da oluşturacağın MVC projesine ekleyip,
Controller + View katmanını bu çekirdek iş kuralları üzerine inşa edebilirsin.
