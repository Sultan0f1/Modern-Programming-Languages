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
- Ayrıca köməkçi metodlar YOXDUR (`Yenile`, `Hesabla`, `MasinTap` və s. silinib). Hər şey (hesablama, yoxlama, axtarış, siyahı yeniləmə) düymənin öz kodunun içində sadə `if / foreach` ilə yazılıb.
- Yalnız `Verilenler.cs`-də 2 metod qalıb: `Yukle()` (fayldan oxu) və `Saxla()` (fayla yaz) — bütün səhifələr onları istifadə edir.
- Səhifənin siyahısını yeniləyən kod `..._VisibleChanged` içindədir. Səhifə görünəndə, axtarış yazılanda və filtr dəyişəndə işləyir (Designer-də bağlanıb). Əlavə/düzəliş/silmədən sonra eyni kod həmin düymənin içinə də köçürülüb — buna görə bir neçə yerdə təkrar görünür, bu bilərəkdən edilib.
- Tapmaq: Id-yə görə maşın/müştəri `foreach` ilə axtarılır, yeni Id = ən böyük Id + 1.
- `Masin`, `Musteri`, `Icare` sinifləri yalnız məlumat saxlayan "qutulardır" (xanalardan ibarət).
- Məlumatlar `Verilenler` sinifindəki `List` siyahılarında durur; `Saxla()` fayla yazır, `Yukle()` fayldan oxuyur.

## HƏR DÜYMƏ BASILANDA NƏ OLUR
| Düymə | Fayl | Nə edir |
|---|---|---|
| Daxil ol | GirisForm.cs | Ad və şifrəni fayldakılarla müqayisə edir; düzgündürsə əsas pəncərə açılır, səhvdirsə xəta yazısı çıxır |
| Şifrəni göstər | GirisForm.cs | Şifrəni görünən/gizli edir |
| İdarə paneli / Maşınlar / Müştərilər / İcarələr | EsasForm.cs | Bütün səhifələri gizlədir, seçilənini göstərir (səhifə görünəndə özü yenilənir), sarı zolağı sürüşdürür |
| Hesabdan çıx | EsasForm.cs | Sual verir; "Bəli" olsa giriş pəncərəsinə qayıdır |
| + Yeni maşın | MasinlarSehifesi.cs | Boş maşın pəncərəsi açır; saxlanılsa siyahını yeniləyir |
| Axtarış / Vəziyyət filtri | MasinlarSehifesi.cs | Kartları yenidən düzür (yalnız uyğun olanlar) |
| İcarəyə ver (kartda) | MasinKarti.cs | İcarə pəncərəsini bu maşın seçilmiş halda açır |
| Qələm (kartda) | MasinKarti.cs | Maşın pəncərəsini məlumatla dolu açır |
| Zibil qutusu (kartda) | MasinKarti.cs | İcarədə deyilsə, sual verib maşını silir |
| Şəkil seç | MasinForm.cs | Şəkil seçdirir və göstərir |
| Yadda saxla (maşın) | MasinForm.cs | Marka, model, il, rəng, nömrə nişanını yoxlayır (səhv → mesaj + xanaya keçir), təkrar nömrəni yoxlayır, saxlayır, şəkli kopyalayır |
| + Qeydiyyat (müştəri) | MusterilerSehifesi.cs | Müştəri qeydiyyat pəncərəsini açır. Müştəri qeydiyyatı YALNIZ buradadır |
| Düzəliş (müştəri) | MusterilerSehifesi.cs | Seçilmiş müştərini pəncərədə açır |
| Sil (müştəri) | MusterilerSehifesi.cs | Aktiv icarəsi yoxdursa, sual verib silir |
| Yadda saxla (müştəri) | MusteriForm.cs | Ad, telefon, e-poçt, FİN, vəsiqəni ayrı-ayrı yoxlayır; təkrar FİN/telefon/vəsiqəni yoxlayır; saxlayır |
| + Yeni icarə | IcarelerSehifesi.cs | İcarə pəncərəsini açır |
| Maşını geri qəbul et | IcarelerSehifesi.cs | İcarəni bitirir, maşını yenidən "Mövcud" edir |
| Excel | IcarelerSehifesi.cs, MusterilerSehifesi.cs | Cədvəli `.csv` fayla yazır, istəsə Excel açır |
| Maşın / tarix seçimi | IcareForm.cs | Gün sayı, endirim və məbləği hesablayıb xülasəyə yazır, maşın şəklini göstərir |
| İcarəni təsdiqlə | IcareForm.cs | Seçimləri və tarixləri yoxlayır, icarə yaradır, maşını "İcarədə" edir, fayla yazır |

## Qovluqlar
- **Tema.cs** — bütün rənglər və şrift.
- **Modeller/** — `Masin`, `Musteri`, `Icare` sinifləri.
- **Melumat/Verilenler.cs** — siyahılar + `Yukle()` və `Saxla()` (`.txt` fayllara yazmaq/oxumaq).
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
4. Hər dəyişiklikdən sonra `Verilenler.Saxla()` hər şeyi fayla yazır.
5. İdarə panelindəki qrafiklər icarələrdən avtomatik hesablanır.
6. **Excel düyməsi** (İcarələr və Müştərilər): cədvəli `.csv` fayla yazır, Excel açır.

## Endirim qaydası (IcareForm.cs, cmbMasin_SelectedIndexChanged içində)
7 gün və çox → 10% | 30 gün və çox → 20% | daha az → yoxdur.

## Qoyulmuş yoxlamalar (hər xana ayrı yoxlanır; səhv varsa mesaj çıxır və kursor həmin xanaya keçir)
**Müştəri qeydiyyatı (yalnız Müştərilər səhifəsində):**
- Ad Soyad: boş olmaz, yalnız hərf və boşluq, həm ad həm soyad yazılmalıdır.
- Telefon: yalnız rəqəm və `+ - ( )` boşluq; `050 123 45 67` və ya `+994 50 123 45 67`; operator kodu 50/51/55/60/70/77/99/10. Saxlananda vahid format: `+994 50 123 45 67`.
- E-poçt: boş ola bilər; yazılıbsa boşluqsuz, bir `@`, domendə nöqtə olmalıdır.
- FİN kod: düz 7 simvol, yalnız böyük ingilis hərfi və rəqəm (kiçik yazsan böyüdülür).
- Sürücülük vəsiqəsi: 2 hərf + 6 rəqəm (`AA123456`).
- Eyni FİN, telefon və ya vəsiqə ilə ikinci müştəri olmaz.

**Maşın:**
- Marka: boş olmaz, hərf/rəqəm/boşluq/`-`. Model: boş olmaz, hərf/rəqəm/boşluq/`-`/`.`.
- İl: gələn ildən böyük olmaz. Rəng: boş olmaz, yalnız hərf.
- Nömrə nişanı: düz `10-AB-123` formatı (2 rəqəm, tire, 2 hərf, tire, 3 rəqəm); təkrar olmaz.

**İcarə:** maşın və müştəri seçilməlidir; başlama tarixi keçmişdə olmaz; qaytarma tarixi başlamadan sonra olmalıdır.

**Silmə:** icarədə olan maşını və aktiv icarəsi olan müştərini silmək olmaz. Yalnız "Mövcud" maşın icarəyə verilə bilər.

## Maşın şəkilləri
`Sekiller/` qovluğundakı şəkillər illüstrasiyadır. Real foto ilə əvəz etmək üçün:
maşının qələm düyməsi → "Şəkil seç", ya da eyni adla faylı qovluğa atın.

## Qeyd
Nümunə məlumatları sıfırdan görmək üçün proqramın `bin\Debug\net8.0-windows\Verilenler` qovluğunu silin.

## Müştəri hesabı və müştəri paneli
- Giriş pəncərəsində **"Hesabınız yoxdur? Qeydiyyatdan keçin"** düyməsi var. O, `MusteriForm(null, true)` açır: müştəri məlumatlarını (hamısı yoxlanılır) və **istifadəçi adı + şifrə** yazır.
- İstifadəçi adı: 4-20 simvol, ingilis hərfi/rəqəm/`_`/`.`; başqası götürübsə və ya admin adıdırsa qəbul olunmur. Şifrə: ən azı 6 simvol, boşluqsuz, hərf + rəqəm; təkrarı eyni olmalıdır.
- Admin müştərini **Müştərilər** səhifəsindəki "+ Qeydiyyat" ilə yazır (hesab xanaları orada gizlidir, yəni belə müştərinin hesabı olmur).
- **Daxil ol** düyməsi əvvəl admin istifadəçilərinə, sonra müştəri hesablarına baxır. Admin olsa `EsasForm`, müştəri olsa `MusteriPaneliForm` açılır (`Program.cs` `Verilenler.HazirkiMusteri`-yə baxır; admin üçün `null`-dır).
- Müştəri paneli: **Maşınlar** (baxır və icarəyə götürür; düzəliş/sil/yeni maşın düymələri gizlidir), **İcarələrim** (yalnız öz icarələri; geri qəbul düyməsi gizlidir), **Profilim** (məlumatları + şifrəni dəyişmə).
- Müştəri icarə edəndə müştəri xanası avtomatik özü seçilir və dəyişdirilə bilmir.
- Qeyd: şifrələr tədris məqsədilə `musteriler.txt` faylında açıq saxlanılır. Real proqramda şifrə hash-lənməlidir.

## Administratorun profili
- Menyuda **Profilim** düyməsi: administrator əlaqə nömrəsini, ad-soyadını, e-poçtunu, vəzifəsini və "Haqqında" məlumatını dəyişir, şifrəsini yeniləyir (`AdminProfilSehifesi.cs`).
- Hər xana yoxlanılır (telefon formatı, e-poçt, ad-soyad). Məlumatlar `istifadeciler.txt` faylında saxlanılır: `ad|şifrə|ad soyad|telefon|e-poçt|vəzifə|haqqında`.
- Müştəri tərəfində maşın düyməsi **"İcarəyə al"**, admin tərəfində **"İcarəyə ver"** yazılır.
