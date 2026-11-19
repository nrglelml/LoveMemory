# Anı Haritası — Uygulama Planı

Aşamalar sırayla uygulanır. Her aşama sonunda `dotnet build` hatasız geçmeli, git commit atılmalı ve kullanıcıya test talimatı verilmelidir.

## 0. İskelet & Altyapı
- NuGet paketleri: `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`, `Microsoft.EntityFrameworkCore.Design` (8.0.34), `Microsoft.Extensions.Identity.Core` (8.0.34, sadece `PasswordHasher<T>` için).
- `git init`, `.gitignore` (`App_Data/uploads/`, `bin/`, `obj/`, `.vs/`).
- Tasarım dili temeli: CSS değişkenleri (pudra pembe, krem, şarap kırmızısı), Google Fonts (Dancing Script + Nunito), sadeleştirilmiş layout (Türkçe metinler, gereksiz şablon sayfaları kaldırıldı).

## 1. Veri Modeli & EF Core
- `Place, Photo, Song, Letter, SpecialDate, Settings` entity'leri + `AppDbContext`.
- LocalDB connection string (`appsettings.json`), ilk migration, `dotnet ef database update`.
- `dotnet user-secrets` ile admin kullanıcı adı/şifre/PIN okunur; uygulama açılışında hash'lenip `Settings` tablosuna seed edilir.

## 2. Kimlik Doğrulama (Cookie, 2 rol)
- `Guest`: `/giris` — 4 haneli PIN tuş takımı, sunucu tarafı PIN kontrolü (hash karşılaştırma), IP başına rate limit (5 yanlış deneme → 5 dk bekletme).
- `Admin`: `/admin/giris` — kullanıcı adı/şifre.
- Cookie authentication şeması + rol bazlı `[Authorize]` kuralları (`/admin` sadece Admin, `/anilar` Guest veya Admin).

## 3. Herkese Açık Ana Sayfa `/`
- Romantik karşılama, `IsPublic` fotoğraflardan galeri/slayt, "birlikte geçen gün" sayacı, "Anılarımıza gir 💌" butonu.

## 4. Admin Paneli `/admin`
- Yerler: listeleme/ekleme/düzenleme/silme, harita ile enlem-boylam seçimi, Nominatim arama kutusu.
- Fotoğraflar: çoklu yükleme, yere bağlama, açıklama, "ana sayfada göster", sıralama.
- Şarkılar: yükleme, sıralama, silme.
- Mektuplar: yazma/düzenleme, açılış tarihi, opsiyonel SpecialDate bağlantısı, admin önizlemesi.
- Özel günler: CRUD.
- Ayarlar: PIN/şifre/site başlığı/isimler/ilişki başlangıç tarihi değiştirme.
- Dosya yükleme kontrolleri: uzantı/boyut sınırı, GUID adlandırma, `App_Data/uploads/` dışına asla yazmama.
- *(Bu aşama, iç kısmı test etmek için gerçek veri girebilmek amacıyla erken alındı.)*

## 5. İç Kısım `/anilar` — Tek Sayfa İskeleti
- Sekmeli yapı (Harita / Sayaçlar / Mektuplar / Galeri), sabit müzik çalar alanı (placeholder), `fetch` ile JSON endpoint iskeleti. Sayfa değişiminde tam yenileme olmaz.

## 6. Harita Sekmesi
- ~~Leaflet + OSM~~ → MapLibre GL + OpenFreeMap (temaya boyanmış vektör harita, 3D binalar). Tam ekran harita, fotoğraflı/emojili iğneler,
  harita üzerinde slayt gösterisi, altında hikâye bölümü, zaman sıralı anı şeridi, tarih sıralı "yolculuk çizgisi" ve "yolculuğu oynat".
- API: `GET /api/places`, `GET /api/places/{id}`.

## 7. Sayaçlar Sekmesi
- `SpecialDate` canlı geri sayım (gün/saat/dk/sn, yıllık tekrar desteği) + "birlikte X gün" sayacı.
- API: `GET /api/special-dates`.

## 8. Mektuplar Sekmesi
- Zarf kartları, kilit mantığı sunucuda (Europe/Istanbul saatine göre); kilitliyse içerik hiç gönderilmez (403), zarf açılma animasyonu.
- API: `GET /api/letters`, `GET /api/letters/{id}`.

## 9. Galeri Sekmesi & Müzik Çalar
- Lightbox galeri; playlist, oynat/duraklat/ileri/geri/ilerleme çubuğu, `sessionStorage` ile devam, dosyalar yetki kontrollü endpoint üzerinden sunulur.

## 10. Cilalama
- Boş durum metinleri, `prefers-reduced-motion` desteği, mobil uyum kontrolü, genel gözden geçirme.

---

**Güvenlik kuralları (CLAUDE.md madde 1-7) her aşamada sorgusuz uygulanır.**
