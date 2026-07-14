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
Projenin ilk gününde temel HTML iskeleti oluşturulmuş ve Git deposu başlatılmıştır. Sayfayı görüntülemek için `frontend` klasörü içindeki `index.html` dosyasını herhangi bir web tarayıcısında açmanız yeterlidir.

## 🛠️ Gün 02 Güncellemeleri
- Rapor türü seçimi için forma `<select>` elemanı eklendi.
- `required` ve `maxlength` özellikleri ile form doğrulaması (validation) HTML seviyesinde sağlandı.
- Form elemanlarına `label` etiketleri eklenerek web erişilebilirliği (accessibility) artırıldı.
- Öğrencinin geçmiş raporlarını ve onay durumlarını görebileceği `<table>` (Geçmiş Raporlarım) semantik etiketlerle (`<thead>`, `<tbody>`) projeye dahil edildi.