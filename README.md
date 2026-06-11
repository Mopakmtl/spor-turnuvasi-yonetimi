# Turnuva Yonetimi - Spor Turnuvasi Yonetim Sistemi

ASP.NET Core MVC 9.0 ile gelistirilmis spor turnuvasi yonetim platformu.

## Ozellikler
- Takim, Oyuncu ve Mac yonetimi
- Puan durumu siralamasi ve canli skor takibi
- Haftalik fikstur gorumuntuleme
- Mac sonucu girisi ve otomatik puan hesaplama
- Bootstrap 5 ile responsive, spor temali arayuz

## Kullanilan Teknolojiler
- ASP.NET Core 9.0 MVC
- Entity Framework Core 9.0.15
- MySQL Veritabani
- Bootstrap 5.3
- Font Awesome Icons

## Kurulum
1. `appsettings.json` icindeki baglanti dizisini kendi MySQL bilgilerinizle guncelleyin
2. Package Manager Console'da `Update-Database` komutunu calistirin
3. Projeyi calistirin: `dotnet run`

## Veritabani
- MySQL uzerinde calisir
- Code-First yaklasimi ile modellenmistir
- Tablolar: Takimlar, Oyuncular, Maclar
