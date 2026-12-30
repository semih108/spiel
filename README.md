# Son Yolculuk Istanbul

Unity 6000.7.1f1 için 3D sürüş bölümü. Mert, Derya’yı hastaneye yetiştirmeye çalışıyor. Mahalle, sahil ve acil servis güzergâhı kurgusaldır.

## Oyna

`Builds/Son Yolculuk Istanbul.app` uygulamasını aç. Unity Hub'daki `spiel` projesinde `Assets/Scenes/IstanbulHospital.unity` sahnesiyle de oynayabilirsin.

- Enter: başlat / devam / yeniden dene
- W / yukarı ok: gaz
- S / aşağı ok: fren, ardından geri
- A–D / sağ-sol oklar: direksiyon
- Boşluk: fren
- R: aracı bulunduğun noktada yola geri al
- Esc: duraklat / devam
- Telefon: solda direksiyon, sağda gaz ve fren; aynı anda birden çok dokunma desteklenir.

110 saniyede 1,25 km yolu tamamla. Çarpışmalar Derya'nın durumunu azaltır. Hastane girişine ulaşınca bölüm tamamlanır.

## Kullanılan hazır araç örneği

Unity'nin **Tips for Writing Cleaner Code — Article 7** örnek projesinden SkyCar modeli ve WheelCollider tabanlı CarController / CarEngine / WheelControl kullanılır. Bu bir Unity araç örneğidir; Karting Microgame Hub şablonu değildir. Kaynak, lisans ve uyarlamalar `Assets/ThirdParty/UnityVehicleSample/PROVENANCE.md` dosyasındadır.

Şehir, trafik, hastane, kamera, görev akışı ve dokunmatik kontroller bu proje için oluşturuldu. Araç örneğinin spor otomobili yer tutucudur; dizideki sedan veya oyuncu modelleri değildir. Bu sürümde ses/müzik yoktur.

## Geliştirme

`Son Yolculuk → Prepare 3D Project` komutu üretilen 3D sahneyi yeniden oluşturur ve **IstanbulHospital sahnesindeki el ile yapılan düzenlemeleri değiştirir**. Araç ayarları `Assets/GeneratedIstanbul/MissionCarStats.asset` dosyasında; builder varsayılanları `Assets/Editor/ProjectSetup.cs` içindedir. Hazır sahnede değişiklik yapacaksan önce kopyasını kaydet.

Mac build: `ProjectSetup.BuildMac` editör metodunu çalıştır.
Development build, `-smoke-test` parametresiyle gerçek WheelCollider hızlanma/fren/direksiyon ve görev durum testlerini çalıştırır.

Android/iOS kontrolleri uygulanmıştır, cihaz üzerinde henüz doğrulanmamıştır. Yerel mobil paket üretmek için ilgili Unity Build Support modülleri gerekir. Eski 2D sahne yalnızca arşiv amaçlı tutulur; 3D sürümde otomatik başlamaz.

## İstanbul çevresi

3D assets by UBE Dev (ubedev.com). Realistic Istanbul City Vol. 02 Free Bakkal & Street Sample v1.0, kullanıcının sağladığı ZIP paketinden alındı. Kaynak lisansları Assets/ThirdParty/IstanbulSample içinde. Model ve dokuları, bunlardan oluşturulan birleştirilmiş ağları herkese açık depoya yüklemeyin. Özel çalışma kopyasında paketi ve GeneratedIstanbul klasörünü saklayın.

Önizleme için Mac geliştirme sürümünü -preview ile çalıştır. Uygulama kayıt dizinine mahalle, sahil ve hastane görüntülerini kaydedip kapanır.
