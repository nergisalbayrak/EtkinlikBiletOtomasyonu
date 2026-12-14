# Etkinlik & Bilet Rezervasyon Otomasyonu

Modern masaüstü arayüzü, canlı koltuk haritası, QR kodlu dijital bilet kartı ve Excel/PDF raporlama özelliklerine sahip **C# WinForms + DevExpress + PostgreSQL** tabanlı etkinlik ve bilet rezervasyon otomasyonu.

---

## Kullanılan Teknolojiler

- **Platform & Dil:** .NET 9 (`net9.0-windows`), C# WinForms
- **Arayüz Bileşenleri:** DevExpress WinForms (`26.1.7`) — `XtraForm`, `XtraUserControl`, `GridControl`, `AccordionControl`, `XtraPrinting`
- **ORM & Veritabanı:** Entity Framework Core `9.0.2`, Npgsql PostgreSQL Provider (`9.0.2`), PostgreSQL
- **QR Kod Üretimi:** `QRCoder` (`1.9.0`)

---

## Klasör Yapısı

```text
etkinlik_rezervasyon_otomasyonu/
├── README.md
└── EtkinlikBiletOtomasyonu/
    ├── Entities/                  # Veritabanı varlık sınıfları (User, Event, Category, Venue, Ticket)
    ├── DataAccess/                # AppDbContext, Repository, DbInitializer ve UserSession
    ├── Business/                  # İş kuralları ve bilet/rezervasyon servis katmanı
    ├── UI/                        # Ana formlar (LoginForm, RegisterForm, MainDashboardForm)
    │   ├── Controls/              # Modüler ekranlar (EventBookingControl, MyTicketsControl, AdminDashboardControl, SoldTicketsControl, EventAddForm, TicketDetailForm)
    │   └── Dialogs/               # Özel diyaloglar (ModernMessageDialog)
    └── Program.cs                 # Uygulama giriş noktası ve veritabanı başlangıç verisi
```

---

## PostgreSQL Kurulumu (Docker)

Uygulama varsayılan olarak `127.0.0.1:5433` portu üzerinden `etkinlik_bilet_db` veritabanına bağlanır. Docker ile hızlıca başlatmak için:

```bash
docker run -d \
  --name etkinlik-postgres \
  -e POSTGRES_USER=postgres \
  -e POSTGRES_PASSWORD=postgres \
  -e POSTGRES_DB=etkinlik_bilet_db \
  -p 5433:5432 \
  postgres:16
```

Uygulama ilk çalıştırıldığında `DbInitializer.Initialize` aracılığıyla tabloları ve örnek verileri otomatik olarak oluşturur.

---

## Özellikler

### Yönetici (Admin) Özellikleri
- **Yönetici Özeti (Dashboard):** Toplam etkinlik, satılan bilet, aktif rezervasyon ve toplam hasılat KPI kartları.
- **Etkinlik Yönetimi:** Yeni etkinlik ekleme (`EventAddForm`) ve seçili etkinliği silme.
- **Tüm Satılan Biletler:** Müşteri bazlı bilet/rezervasyon listesi, alt toplam satırında toplam bilet adedi ve toplam hasılat özeti.
- **Dışa Aktarma:** Etkinlik ve bilet tablolarını tek tıkla **Excel (`.xlsx`)** ve **PDF (`.pdf`)** olarak dışa aktarma.

### Müşteri (Customer) Özellikleri
- **Etkinlikler & Bilet Al:** Kategoriye göre filtreleme (Tümü, Konser, Tiyatro, Sinema) ve arama.
- **Canlı Koltuk Haritası (`SeatSelectionForm`):** Salon düzenine göre koridorlu ve sıra numaralı koltuk haritası (Boş: Yeşil, Satıldı/Dolu: Kırmızı, Rezerve: Turuncu).
- **Koltuk İşlem Penceresi (`SeatActionDialog`):** Boş koltuk seçildiğinde **Satın Al**, **Rezerve Et** veya **İptal Et** seçenekleri.
- **Biletlerim ve Rezervasyonlarım:** Yalnızca aktif kullanıcıya ait biletlerin görüntülenmesi, rezervasyonu satın almaya çevirme, bilet iptali (koltuğu haritada tekrar boşa çıkarır).
- **Dijital QR Bilet Kartı (`TicketDetailForm`):** Kutucuklu modern bilet kartı, QR kod görüntüleme ve **Bileti PDF İndir** özelliği.

---

## Demo Giriş Bilgileri

| Rol | E-posta | Şifre |
| :--- | :--- | :--- |
| **Yönetici (Admin)** | `admin@etkinlik.com` | `123456` |
| **Test Müşteri** | `musteri@etkinlik.com` | `123456` |
| **Diğer Örnek Müşteriler** | `ahmet@ornek.com`, `zeynep@ornek.com`, `can@ornek.com` | `123456` |

---

## Çalıştırma

```bash
dotnet build EtkinlikBiletOtomasyonu/EtkinlikBiletOtomasyonu.csproj
dotnet run --project EtkinlikBiletOtomasyonu/EtkinlikBiletOtomasyonu.csproj
```
