# Akıllı Staj Yönetim Sistemi

Akıllı Staj Yönetim Sistemi, öğrencilerin staj süreçlerini dijitalleştirmeyi, danışman ve yöneticilerin ise bu süreçleri kolayca takip edip onaylamasını sağlamayı amaçlayan bir web uygulamasıdır. 

## 📌 Projenin Amacı ve Temel Özellikler
Bu sistem sayesinde geleneksel kağıt tabanlı staj defterleri ortadan kaldırılarak süreç daha hızlı, şeffaf ve izlenebilir hale getirilecektir. 

- **Çoklu Rol Yönetimi:** Öğrenci, Danışman ve Yönetici için özel portallar.
- **Günlük Staj Raporu:** Öğrencilerin günlük yaptıkları işleri sisteme girebilmesi.
- **Dosya Yükleme:** Raporlara kanıt niteliğinde PDF veya Word belgesi eklenebilmesi.
- **Onay Sistemi:** Danışmanların girilen raporları inceleyip onaylayabilmesi veya reddedebilmesi.
- **Bildirimler ve Takvim:** Durum güncellemeleri için anlık bildirimler ve staj günlerinin takvim üzerinden takibi.
- **Dashboard Görünümü:** Kullanıcıların tüm süreçleri tek ekrandan görebileceği özet panelleri.

## 🚀 Kurulum (Gün 01)
Projenin ilk gününde temel HTML iskeleti oluşturulmuş ve Git deposu başlatılmıştır. Gün 08 ile birlikte `fetch` kullanıldığı için projeyi doğrudan dosyaya çift tıklayarak değil, bir yerel sunucu üzerinden çalıştırın. Proje klasöründe `py -m http.server 5500` komutunu çalıştırdıktan sonra tarayıcıdan `http://localhost:5500` adresini açabilirsiniz. VS Code Live Server eklentisi de kullanılabilir.

## 🛠️ Gün 02 Güncellemeleri
- Rapor türü seçimi için forma `<select>` elemanı eklendi.
- `required` ve `maxlength` özellikleri ile form doğrulaması (validation) HTML seviyesinde sağlandı.
- Form elemanlarına `label` etiketleri eklenerek web erişilebilirliği (accessibility) artırıldı.
- Öğrencinin geçmiş raporlarını ve onay durumlarını görebileceği `<table>` (Geçmiş Raporlarım) semantik etiketlerle (`<thead>`, `<tbody>`) projeye dahil edildi.

## 🛠️ Gün 03 Güncellemeleri
- Projeye `style.css` dosyası dahil edildi.
- Form ve tablolar okunabilirliği artırmak adına "Card" yapısına taşındı.
- Tekrar eden renk ve boşluk değerleri yönetilebilirlik için CSS değişkenlerine (`:root`) aktarıldı.
- Tablodaki onay durumları (Onaylandı, Beklemede, Reddedildi) için renklendirilmiş UI rozetleri (`badge`) eklendi.
- Sayfanın üst kısmı (Header) `display: flex` ile düzenlenerek modern bir görünüme kavuşturuldu.

## 📱 Gün 04 Güncellemeleri
- "Mobile-First" prensibi ile arayüz mobil cihazlara tam uyumlu hale getirildi.
- CSS Grid ve Media Query'ler (`@media`) kullanılarak ekran 768px'in üzerine çıktığında 2 kolonlu yapıya geçilmesi sağlandı.
- Arayüzün en üstüne projenin özet durumunu gösteren 3 adet KPI kartı eklendi.
- Geçmiş raporlar tablosunun mobilde ekranı bozmasını engellemek amacıyla `overflow-x: auto` entegre edildi.

## 🖥️ Gün 05 - Ekran Bölümleri ve İşleyişi
Projenin öğrenci arayüzü tek sayfalık statik bir Dashboard prototipi olarak tamamlanmıştır. Ekran şu bölümlerden oluşmaktadır:

1. **Header (Üst Menü):** Proje logosu/başlığı ve aktif kullanıcının (Öğrenci) adını gösteren profil alanı.
2. **KPI Kartları (Özet Performans Göstergeleri):** Sisteme girilen toplam rapor sayısını, onay bekleyenleri ve onaylananları sayısal olarak gösteren 3'lü ızgara (grid) alanı.
3. **Yeni Rapor Ekle Formu (Sol Kolon):** Öğrencinin günlük veya haftalık bazda rapor tarihini, türünü, detayını girip PDF/Word dosyalarını sisteme yüklemesi için hazırlanan veri giriş noktası.
4. **Geçmiş Raporlarım Tablosu (Sağ Kolon):** Girilen raporların özetini ve danışmandan dönen durumlarını ("Onaylandı", "Beklemede", "Reddedildi") renkli rozetler (badge) ile gösteren listeleme alanı.
5. **Boş Durum (Empty State):** Kullanıcının sisteme henüz hiç rapor girmediği durumda onu form doldurmaya teşvik eden bilgilendirme bloğu.

## ⚡ Gün 06 - Dinamik Etkileşim (JavaScript)
Projenin statik arayüzüne JavaScript ile temel işlevsellik (Frontend Mantığı) eklendi.
- `app.js` dosyası projeye entegre edildi.
- Öğrenci "Yeni Rapor Ekle" formunu doldurup gönderdiğinde, sayfa yenilenmeden veriler DOM üzerinden yakalanır.
- Yeni rapor, tablonun en üstüne (Beklemede statüsünde) anlık olarak eklenir.
- Eğer sistemde hiç rapor yoksa görünen "Boş Durum (Empty State)" bloğu gizlenir ve tablo görünür hale gelir.
- Rapor eklendikçe Dashboard üzerinde bulunan "Toplam Rapor" ve "Bekleyen Onay" KPI kartları matematiksel olarak otomatik güncellenir.

## ⚙️ Gün 07 - State Yönetimi ve Filtreleme
JavaScript kod mimarisi modern frontend geliştirme prensiplerine göre güncellendi.
- **State Yönetimi:** Rapor verileri doğrudan DOM yerine `reports` array'inde (JavaScript Objesi) tutulmaya başlandı. 
- **Dinamik Render:** Tablo içerikleri HTML'e manuel eklenmek yerine, `.map()` metodu ile array üzerinden otomatik render edilecek formata getirildi.
- **Filtreleme Özelliği:** Kullanıcının geçmiş raporlarını "Durum" ve "Tür" bazlı filtreleyebilmesi için `.filter()` metoduyla çalışan çoklu filtreleme sistemi eklendi.
- **Dinamik KPI'lar:** Performans kartları (Toplam, Bekleyen, Onaylanan) sabit sayılar yerine güncel array içindeki verilerin `.length` özelliklerinden hesaplanarak dinamikleştirildi.
- **Veri Etkileşimi:** Rapor tablolarına eklenen butonlar `data-id` ile spesifik raporlara bağlandı ve silme işlemi yapılmadan sadece state değişikliği (status update) kurgulandı.

## 🌐 Gün 08 - Async JavaScript, Fetch API ve LocalStorage
- Rapor listesi `JSON.stringify()` ile `localStorage` içine kaydedilerek kalıcı hale getirildi.
- Sayfa açılırken kayıtlar `JSON.parse()` ile okunuyor ve arayüz otomatik olarak güncelleniyor.
- Bozuk ya da beklenmeyen JSON verileri `try/catch` ile yakalanıp uygulamanın durması engelleniyor.
- `data/tasks.json` dosyasındaki örnek raporlar `fetch` ve `async/await` ile içeri aktarılıyor.
- İçe aktarma sırasında yükleniyor, başarı ve hata durumları kullanıcıya ekranda gösteriliyor.
- Aynı örnek kayıtların tekrar eklenmesi benzersiz kimlik kontrolüyle önleniyor.
- “Kayıtları Temizle” butonu hem state dizisini hem de tarayıcı hafızasını sıfırlıyor.
- Ekleme, içeri aktarma ve durum güncelleme işlemlerinin tümü kalıcı veriye yansıtılıyor.

Önerilen commit mesajı: `feat: add localStorage and sample report import`

## 💻 Gün 09 - C# Temelleri ve Console Uygulaması
- `backend/TaskBoard.Console` klasöründe .NET 8 console projesi oluşturuldu.
- Görevleri listeleme, yeni görev ekleme ve uygulamadan çıkma seçenekleri bulunan menü hazırlandı.
- Görev başlığı ile düşük, orta veya yüksek öncelik bilgisi kullanıcıdan alınıyor.
- Görevler yönergede istendiği gibi `List<string>` koleksiyonunda tutuluyor.
- Boş görev başlıklarının listeye eklenmesi `string.IsNullOrWhiteSpace()` ile engelleniyor.
- Hatalı menü ve öncelik seçimlerinde uygulama kapanmadan kullanıcıya uyarı gösteriliyor.
- Görevler `for` döngüsü kullanılarak sıra numarasıyla listeleniyor.
- Kod, sorumluluklarına göre küçük ve okunabilir metotlara ayrıldı.

### Console Uygulamasını Çalıştırma

```bash
cd backend/TaskBoard.Console
dotnet run
```

Önerilen commit mesajı: `feat: add taskboard console application`

## 🧩 Gün 10 - C# OOP, Model Sınıfları ve LINQ
- Görev verisi `TaskItem` sınıfıyla modellenerek düz metin listesinden nesne tabanlı yapıya geçirildi.
- `Open`, `InProgress` ve `Done` değerlerini içeren `TaskStatus` enumu eklendi.
- Model, enum, servis ve console arayüzü farklı dosya ve klasörlere ayrıldı.
- Ekleme, tümünü getirme, duruma göre filtreleme ve tamamlama işlemleri `TaskService` içine taşındı.
- `Where`, `Count`, `FirstOrDefault` ve `Any` LINQ metotları iş mantığında kullanıldı.
- Aynı başlığın büyük/küçük harf farkıyla yeniden eklenmesi engellendi.
- Bir görev tamamlandığında durumu `Done` oluyor ve `CompletedAt` alanı otomatik dolduruluyor.
- Console menüsüne açık görevleri listeleme ve görev tamamlama seçenekleri eklendi.

Önerilen commit mesajı: `refactor: add task models service and linq filters`

## 🌐 Gün 11 - ASP.NET Core MVC, Controller, View ve Routing
- `backend/TaskBoard.Web` klasöründe .NET 8 ASP.NET Core MVC projesi oluşturuldu.
- `TasksController` içindeki `Index` action örnek görev listesini Razor view'a gönderiyor.
- `Views/Tasks/Index.cshtml` dosyasında model tipi açıkça tanımlanarak görevler `foreach` ile yazdırılıyor.
- Görev bulunmadığında kullanıcıya özel bir boş liste mesajı gösteriliyor.
- Ortak `_Layout.cshtml` dosyasındaki ana menüye “Görevler” bağlantısı eklendi.
- `/Tasks` route'u controller ve varsayılan MVC routing yapısı üzerinden çalışıyor.
- Controller içinde HTML üretilmeden model ve view sorumlulukları ayrı tutuluyor.
- Uygulamanın tüm stilleri `wwwroot/css/site.css` üzerinden servis ediliyor.

### MVC Uygulamasını Çalıştırma

```bash
cd backend/TaskBoard.Web
dotnet run
```

Tarayıcı adresi: `http://localhost:5081/Tasks`

Önerilen commit mesajı: `feat: add aspnet core mvc tasks page`

## ✅ Gün 12 - Razor, ViewModel, Form Post ve Server-Side Validation
- Form alanları entity yerine yalnızca form ihtiyacını temsil eden `CreateTaskViewModel` içinde tanımlandı.
- Başlık alanına `Required` ve 80 karakterlik `StringLength` doğrulaması eklendi.
- Açıklama alanı isteğe bağlı tutuldu ve en fazla 500 karakterle sınırlandırıldı.
- Öncelik alanı düşük, orta ve yüksek seçeneklerini içeren bir `select` olarak hazırlandı.
- `TasksController` içinde görev formu için ayrı `HttpGet` ve `HttpPost` action'ları oluşturuldu.
- POST işleminde `ModelState.IsValid` kontrol edilerek hatalı form aynı bilgilerle geri gösteriliyor.
- Razor formunda `asp-for`, validation summary ve alan bazlı doğrulama mesajları kullanılıyor.
- Başarılı kayıt görev listesine ekleniyor, kullanıcı `/Tasks` sayfasına yönlendiriliyor ve başarı mesajı görüyor.

### Yeni Görev Formu

Uygulamayı çalıştırdıktan sonra `http://localhost:5081/Tasks/Create` adresini açın.

Önerilen commit mesajı: `feat: add task form viewmodel and server validation`

## 🔌 Gün 13 - Web API, JSON Endpoint ve Frontend-Backend İletişimi
- `TasksApiController` için `api/tasks` route'u oluşturuldu.
- `GET /api/tasks` endpointi görevleri JSON biçiminde listeliyor.
- `POST /api/tasks` endpointi DTO doğrulamasından geçen yeni görevleri ekliyor ve `201 Created` döndürüyor.
- `PATCH /api/tasks/{id}/status` endpointi görev durumunu güncelliyor; bulunmayan kayıt için `404 Not Found` döndürüyor.
- API istek ve cevapları entity yerine `CreateTaskRequest`, `UpdateTaskStatusRequest` ve `TaskResponse` DTO'larıyla ayrıldı.
- MVC controller ve API controller aynı singleton `TaskStore` üzerinden çalıştığı için eklenen görevler iki ekranda da görünüyor.
- Frontend artık `localStorage` kullanmıyor; listeleme, ekleme ve durum güncelleme işlemlerini `fetch` ile gerçek backend API'ye gönderiyor.
- Backend bağlantısı veya doğrulama hataları kullanıcıya okunabilir Türkçe mesajlarla gösteriliyor.

### Backend ve Frontend'i Çalıştırma

İlk terminal:

```bash
cd backend/TaskBoard.Web
dotnet run
```

İkinci terminal (proje ana klasöründe):

```bash
py -m http.server 5500
```

Frontend adresi: `http://localhost:5500`

API adresi: `http://localhost:5081/api/tasks`

Önerilen commit mesajı: `feat: connect frontend to tasks web api`

## 🗄️ Gün 14 - Entity Framework Core, DbContext ve Veritabanı
- `Microsoft.EntityFrameworkCore.Sqlite` kullanılarak görevler bellek içi listeden SQLite veritabanına taşındı.
- `TaskBoardDbContext` içinde `TaskItems` adlı `DbSet<TaskItem>` tanımlandı.
- `Title` alanı zorunlu ve en fazla 80 karakter, `CreatedAt` alanı ise `CURRENT_TIMESTAMP` varsayılanıyla yapılandırıldı.
- SQLite bağlantı dizesi kod içine yazılmadı; `appsettings.json` içindeki `DefaultConnection` bölümüne taşındı.
- `InitialCreate` migrationı ile `TaskItems` tablosu ve EF Core migration geçmişi oluşturuldu.
- `DatabaseSeeder.SeedAsync` metodu veritabanı boşsa 3 örnek görev ekliyor.
- MVC ve API controllerları scoped `TaskService` üzerinden aynı `TaskBoardDbContext` verisini kullanıyor.
- Uygulama açılırken bekleyen migrationlar uygulanıyor; API ile eklenen ve güncellenen görevler yeniden başlatma sonrasında korunuyor.

### Veritabanını Hazırlama ve Uygulamayı Çalıştırma

```bash
cd BACKEND/TaskBoard.Web
dotnet tool restore
dotnet restore
dotnet ef database update
dotnet run
```

SQLite veritabanı ilk çalıştırmada `backend/TaskBoard.Web/taskboard.db` konumunda oluşur.

Önerilen commit mesajı: `feat: persist tasks with ef core and sqlite`
