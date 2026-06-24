# Kite

Windows için sade ve hafif bir **makro / tuş tekrar paneli**. Tek bir C# dosyasından oluşur, ekstra kurulum gerektirmez — Windows'ta hazır gelen .NET derleyicisiyle saniyeler içinde derlenir.

![platform](https://img.shields.io/badge/platform-Windows-blue)
![language](https://img.shields.io/badge/C%23-WinForms-512BD4)

## Özellikler

- Tetik tuşu belirleme (örn. `F8` ile başlat/durdur)
- Gönderilecek tuşu seçme
- Tekrar aralığı (ms) ayarı
- `A → tık` gecikmesi gibi ince ayarlar
- Modern, koyu temalı sade arayüz
- Tek `.exe`, taşınabilir — kurulum yok

## Çalıştırma

Hazır derlenmiş sürümü kullanmak için:

```
Kite.exe
```

dosyasına çift tıklaman yeterli.

## Kaynaktan Derleme

Projeyi kendin derlemek istersen:

```bat
build.bat
```

Bu komut dosyası:

1. `Kite.cs`'i `Kite.exe` olarak derler
2. Uygulama logosundan `Kite.ico` üretir
3. İkonu gömerek `.exe`'yi yeniden derler

> Not: Windows'ta yerleşik gelen `csc.exe` (.NET Framework 4.0) kullanılır, ayrıca bir şey kurmana gerek yok.

## Dosyalar

| Dosya | Açıklama |
|-------|----------|
| `Kite.cs` | Tüm uygulama kaynağı |
| `build.bat` | Derleme betiği |
| `Kite.exe` | Derlenmiş çalıştırılabilir |
| `Kite.ico` | Uygulama ikonu |

## Lisans

Bu proje [MIT Lisansı](LICENSE) ile lisanslanmıştır.
