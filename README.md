# 💌 Anı Haritası (LoveMemory)

Bir çiftin ortak anılarını saklayan, **hediye amaçlı** kişisel bir web sitesi.
Gidilen yerler romantik bir haritada iğnelerle görünür; fotoğraflar, mektuplar, özel gün sayaçları ve ortak şarkılar tek bir sayfada, müzik hiç susmadan gezilebilir.

> 🤖 **Bu proje [Claude Code](https://claude.com/claude-code) ile geliştirildi.** Ayrıntılar için [Claude ile nasıl yapıldı?](#-claude-ile-nasıl-yapıldı) bölümüne bakın.

---

## ✨ Özellikler

### Herkese açık
- **Ana sayfa (`/`)** — Romantik karşılama, birlikte geçen gün sayısı ve "Anılarımıza gir 💌" butonu.
- **PIN ekranı (`/giris`)** — Telefon kilit ekranı gibi 4 haneli tuş takımı. Yanlışta titreme, doğruda kalp animasyonu. Klavyeden de çalışır.

### İç kısım (`/anilar`) — tek sayfa
Tüm gezinti sekme ve modallarla yapılır, tam sayfa yenilemesi olmaz; böylece müzik sayfa değişince susmaz.

- 🗺️ **Harita** — MapLibre GL + OpenFreeMap ile temaya boyanmış tam ekran harita. Her anı kapak fotoğraflı / emojili yuvarlak bir iğne.
  İğneye tıklayınca harita oraya uçar, fotoğraflar hikâye tarzı slayt olarak açılır; altında mektup kâğıdında not, polaroid fotoğraflar ve önceki/sonraki anı.
  Tarih sırasına göre kesikli bir "yolculuk çizgisi" ve "yolculuğu oynat" özelliği.
- ⏳ **Sayaçlar** — Doğum günü, yıl dönümü gibi özel günler için canlı geri sayım (yıllık tekrar desteğiyle) ve "birlikte X gün" sayacı.
- 💌 **Mektuplar** — Zarf kartları. Açılış tarihi gelmemiş mektuplar kilitli görünür ("X gün sonra açılacak"); açık olanlar zarf açılma animasyonuyla okunur.
- 🖼️ **Galeri** — Tüm fotoğraflar, lightbox ile.
- 🎵 **Müzik çalar** — Altta sabit; playlist, oynat/duraklat, ileri/geri, ilerleme çubuğu. Son şarkı ve pozisyon `sessionStorage`'da tutulur.

### Admin paneli (`/admin`)
- **Yerler:** Haritaya tıklayarak ya da Nominatim aramasıyla konum seçme, emoji, not, ziyaret tarihi.
- **Fotoğraflar:** Çoklu yükleme, yere bağlama, açıklama, sıralama.
- **Şarkılar:** Yükleme, sıralama, "bu şarkı neden bizim?" notu.
- **Mektuplar:** Yazma/düzenleme, açılış tarihi, özel güne bağlama, önizleme.
- **Özel günler** ve **Ayarlar** (PIN, admin şifresi, site başlığı, isimler, ilişki başlangıç tarihi).

---

## 🔐 Güvenlik

Kişisel ve özel bir site olduğu için güvenlik kuralları baştan tasarıma dahil edildi:

| Konu | Uygulama |
|---|---|
| Roller | `Guest` (4 haneli PIN, sadece görüntüleme) ve `Admin` (kullanıcı adı + şifre). `/admin` altı `[Authorize(Roles="Admin")]` ile korunur. |
| PIN | Sunucuda kontrol edilir, veritabanında yalnızca hash'i durur. IP başına 5 yanlış denemeden sonra 5 dakika bekletme. |
| Kilitli mektuplar | Tarih kontrolü sunucuda, **Europe/Istanbul** saatine göre yapılır. Kilitli mektubun içeriği tarayıcıya hiç gönderilmez; detay endpoint'i `403` döner. |
| Dosyalar | Fotoğraf ve şarkılar `wwwroot` dışında (`App_Data/uploads/`) saklanır, yetki kontrolü yapan `/medya/...` endpoint'i üzerinden sunulur. |
| Yükleme kontrolü | Fotoğraf: jpg/png/webp/gif ≤ 10 MB · Müzik: mp3/m4a/ogg ≤ 20 MB · Dosya adları GUID ile yeniden adlandırılır. |
| Gizli bilgiler | Admin bilgileri koda veya `appsettings.json`'a yazılmaz; `dotnet user-secrets` ile okunup ilk açılışta hash'lenerek veritabanına yazılır. |
| Hash | `Microsoft.AspNetCore.Identity.PasswordHasher<T>` (ASP.NET Identity'nin tamamı kullanılmadı). |

---

## 🛠️ Teknolojiler

- **ASP.NET Core 8 MVC**
- **Entity Framework Core 8** + SQL Server
- **Cookie Authentication** (iki rol)
- **MapLibre GL + OpenFreeMap** (OpenStreetMap verisi, API anahtarı gerekmez)
- Sade **HTML / CSS / JavaScript** — framework yok, veriler `fetch` ile JSON endpoint'lerden gelir
- Yazı tipleri: *Dancing Script* (başlıklar) + *Nunito* (metin)
- Tasarım: pudra pembe, krem ve şarap kırmızısı; CSS değişkenleriyle kolayca değiştirilebilir. Mobil uyumlu, `prefers-reduced-motion` desteği var.

---

## 🚀 Kurulum

### Gereksinimler
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (Express veya LocalDB yeterli)
- EF Core CLI: `dotnet tool install --global dotnet-ef`

### Adımlar

```bash
git clone https://github.com/nrglelml/LoveMemory.git
cd LoveMemory
```

1. **Bağlantı dizesini ayarlayın.** `appsettings.json` içindeki `ConnectionStrings:DefaultConnection` değerini kendi SQL Server'ınıza göre değiştirin (ya da user-secrets ile verin; `appsettings.Example.json` boş bir şablondur):

   ```bash
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.\\SQLEXPRESS;Database=LoveMemoryDb;Trusted_Connection=True;TrustServerCertificate=True"
   ```

2. **İlk admin bilgilerini user-secrets ile girin** (koda asla yazılmaz):

   ```bash
   dotnet user-secrets set "AdminSeed:Username" "admin"
   dotnet user-secrets set "AdminSeed:Password" "GüçlüBirŞifre!"
   dotnet user-secrets set "AdminSeed:Pin" "1234"

   # İsteğe bağlı
   dotnet user-secrets set "AdminSeed:SiteTitle" "Anı Haritası"
   dotnet user-secrets set "AdminSeed:CoupleNames" "A & B"
   dotnet user-secrets set "AdminSeed:RelationshipStartDate" "2024-02-14"
   ```

3. **Veritabanını oluşturun ve çalıştırın:**

   ```bash
   dotnet ef database update
   dotnet run
   ```

4. Tarayıcıda `/admin/giris` adresinden admin olarak girip yerleri, fotoğrafları, şarkıları ve mektupları ekleyin. Sevdiğiniz kişi ise `/giris` sayfasından PIN ile içeri girer. 💕

---

## 📁 Proje yapısı

```
Controllers/        Sayfa controller'ları (Home, Auth, Memories, Media)
  Admin/            Admin paneli CRUD controller'ları
  Api/              İç kısmın kullandığı JSON endpoint'leri (/api/places, /api/letters, ...)
Data/               AppDbContext ve ilk açılış seed'i
Models/             Entity'ler ve view model'ler
Services/           Dosya yükleme, İstanbul saati, PIN deneme sınırlayıcı
Views/              Razor görünümleri
wwwroot/css, js/    Sekmelere ayrılmış stil ve script dosyaları
App_Data/uploads/   Yüklenen özel dosyalar (git'e girmez)
```

Veri modeli: `Place`, `Photo`, `Song`, `Letter`, `SpecialDate`, `Settings`.

---

## 🤖 Claude ile nasıl yapıldı?

Bu proje, Anthropic'in yapay zekâ destekli kodlama asistanı **[Claude Code](https://claude.com/claude-code)** ile birlikte geliştirildi.

- **Fikir, tasarım kararları ve yön bana ait:** Ne istediğimi, nasıl hissettirmesi gerektiğini ve kuralları [`CLAUDE.md`](CLAUDE.md) dosyasında tanımladım — renk paleti, sayfa akışı, veri modeli ve özellikle uyulması gereken güvenlik kuralları.
- **Plan aşama aşama ilerledi:** [`PLAN.md`](PLAN.md) dosyasındaki 10 aşama (iskelet → veri modeli → kimlik doğrulama → admin paneli → harita → sayaçlar → mektuplar → galeri & müzik → cilalama) sırayla uygulandı. Her aşamanın sonunda `dotnet build` çalıştırıldı, tarayıcıda test edildi ve Türkçe bir commit atıldı.
- **Kodu Claude yazdı, ben yönlendirdim ve test ettim:** Claude kodun büyük kısmını yazdı; ben her adımı tarayıcıda deneyip geri bildirim verdim, beğenmediğim yerleri değiştirttim (ör. haritanın Leaflet'ten MapLibre GL'e taşınması, ana sayfanın sadeleştirilmesi).
- **Commit geçmişi açık:** Claude'un katkıda bulunduğu commit'lerde `Co-Authored-By: Claude` satırı yer alır.

Yapay zekâyı bir "ortak geliştirici" olarak kullanmak, kişisel ve duygusal bir hediyeyi kısa sürede ama özenle hayata geçirmemi sağladı. 💕

---

<p align="center">Sevgiyle yapıldı 💌</p>
