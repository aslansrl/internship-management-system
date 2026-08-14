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

## 🚀 Gün 01 - Proje Kurulumu
Projenin ilk gününde temel HTML iskeleti oluşturulmuş ve Git deposu başlatılmıştır.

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

## 💻 Gün 09 - C# Temelleri ve Console Uygulaması
- `BACKEND/TaskBoard.Console` klasöründe .NET 8 console projesi oluşturuldu.
- Görevleri listeleme, yeni görev ekleme ve uygulamadan çıkma seçenekleri bulunan menü hazırlandı.
- Görev başlığı ile düşük, orta veya yüksek öncelik bilgisi kullanıcıdan alınıyor.
- Görevler yönergede istendiği gibi `List<string>` koleksiyonunda tutuluyor.
- Boş görev başlıklarının listeye eklenmesi `string.IsNullOrWhiteSpace()` ile engelleniyor.
- Hatalı menü ve öncelik seçimlerinde uygulama kapanmadan kullanıcıya uyarı gösteriliyor.
- Görevler `for` döngüsü kullanılarak sıra numarasıyla listeleniyor.
- Kod, sorumluluklarına göre küçük ve okunabilir metotlara ayrıldı.

## 🧩 Gün 10 - C# OOP, Model Sınıfları ve LINQ
- Görev verisi `TaskItem` sınıfıyla modellenerek düz metin listesinden nesne tabanlı yapıya geçirildi.
- `Open`, `InProgress` ve `Done` değerlerini içeren `TaskStatus` enumu eklendi.
- Model, enum, servis ve console arayüzü farklı dosya ve klasörlere ayrıldı.
- Ekleme, tümünü getirme, duruma göre filtreleme ve tamamlama işlemleri `TaskService` içine taşındı.
- `Where`, `Count`, `FirstOrDefault` ve `Any` LINQ metotları iş mantığında kullanıldı.
- Aynı başlığın büyük/küçük harf farkıyla yeniden eklenmesi engellendi.
- Bir görev tamamlandığında durumu `Done` oluyor ve `CompletedAt` alanı otomatik dolduruluyor.
- Console menüsüne açık görevleri listeleme ve görev tamamlama seçenekleri eklendi.

## 🌐 Gün 11 - ASP.NET Core MVC, Controller, View ve Routing
- `BACKEND/TaskBoard.Web` klasöründe .NET 8 ASP.NET Core MVC projesi oluşturuldu.
- `TasksController` içindeki `Index` action örnek görev listesini Razor view'a gönderiyor.
- `Views/Tasks/Index.cshtml` dosyasında model tipi açıkça tanımlanarak görevler `foreach` ile yazdırılıyor.
- Görev bulunmadığında kullanıcıya özel bir boş liste mesajı gösteriliyor.
- Ortak `_Layout.cshtml` dosyasındaki ana menüye “Görevler” bağlantısı eklendi.
- `/Tasks` route'u controller ve varsayılan MVC routing yapısı üzerinden çalışıyor.
- Controller içinde HTML üretilmeden model ve view sorumlulukları ayrı tutuluyor.
- Uygulamanın tüm stilleri `wwwroot/css/site.css` üzerinden servis ediliyor.

## ✅ Gün 12 - Razor, ViewModel, Form Post ve Server-Side Validation
- Form alanları entity yerine yalnızca form ihtiyacını temsil eden `CreateTaskViewModel` içinde tanımlandı.
- Başlık alanına `Required` ve 80 karakterlik `StringLength` doğrulaması eklendi.
- Açıklama alanı isteğe bağlı tutuldu ve en fazla 500 karakterle sınırlandırıldı.
- Öncelik alanı düşük, orta ve yüksek seçeneklerini içeren bir `select` olarak hazırlandı.
- `TasksController` içinde görev formu için ayrı `HttpGet` ve `HttpPost` action'ları oluşturuldu.
- POST işleminde `ModelState.IsValid` kontrol edilerek hatalı form aynı bilgilerle geri gösteriliyor.
- Razor formunda `asp-for`, validation summary ve alan bazlı doğrulama mesajları kullanılıyor.
- Başarılı kayıt görev listesine ekleniyor, kullanıcı `/Tasks` sayfasına yönlendiriliyor ve başarı mesajı görüyor.

## 🔌 Gün 13 - Web API, JSON Endpoint ve Frontend-Backend İletişimi
- `TasksApiController` için `api/tasks` route'u oluşturuldu.
- `GET /api/tasks` endpointi görevleri JSON biçiminde listeliyor.
- `POST /api/tasks` endpointi DTO doğrulamasından geçen yeni görevleri ekliyor ve `201 Created` döndürüyor.
- `PATCH /api/tasks/{id}/status` endpointi görev durumunu güncelliyor; bulunmayan kayıt için `404 Not Found` döndürüyor.
- API istek ve cevapları entity yerine `CreateTaskRequest`, `UpdateTaskStatusRequest` ve `TaskResponse` DTO'larıyla ayrıldı.
- MVC controller ve API controller aynı singleton `TaskStore` üzerinden çalıştığı için eklenen görevler iki ekranda da görünüyor.
- Frontend artık `localStorage` kullanmıyor; listeleme, ekleme ve durum güncelleme işlemlerini `fetch` ile gerçek backend API'ye gönderiyor.
- Backend bağlantısı veya doğrulama hataları kullanıcıya okunabilir Türkçe mesajlarla gösteriliyor.

## 🗄️ Gün 14 - Entity Framework Core, DbContext ve Veritabanı
- `Microsoft.EntityFrameworkCore.Sqlite` kullanılarak görevler bellek içi listeden SQLite veritabanına taşındı.
- `TaskBoardDbContext` içinde `TaskItems` adlı `DbSet<TaskItem>` tanımlandı.
- `Title` alanı zorunlu ve en fazla 80 karakter, `CreatedAt` alanı ise `CURRENT_TIMESTAMP` varsayılanıyla yapılandırıldı.
- SQLite bağlantı dizesi kod içine yazılmadı; `appsettings.json` içindeki `DefaultConnection` bölümüne taşındı.
- `InitialCreate` migrationı ile `TaskItems` tablosu ve EF Core migration geçmişi oluşturuldu.
- `DatabaseSeeder.SeedAsync` metodu veritabanı boşsa 3 örnek görev ekliyor.
- MVC ve API controllerları scoped `TaskService` üzerinden aynı `TaskBoardDbContext` verisini kullanıyor.
- Uygulama açılırken bekleyen migrationlar uygulanıyor; API ile eklenen ve güncellenen görevler yeniden başlatma sonrasında korunuyor.

## 🧹 Gün 15 - CRUD Operasyonları ve Temiz Backend Yapısı
- `ITaskService` arayüzü oluşturularak controllerlar somut servis sınıfından ayrıldı.
- Listeleme, tek kayıt getirme, ekleme, güncelleme, durum güncelleme ve silme işlemleri async servis metotlarına taşındı.
- `PUT /api/tasks/{id}` endpointi ile görev başlığı, önceliği ve açıklaması güncellenebiliyor.
- `DELETE /api/tasks/{id}` endpointi başarılı silmede `204 No Content`, bulunmayan kayıtta `404 Not Found` döndürüyor.
- API controller içinde Entity Framework sorgusu bırakılmadı; controller yalnızca HTTP akışını yönetiyor.
- API cevaplarında entity yerine `TaskResponse` DTO kullanılarak veritabanı modeli dış dünyadan ayrıldı.
- `GET /api/tasks/{id}` endpointi tek bir görevi DTO biçiminde döndürüyor.
- Frontend arayüzüne görev düzenleme ve silme işlemleri eklenerek CRUD akışı tamamlandı.

## 🔄 Gün 16 - Frontend API Entegrasyonu ve Gerçek CRUD Ekranı
- API çağrıları `FRONTEND/js/apiClient.js` dosyasındaki ortak istemci fonksiyonlarına ayrıldı.
- `getTasks`, `createTask`, `updateTask` ve `deleteTask` fonksiyonları gerçek HTTP metotlarıyla çalışıyor.
- Sayfa açılışında görevler API üzerinden yükleniyor ve her işlem sonrasında liste yeniden çekiliyor.
- Görev ekleme formu POST isteğiyle kayıt oluşturuyor; API hataları formun altında gösteriliyor.
- Düzenleme, durum değiştirme, tamamlama ve silme işlemleri veritabanına yansıtılıyor.
- Silme isteği gönderilmeden önce kullanıcıdan onay alınıyor.
- İstek süresince ilgili buton devre dışı bırakılıyor ve yüklenme metni gösteriliyor.
- Bağlantı, yükleme, başarı, hata ve boş liste durumları kullanıcıya açık biçimde bildiriliyor.

## 🔐 Gün 17 - Basit Kimlik Doğrulama, Yetki ve Kullanıcı Deneyimi
- Cookie tabanlı demo giriş akışı ve `LoginController` eklendi.
- Başarılı girişte kullanıcı adı ve rol bilgileri claim olarak oturum çerezine yazılıyor.
- Görev ekranları ile API endpointleri giriş yapmış kullanıcılarla sınırlandırıldı.
- `DELETE /api/tasks/{id}` endpointi hem arayüzden hem backend tarafında yalnızca `Admin` rolüne açıldı.
- Normal kullanıcı için silme düğmesi oluşturulmuyor; yetkisiz API denemesi `403 Forbidden` döndürüyor.
- Frontend istekleri kimlik doğrulama çerezini `credentials: 'include'` ile API'ye gönderiyor.
- Giriş sonrası yönlendirmede aynı uygulamadaki güvenli `/FRONTEND/` adresi korunuyor.
- Kullanıcı adı, rol rozeti, çıkış düğmesi ve anlaşılır giriş/yetki mesajları arayüze eklendi.
- Demo hesaplar: `admin / Admin123!` ve `user / User123!`.

> Bu kimlik doğrulama yapısı yalnızca eğitim ve demo içindir.

## 🛡️ Gün 18 - Hata Yönetimi, Loglama, Validasyon ve Güvenli Kod
- Global exception handler ile beklenmeyen backend hataları tek noktadan yakalanıyor.
- API hata cevapları `ProblemDetails` biçiminde; `400`, `401`, `403`, `404` ve `500` durumları tutarlı mesajlar döndürüyor.
- Beklenmeyen `500` cevaplarında exception mesajı veya stack trace kullanıcıya gönderilmiyor; yalnızca güvenli açıklama ve takip kimliği bulunuyor.
- Görev servisinde başlık, açıklama, öncelik, durum ve kimlik kuralları guard clause metotlarıyla tekrar doğrulanıyor.
- Başlık ve açıklama değerleri veritabanına yazılmadan önce kırpılıyor.
- Create, update, status update ve delete işlemleri `ILogger` ile anlamlı, parametreli mesajlar olarak kaydediliyor.
- Frontend doğrulaması ile backend/API hata mesajları arayüzde ayrı kaynak etiketleriyle gösteriliyor.
- Yetkilendirme ve bağlantı hataları kullanıcıya teknik ayrıntı içermeyen sade Türkçe mesajlarla bildiriliyor.

## 🧪 Gün 19 - Test, Refactoring ve Deployment Hazırlığı

- `BACKEND/TaskBoard.Tests` altında xUnit tabanlı test projesi oluşturuldu.
- `TaskService` için Arrange-Act-Assert düzeninde 6 test eklendi.
- Boş başlık, geçerli kayıt, bulunmayan kaydı silme ve tüm kayıtları listeleme senaryoları kapsandı.
- Durumu `Tamamlandı` yapmanın başarılı ve bulunamayan kayıt senaryoları ayrı ayrı test edildi.
- Servisteki normalizasyon, model oluşturma ve alan güncelleme adımları küçük private metotlara ayrıldı.
- Çözümdeki Console, Web ve Tests projelerini birlikte yönetmek için `TaskBoard.sln` eklendi.
- Port bilgisi koddan çıkarıldı; `appsettings.json` ve launch profile üzerinden `5500` olarak yapılandırıldı.
- Geliştirme kullanıcıları `appsettings.Development.json`, örnek yapılandırma ise `appsettings.Example.json` içine ayrıldı.
- Publish sırasında üst düzey `FRONTEND` klasörünün `wwwroot/FRONTEND` altına kopyalanması sağlandı.

## 🚀 Gün 20 - Final Özellikler, Demo ve Geri Bildirim

- `GET /api/tasks` endpointine `search`, `status`, `priority`, `page`, `pageSize` ve `sortOrder` query parametreleri eklendi.
- Arama hem görev başlığında hem açıklamasında çalışıyor; durum ve öncelik filtreleri backend sorgusuna uygulanıyor.
- API, kayıt listesinin yanında `totalCount`, `totalPages`, aktif sayfa ve genel görev özetini tek yanıtta döndürüyor.
- Sayfa boyutu 5, 10 veya 20 kayıt olarak seçilebiliyor; tarih sıralaması `asc` ve `desc` seçeneklerini destekliyor.
- Frontend aramasında 300 ms debounce ve önceki isteği iptal eden `AbortController` kullanılıyor.
- Filtreler tarayıcı adresine yansıtılıyor; sayfa yenilendiğinde arama ve filtre state'i korunuyor.
- Boş sonuç, yüklenme, hata ve sayfa sınırı durumları kullanıcıya güvenli biçimde gösteriliyor.
- Yeni sorgu davranışlarıyla birlikte servis test kapsamı 14 test senaryosuna çıkarıldı.
- 5 dakikalık demo akışı, üç review issue'u, 3 slaytlık sunum ve kişisel staj değerlendirmesi teslim paketine eklendi.

## 📅 Gün 21 - Son Tarih Takibi ve Geciken Görevler

- Görev modeline isteğe bağlı `DueDate` alanı eklendi; mevcut verileri koruyan EF Core migration hazırlandı.
- Yeni görev ekleme ve düzenleme akışları son tarih bilgisini API ve MVC üzerinden kaydediyor.
- `GET /api/tasks` endpointi `overdue`, `today`, `upcoming` ve `none` son tarih filtrelerini destekliyor.
- Tamamlanmamış ve son tarihi geçmiş görevler için genel özete `overdue` sayacı eklendi.
- Frontend dashboarduna “Geciken” KPI kartı ve görev tablosuna renkli son tarih durumları eklendi.
- Filtre state'i diğer filtrelerle birlikte URL'de korunuyor ve “Filtreleri Temizle” işlemiyle sıfırlanıyor.
- Son tarih kaydı, filtreleri, geciken özet hesabı ve geçersiz tarih senaryolarıyla test kapsamı 18 senaryoya çıkarıldı.

## Gün 22 – Sağlık Kontrolü ve API Entegrasyon Testleri
- Uygulama ve SQLite bağlantısını doğrulayan `GET /health` endpointi eklendi.
- `WebApplicationFactory` ile 4 HTTP entegrasyon testi hazırlandı.
- Testler sağlık kontrolü, yetkisiz erişim, Admin CRUD ve User rol yetkisini kapsar.
- Toplam test sayısı 22'dir; beklenen sonuç `22 passed, 0 failed`dır.
- Ana sayfa, giriş, görev paneli, API ve sağlık kontrolü `localhost:5500` üzerinde çalışır.
- Gereksinim: .NET 8 SDK.
- Çalıştırma: `dotnet restore TaskBoard.sln` → `dotnet build TaskBoard.sln -c Release` → `dotnet test TaskBoard.sln -c Release`.
- Uygulama: `dotnet run --project BACKEND\TaskBoard.Web\TaskBoard.Web.csproj --launch-profile http`
- Commit: `git commit -m "Sağlık kontrolü ve API entegrasyon testleri eklendi"`

## Gün 23 – Görev Düzenleme Deneyimi
- `prompt` tabanlı düzenleme erişilebilir modal forma dönüştürüldü.
- Başlık, öncelik, açıklama ve son tarih tek formdan güncellenebiliyor.
- Değişiklik yapılmadığında gereksiz `PUT` isteği gönderilmiyor.
- Kaydedilmemiş değişikliklerde kullanıcıya çıkış uyarısı gösteriliyor.
- Görevlere sürüm numarası eklenerek eşzamanlı güncelleme kontrolü sağlandı.
- Eski sürümle gelen isteklerde API `409 Conflict` döndürüyor.
- Migration mevcut görevleri koruyarak `Version = 1` alanını ekliyor.
- Test kapsamı 25 senaryoya çıkarıldı.

## Gün 24 - Güvenli Kullanıcı Altyapısı
- Demo claim girişi ASP.NET Core Identity ile değiştirildi.
- Kullanıcı kayıt ekranı ve güvenli giriş akışı eklendi.
- Parolalar Identity hasher ile tek yönlü olarak saklanıyor.
- Yeni hesaplar otomatik `User` rolüyle oluşturuluyor.
- `Admin` ve `User` rolleri başlangıçta güvenli biçimde hazırlanıyor.
- Beş hatalı girişten sonra beş dakikalık hesap kilidi uygulanıyor.
- Oturumlar HttpOnly Identity cookie ile yönetiliyor.
- Mevcut görevleri koruyan Identity migration’ı eklendi.
- Test kapsamı 29 senaryoya çıkarıldı ve tek port `5500` korundu.

## Proje Yapısı

```
BACKEND/
  TaskBoard.Console/   C# console uygulaması
  TaskBoard.Web/       MVC, API, EF Core ve kimlik doğrulama
  TaskBoard.Tests/     xUnit servis testleri
FRONTEND/              Görev yönetim paneli
EKRAN_GORUNTULERI/     Günlük teslim görselleri
PUBLISH/               dotnet publish hedefi ve açıklaması
TaskBoard.sln          Tüm .NET projelerini içeren çözüm
```

## Kurulum ve Çalıştırma

Gereksinimler:

- .NET 8 SDK
- Git
- Güncel bir web tarayıcısı

Proje klasöründe şu komutları sırayla çalıştır:

```bash
dotnet restore TaskBoard.sln
dotnet build TaskBoard.sln --configuration Release --no-restore
dotnet test TaskBoard.sln --configuration Release --no-build
dotnet run --project BACKEND/TaskBoard.Web/TaskBoard.Web.csproj --launch-profile http
```

Tarayıcı `http://localhost:5500/` adresinde açılır. Karşılama ekranı, giriş, görev paneli ve API aynı ASP.NET Core uygulaması üzerinden çalışır. Live Server veya Python sunucusu başlatılmaz.

Geliştirme ortamındaki demo hesaplar:

- Admin: `admin / Admin123!`
- User: `user / User123!`

Bu hesaplar yalnızca eğitim amaçlı örnek veridir ve production kimlik bilgisi değildir.

## Testleri Çalıştırma

Tüm testleri çalıştırmak için:

```bash
dotnet test TaskBoard.sln --configuration Release
```

Yalnızca servis testlerini ve ayrıntılı çıktıyı çalıştırmak için:

```bash
dotnet test BACKEND/TaskBoard.Tests/TaskBoard.Tests.csproj --configuration Release --logger "console;verbosity=normal"
```

## Yapılandırma

Windows CMD:

```cmd
set ConnectionStrings__DefaultConnection=Data Source=C:\staj-yonetim\data\taskboard.db
```