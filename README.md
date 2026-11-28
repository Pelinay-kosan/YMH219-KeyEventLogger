# YMH219 - Key Event Logger

C# ve Windows Forms ile geliştirilmiş, yalnızca kendi uygulama penceresi odaktayken klavye olaylarını zaman damgasıyla listeleyen ve isteğe bağlı olarak `.txt` dosyasına kaydeden eğitsel uygulamadır.

## Kullanılan Teknoloji / NuGet Paketleri
- C# / .NET (Windows Forms)
- `System.IO` (`StreamWriter`) ve `System.Text`
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarınıza klonlayın veya indirin.
2. Çözüm dosyasını Visual Studio ile açın.
3. Projeyi derleyin ve çalıştırın (`F5`).

## Uygulamanın Temel Özellikleri
- Pencere odaktayken `KeyDown` ve `KeyUp` olaylarını tarih-saat bilgisi ve tuş koduyla listeleme
- **Başlat** ve **Durdur** butonlarıyla kayıt durumunu kontrol etme ve arayüzde açıkça gösterme
- **Temizle** butonu ile listedeki kayıtları silme
- **.TXT Kaydet** butonu ile kayıtları `SaveFileDialog` ve `StreamWriter` kullanarak metin dosyasına aktarma

## Ekran Görüntüleri
![Kayıt Durduruldu](screenshots/durduruldu.png)
![Kayıtlar Temizlendi](screenshots/temizlendi.png)
![TXT Dosyasına Aktarma](screenshots/txt-aktarim.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Yalnızca uygulama formu aktifken olay yakalar; arka planda çalışma, global hook veya ağ aktarımı yapmaz.

## Öğrenci Bilgileri
- **Ad Soyad:** [Adın Soyadın]
- **Öğrenci Numarası:** [Öğrenci Numaran]