# Publish Çıktısı

Bu klasör, aşağıdaki komut çalıştırıldığında framework-dependent yayın dosyalarıyla doldurulur:

```bash
dotnet publish BACKEND/TaskBoard.Web/TaskBoard.Web.csproj --configuration Release --output PUBLISH
```

`FRONTEND` dosyaları proje dosyasındaki publish kuralıyla `wwwroot/FRONTEND` altına kopyalanır. Derlenmiş publish dosyaları Git'e eklenmez; hedef işletim sisteminde aynı komutla yeniden üretilebilir.
