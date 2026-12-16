# Final Project — Avtomobil İcarəsi Sistemi

Bu layihə C# və Windows Forms ilə hazırlanmış avtomobil icarəsinin idarəetmə proqramıdır.

## İmkanlar

- İstifadəçi girişi və idarə paneli
- Avtomobillərin, müştərilərin və icarələrin idarəsi
- İcarə müddəti və ödəniş hesablamaları, endirimlər
- Axtarış və vəziyyət filtrləri
- Aylıq gəlir və doluluq qrafikləri
- Məlumatların mətn fayllarında saxlanması və CSV ixracı

## Tələblər

- Windows
- Visual Studio 2022
- .NET 8 SDK

## Başlatmaq

`AvtomobilIcaresi.sln` faylını Visual Studio-da açın və `F5` basın. Alternativ olaraq layihəni .NET 8 SDK ilə qurun:

```powershell
dotnet build AvtomobilIcaresi.csproj
```

İlk başladıqda proqram `Verilenler` məlumat qovluğunu və ilkin nümunə məlumatlarını özü yaradır. İstifadəçi girişi ilkin olaraq `admin` / `admin`-dir; bu giriş yalnız nümayiş və tədris məqsədləri üçündür.

Əlavə istifadə izahı üçün [IZAH.md](IZAH.md) faylına baxın.
