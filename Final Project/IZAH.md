# AutoRent — Avtomobil İcarəsi Sistemi (müəllimə izah üçün)

## Necə açmaq olar
1. `AvtomobilIcaresi.sln` faylını **Visual Studio 2022** ilə açın (.NET 8 lazımdır).
2. **F5** basın.

## Giriş məlumatları
İstifadəçi adı və şifrə proqramın işlədiyi qovluqdakı `Verilenler/istifadeciler.txt` faylında saxlanır
(hər sətir: `ad|şifrə`). Notepad ilə açıb dəyişə, yeni istifadəçi əlavə edə bilərsiniz.
Fayl yoxdursa proqram ilk açılışda özü yaradır.

## Rəngləri və şrifti necə dəyişmək olar
**Yalnız `Tema.cs` faylını açın.** Orada bütün rənglər adla yazılıb (məs. `Esas` = sarı rəng).
Bir rəngi dəyişsəniz, proqramın hər yerində dəyişir. `Yumruluq` künclərin yumruluğudur, `Yazi` şriftdir.

## Əsas qayda: dizayn və kod ayrıdır
| Fayl | Nə üçündür |
|---|---|
| `Xxx.Designer.cs` | YALNIZ dizayn (düymələr, ölçülər, rənglər). |
| `Xxx.cs` | YALNIZ backend (düyməyə basanda nə olur). |

## Kod necə yazılıb (sadə qaydalar)
- Hər düymənin kodu öz `..._Click` metodunun **içindədir**. Düymənin üstündəki şərhdə nömrələnmiş addımlar yazılıb.
- Ayrıca "xidmət" sinifləri yoxdur. Hesablama (endirim, məbləğ) və yoxlamalar düymənin içindədir.
- `Masin`, `Musteri`, `Icare` sinifləri yalnız məlumat saxlayan "qutulardır" (xanalardan ibarət).
- Məlumatlar `Verilenler` sinifindəki `List` siyahılarında durur; `Saxla()` fayla yazır, `Yukle()` fayldan oxuyur.

## HƏR DÜYMƏ BASILANDA NƏ OLUR
| Düymə | Fayl | Nə edir |
|---|---|---|
| Daxil ol | GirisForm.cs | Ad və şifrəni fayldakılarla müqayisə edir; düzgündürsə əsas pəncərə açılır, səhvdirsə xəta yazısı çıxır |
| Şifrəni göstər | GirisForm.cs | Şifrəni görünən/gizli edir |
| İdarə paneli / Maşınlar / Müştərilər / İcarələr | EsasForm.cs | Bütün səhifələri gizlədir, seçilənini göstərir və yeniləyir, sarı zolağı sürüşdürür |
| Hesabdan çıx | EsasForm.cs | Sual verir; "Bəli" olsa giriş pəncərəsinə qayıdır |
| + Yeni maşın | MasinlarSehifesi.cs | Boş maşın pəncərəsi açır; saxlanılsa siyahını yeniləyir |
| Axtarış / Vəziyyət filtri | MasinlarSehifesi.cs | Kartları yenidən düzür (yalnız uyğun olanlar) |
| İcarəyə ver (kartda) | MasinKarti.cs | İcarə pəncərəsini bu maşın seçilmiş halda açır |
| Qələm (kartda) | MasinKarti.cs | Maşın pəncərəsini məlumatla dolu açır |
| Zibil qutusu (kartda) | MasinKarti.cs | İcarədə deyilsə, sual verib maşını silir |
| Şəkil seç | MasinForm.cs | Şəkil seçdirir və göstərir |
| Yadda saxla (maşın) | MasinForm.cs | Yoxlayır (boş xana, təkrar nömrə), maşını yaradır/dəyişir, şəkli kopyalayır, fayla yazır |
| + Yeni müştəri | MusterilerSehifesi.cs | Boş müştəri pəncərəsi açır |
| Düzəliş (müştəri) | MusterilerSehifesi.cs | Seçilmiş müştərini pəncərədə açır |
| Sil (müştəri) | MusterilerSehifesi.cs | Aktiv icarəsi yoxdursa, sual verib silir |
| Yadda saxla (müştəri) | MusteriForm.cs | Yoxlayır (boş xana, FİN 7 simvol, təkrar FİN), saxlayır |
| + Yeni icarə | IcarelerSehifesi.cs | İcarə pəncərəsini açır |
| Maşını geri qəbul et | IcarelerSehifesi.cs | İcarəni bitirir, maşını yenidən "Mövcud" edir |
| Excel | IcarelerSehifesi.cs, MusterilerSehifesi.cs | Cədvəli `.csv` fayla yazır, istəsə Excel açır |
| + Yeni (müştəri, icarə pəncərəsində) | IcareForm.cs | Müştəri pəncərəsi açır, yeni müştəri avtomatik seçilir |
| İcarəni təsdiqlə | IcareForm.cs | Seçimləri yoxlayır, icarə yaradır, maşını "İcarədə" edir, fayla yazır |

## Qovluqlar
- **Tema.cs** — bütün rənglər və şrift.
- **Modeller/** — `Masin`, `Musteri`, `Icare` sinifləri.
- **Melumat/Verilenler.cs** — siyahılar + `.txt` fayllara yazmaq/oxumaq + giriş yoxlaması.
- **Formlar/** — pəncərələr: giriş, əsas, maşın, müştəri, icarə.
- **Sehifeler/** — əsas pəncərənin səhifələri: İdarə paneli, Maşınlar, Müştərilər, İcarələr, `MasinKarti`.
- **Kontrollar/** — hazır "çəkilən" elementlər: `YumruPanel`, `YumruDuyme` (yumru künclər),
  `AylikGelirQrafiki` (sütunlu qrafik), `DoluluqDonut` (halqa qrafiki).
- **Sekiller/** — maşın şəkilləri.

## İşləmə məntiqi (sadə)
1. Proqram açılır → `Verilenler.Yukle()` fayllardan məlumatı oxuyur (ilk dəfə nümunə məlumat yaradır).
2. Giriş uğurlu olsa → əsas pəncərə açılır. "Hesabdan çıx" basılsa yenə giriş pəncərəsinə qayıdır.
3. **İcarəyə vermək:** maşın seç → müştəri seç → tarixlər → məbləğ avtomatik hesablanır → təsdiqlə.
   Maşın "İcarədə" olur. Geri qəbul edəndə yenidən "Mövcud" olur.
4. Hər dəyişiklikdən sonra `HamisiniYaddaSaxla()` hər şeyi fayla yazır.
5. İdarə panelindəki qrafiklər icarələrdən avtomatik hesablanır.
6. **Excel düyməsi** (İcarələr və Müştərilər): cədvəli `.csv` fayla yazır, Excel açır.

## Endirim qaydası (Verilenler.cs → EndirimFaizi)
7 gün və çox → 10% | 30 gün və çox → 20% | daha az → yoxdur.

## Qoyulmuş yoxlamalar
- Boş vacib xanalar, eyni nömrə nişanı və eyni FİN kod olmaz.
- İcarədə olan maşını və aktiv icarəsi olan müştərini silmək olmaz.
- Yalnız "Mövcud" maşın icarəyə verilə bilər.

## Maşın şəkilləri
`Sekiller/` qovluğundakı şəkillər illüstrasiyadır. Real foto ilə əvəz etmək üçün:
maşının qələm düyməsi → "Şəkil seç", ya da eyni adla faylı qovluğa atın.

## Qeyd
Nümunə məlumatları sıfırdan görmək üçün proqramın `bin\Debug\net8.0-windows\Verilenler` qovluğunu silin.
