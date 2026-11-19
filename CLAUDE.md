# Anı Haritası — Proje Rehberi

Bu proje, bir çiftin ortak anılarını saklayan, hediye amaçlı kişisel bir web sitesi.
Kullanıcı (site sahibi) siteyi erkek arkadaşına hediye olarak hazırlıyor. Arayüz **tatlı, romantik ve dikkat çekici** olmalı.
Kullanıcıyla Türkçe konuş. Koddaki isimler (sınıf, metot, değişken) İngilizce, arayüzdeki tüm metinler Türkçe olsun.

## Teknoloji

- ASP.NET Core 8 (mevcut proje; şablonu MVC mi Razor Pages mi, önce kontrol et ve ona uy)
- Entity Framework Core 8 + SQL Server (geliştirmede LocalDB: `NURGUL\\SQLEXPRESS;Database=LoveMemoryDb;Trusted_Connection=True;TrustServerCertificate=True`)
- Harita: **MapLibre GL + OpenFreeMap** (OpenStreetMap verisi, API anahtarı gerekmez, CDN'den yükle). Tema renkleri `wwwroot/js/harita-tema.js` içinde; iç kısım ve admin formu aynı temayı kullanır.
  (Kullanıcı kararıyla Leaflet'ten geçildi. Beğenilmezse alternatif Google Maps — o durumda API anahtarı ve faturalandırma gerekir.)
- Ön yüz: sade HTML/CSS/JS. Gerekiyorsa küçük kütüphaneler (MapLibre GL, htmx) kullanılabilir. React/Angular gibi framework'ler **kullanma**.
- Kimlik doğrulama: Cookie Authentication. ASP.NET Identity kullanma, gereksiz ağır.
- Şifre ve PIN hash'i: `Microsoft.AspNetCore.Identity.PasswordHasher<T>` (sadece hasher sınıfı)

## Kesin kurallar (bunları asla çiğneme)

1. **Müzik sayfa değişince susmamalı.** "İç kısım" (giriş yapıldıktan sonraki alan) **tek bir sayfa** olacak.
   Harita, mektuplar, sayaçlar ve galeri bu sayfada sekme ve modal olarak açılacak. Müzik çalar sayfanın altında sabit durur ve hiçbir gezinti tam sayfa yenilemesine yol açmaz.
   Veriler `fetch` ile JSON endpoint'lerden gelir.
2. **Kilitli mektubun içeriği tarayıcıya asla gönderilmez.** Tarih kontrolü sunucuda, sunucu saatine göre (Europe/Istanbul) yapılır.
   Açılış tarihi gelmemiş bir mektup için API yalnızca `Id`, `Title`, `OpenDate` ve `IsLocked=true` döner. İçerik alanı hiç gönderilmez.
   Mektup detay endpoint'i, tarih gelmediyse `403` döner. JavaScript ile gizleme yapma.
3. **PIN kontrolü sunucuda.** PIN veritabanında hash olarak saklanır, açık hali hiçbir yerde tutulmaz.
   PIN denemelerine sınır koy: IP başına 5 yanlış denemeden sonra 5 dakika bekletme (ASP.NET Core rate limiter ya da basit bir in-memory sayaç).
4. **İki ayrı rol var:**
   - `Guest` (erkek arkadaş): 4 haneli PIN ile girer. İç kısmı sadece görüntüler.
   - `Admin` (site sahibi): kullanıcı adı ve güçlü şifre ile girer, `/admin` altındaki her şeye erişir.
   - `/admin` altındaki tüm sayfa ve endpoint'ler `[Authorize(Roles="Admin")]` ile korunur. Guest cookie'si admin'e erişemez.
5. **Özel fotoğraflar ve şarkılar herkese açık değildir.** Yüklenen dosyalar `wwwroot` dışında (`App_Data/uploads/`) saklanır ve yetki kontrolü yapan bir endpoint üzerinden sunulur.
   İstisna: `IsPublic=true` işaretli fotoğraflar ana sayfadaki herkese açık galeride görünebilir.
6. **Admin bilgileri koda yazılmaz.** İlk admin kullanıcı adı, şifre ve PIN `dotnet user-secrets` ile okunur. Uygulama ilk açılışta bunları hash'leyip `Settings` tablosuna yazar (seed).
   `appsettings.json` içine şifre koyma.
7. Dosya yüklemede uzantı ve boyut kontrolü yap: fotoğraf için jpg/png/webp/gif (≤10 MB), müzik için mp3/m4a/ogg (≤20 MB). Dosya adlarını GUID ile yeniden adlandır.

## Veri modeli

| Entity | Alanlar |
|---|---|
| `Place` | Id, Name, Latitude (double), Longitude (double), VisitDate (DateOnly?), Note (uzun metin), Emoji/Icon (opsiyonel), CreatedAt |
| `Photo` | Id, PlaceId (nullable FK, null ise genel galeri), FilePath, Caption, IsPublic (bool), SortOrder |
| `Song` | Id, Title, Artist, FilePath, SortOrder, Note (opsiyonel: "bu şarkı neden bizim?") |
| `Letter` | Id, Title, Content (uzun metin), OpenDate (DateTime), SpecialDateId (nullable FK), CreatedAt |
| `SpecialDate` | Id, Name (ör. Doğum günü, Yıl dönümü), Date (DateOnly), RepeatsYearly (bool), Emoji |
| `Settings` | Id (tek satır), PinHash, AdminUsername, AdminPasswordHash, SiteTitle, CoupleNames, RelationshipStartDate |

Place silinince Photo'ları da silinir (cascade) ve fiziksel dosyalar temizlenir.

## Sayfa akışı

1. **Ana sayfa `/`** (herkese açık): Romantik bir karşılama, `IsPublic` fotoğraflardan slayt ya da galeri, birlikte geçen gün sayısı ve ortada büyük bir "Anılarımıza gir 💌" butonu.
2. **PIN ekranı `/giris`**: Telefon kilit ekranı gibi 4 haneli tuş takımı, 4 nokta göstergesi.
   Yanlış girişte titreme animasyonu, doğru girişte kalp animasyonuyla iç kısma geçiş. Tuş takımı klavyeden de çalışmalı.
3. **İç kısım `/anilar`** (Guest veya Admin, tek sayfa):
   - **Harita sekmesi:** Harita tam ekran (Snapchat haritası hissi). Her yer, kapak fotoğraflı/emojili yuvarlak bir iğneyle görünür.
     İğneye tıklayınca harita oraya uçar, fotoğraflar haritanın üzerinde (konumun üstünde) hikâye tarzı otomatik bir slayt gösterisi olarak açılır.
     Haritanın altında o anının "hikâyesi" belirir: başlık, tarih, mektup kâğıdında not, polaroid fotoğraflar, önceki/sonraki anı.
     İsteğe bağlı olarak yerler arasında tarih sırasına göre kesikli bir "yolculuk çizgisi" çizilir.
   - **Sayaçlar sekmesi:** Her SpecialDate için canlı geri sayım (gün, saat, dakika, saniye). `RepeatsYearly` ise bir sonraki yıl dönümünü hesaplar.
     Ayrıca "birlikte X gün" sayacı bulunur.
   - **Mektuplar sekmesi:** Zarf kartları. Kilitli olanlarda kilit ikonu ve "X gün sonra açılacak" yazar. Açık olanlara tıklayınca zarf açılma animasyonu oynar ve içerik sunucudan çekilir.
   - **Galeri sekmesi:** Tüm fotoğraflar, lightbox ile açılır.
   - **Müzik çalar (sabit, altta):** Playlist, oynat/duraklat, ileri/geri, ilerleme çubuğu, şarkı adı. Playlist açılıp kapanabilen bir panelde durur.
     Tarayıcı otomatik çalmayı engelleyebileceği için ilk etkileşimde (PIN girişi sonrası) çalmayı başlat. Son çalan şarkı ve pozisyon `sessionStorage`'da tutulur.
4. **Admin paneli `/admin`** (sadece Admin, giriş `/admin/giris`):
   - Yerler: listeleme, ekleme, düzenleme, silme. Ekleme formunda harita bulunur, haritaya tıklayınca enlem ve boylam otomatik dolar. Formda arama kutusu olması güzel olur (Nominatim).
   - Fotoğraflar: çoklu yükleme, yere bağlama, açıklama, "ana sayfada göster" seçeneği, sıralama.
   - Şarkılar: yükleme, sıralama, silme.
   - Mektuplar: yazma ve düzenleme (basit zengin metin veya satır sonlarını koruyan textarea), açılış tarihi seçimi, isteğe bağlı SpecialDate bağlantısı.
     Admin, mektubun nasıl görüneceğini önizleyebilir.
   - Özel günler: CRUD.
   - Ayarlar: PIN değiştirme, admin şifresi değiştirme, site başlığı, isimler, ilişki başlangıç tarihi.
   - Admin paneli işlevsel ve temiz olsun. İç kısım kadar süslü olması gerekmez ama aynı renk paletini kullansın.

## Tasarım dili

- Renkler: pudra pembe, krem, şarap kırmızısı vurgular (CSS değişkenleriyle tanımla, kolayca değiştirilebilsin)
- Yazı tipleri: başlıklar için el yazısı hissi veren bir Google Font (ör. "Dancing Script" veya "Pacifico"), metin için okunaklı bir font (ör. "Nunito" veya "Quicksand")
- Yumuşak gölgeler, yuvarlak köşeler, hafif animasyonlar (uçuşan kalpler, hover'da büyüme). Abartıya kaçma, `prefers-reduced-motion` ayarına saygı göster.
- Mobil uyumlu olmalı. Erkek arkadaş büyük ihtimalle telefondan bakacak.
- Boş durumlar da tatlı olsun (ör. "Henüz mektup yok, ama yakında… 💌").

## Çalışma şekli

- İşleri `PLAN.md` içindeki aşamalara göre sırayla yap. Her aşamanın sonunda `dotnet build` çalıştır, hata kalmasın.
- Migration'ları `dotnet ef migrations add <Ad>` ile oluştur, `dotnet ef database update` ile uygula.
- Her aşama bittiğinde git commit at (açıklayıcı, Türkçe commit mesajı). Git yoksa `git init` ile başlat. `.gitignore` dosyasında `App_Data/uploads/` ve `bin/obj` bulunsun.
- Bir aşamayı bitirince kullanıcıya kısaca ne yaptığını ve tarayıcıda neyi test etmesi gerektiğini söyle, sonra bir sonraki aşamaya geç.
- Emin olmadığın bir tasarım kararında kullanıcıya sor. Güvenlik kurallarını (yukarıdaki 1–7) ise sormadan uygula.
