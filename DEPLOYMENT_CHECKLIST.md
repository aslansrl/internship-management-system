# Deployment Kontrol Listesi

- [X] .NET 8 SDK veya uygun .NET 8 Runtime kurulu.
- [X] `dotnet restore` ve `dotnet build -c Release` hatasız tamamlandı.
- [X] `dotnet test -c Release` tüm testleri geçirdi.
- [ ] Üretim connection string'i ortam değişkeniyle tanımlandı.
- [ ] Demo kullanıcıları gerçek kimlik doğrulama sistemiyle değiştirildi.
- [X] `appsettings.Production.json` ve diğer gizli dosyalar Git dışında tutuldu.
- [X] `dotnet publish` çıktısında `wwwroot/FRONTEND` mevcut.
- [X] Ana sayfa, giriş, görev paneli ve API aynı portta doğrulandı.
- [ ] Veritabanı yedeği ve geri dönüş planı hazırlandı.
- [ ] Uygulama logları ve sağlık kontrolleri izleniyor.
