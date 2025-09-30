# Flappy Bird (WinForms, .NET 8)

Basit ve oynanabilir bir Flappy Bird klonu. Windows Forms ile .NET 8 üzerinde geliştirilmiştir.

## Gereksinimler
- Windows 10/11
- .NET 8 SDK (`https://dotnet.microsoft.com/download`)
- (Opsiyonel) Visual Studio 2022

## Projeyi Çalıştırma
### Komut Satırı
```bash
cd C:\\Users\\hp\\OneDrive\\Desktop\\flappybird
dotnet restore
dotnet build
dotnet run
```

### Visual Studio
- `FlappyBird.csproj` dosyasını açın
- Başlangıç projesi olarak ayarlandığından emin olun
- F5 (Çalıştır)

### Derlenmiş Uygulama
- `bin\\Debug\\net8.0-windows\\FlappyBird.exe` dosyasını çift tıklayın

## Oynanış ve Kontroller
- Space / Yön Tuşu Yukarı / Mouse tıklaması: Zıplama
- Borulara veya zemine çarpınca oyun biter
- Oyun bittiğinde Space ile yeniden başlatılır
- Skor: Her boru setini geçince 1 artar; her 5 skorda hız biraz artar

## Proje Yapısı
- `FlappyBird.csproj`: Proje tanımı (WinForms, net8.0-windows)
- `Program.cs`: Uygulama giriş noktası
- `GameForm.cs`: Oyun döngüsü, çizim, fizik ve çarpışmalar

## Özelleştirme
`GameForm.cs` içinde ayarlanabilir değerler:
- `gravity`: Yerçekimi
- `jumpStrength`: Zıplama kuvveti (negatif değer)
- `pipeSpeed`: Başlangıç boru hızı
- `pipeGap`: Borular arasındaki boşluk
- `pipeWidth`: Boru genişliği

## Notlar
- Yüksek DPI ekranlarda pencere boyutu farklı hissedilebilir.
- OneDrive gibi senkron klasörlerde çalıştırırken antivirüs/izin uyarıları çıkabilir.

## Lisans
Bu örnek proje eğitim amaçlıdır. Serbestçe düzenleyip kullanabilirsiniz.


