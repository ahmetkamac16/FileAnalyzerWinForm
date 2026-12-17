# CLAUDE.md

Bu dosya, bu repoda çalışan AI kodlama asistanları için kuralları ve proje bilgisini içerir. Mimari, kurallar veya çalışma düzeni değiştiğinde güncel tutulmalıdır.

# Çalışma Kuralları

## İletişim

- Türkçe yanıt ver. Kod ve dokümantasyonda projenin mevcut dilini kullan.
- Bir gereksinim, beklenen davranış veya kapsam belirsiz olduğunda tahmin etmek yerine kısa bir soru sor.

## Çalışma şekli

- Kodu geliştirici yazar. Asistan her adımı, ne yapılacağını ve nedenini açıklayarak yönlendirir.
- Geliştirici isterse testleri veya belirli bir kodu asistan hazırlar; geliştirici ekler, inceler, derler ve çalıştırır.
- Geliştirici yazılan her satırı açıklayabilmelidir. Bu yüzden akıllıca değil, anlaşılır kod tercih et ve açık olmayan kararları gerekçesiyle anlat.
- İşi küçük, her biri derlenebilir ve test edilebilir adımlara böl. Bir adım tamamlanıp geliştirici onaylamadan sonrakine geçme.
- Proje, klasör ve dosya oluşturma, referans ve NuGet paketi ekleme Visual Studio arayüzünden yapılır. Talimatları VS arayüzüne göre ver (örn. "projeye sağ tık → Add → New Folder"). Terminal yalnızca git komutları için kullanılır.

## Git

- Commit, push, merge ve branch işlemlerini geliştirici manuel yapar. Asistan komutları ve commit mesajlarını önerir, kendisi çalıştırmaz.
- Yeni branch `git checkout -b <branch>` ile açılır.
- `git status` ve `git diff` gibi yalnızca okuma yapan komutlara izin var.

## Gizli bilgiler

- Şifre, API anahtarı, erişim token'ı veya kimlik bilgisi içeren connection string'leri asla kaynak koda, yorum satırlarına, loglara veya yanıtlara yazma. Örnek, hatırlatma veya "geçici" not amacıyla bile yorum satırında gerçek değer bırakma.
- `.env`, `appsettings` dosyaları veya diğer yapılandırmalardaki gizli değerleri gösterme. Örnek gösterirken yer tutucu (placeholder) kullan.
- Kullanıcı şifreleri ve hash'leri loglanmaz. `Users/` klasörü repoya gönderilmez.

## Kod standartları

- İngilizce isimlendirme kullan; projenin yapısına ve mevcut kurallarına uy.
- Değişiklikleri istenen kapsamda tut. İlgisiz bir refactor yapmadan önce sor.
- İstekte Türkçe veya projenin standardına uymayan bir sınıf, metod ya da değişken adı verilirse bu çelişkiyi belirt, İngilizce bir karşılık öner ve hangisini kullanacağımı sor.

## Riskli işlemler

- Dosya silmeden, veritabanını değiştirmeden, migration çalıştırmadan, paket eklemeden veya kaldırmadan önce onay iste.
- Onay istemeden önce nelerin etkileneceğini açıkla.

## Test ve doğrulama

- Kod değişikliğinden sonra, mevcutsa ilgili build ve testleri çalıştır ve gözlemlenen sonucu bildir. Asistan çalıştıramıyorsa geliştiriciden çıktıyı iste.
- Sadece bir hatayı ortadan kaldırmak için testi değiştirme. Nedenini araştır ve istenen bir davranış değişikliğine bağlı test değişikliklerini açıkla.

# Proje

## Tanım

FileAnalyzer, yapılandırılmış bir doküman klasöründeki metin tabanlı dosyaları (`.txt`, `.docx`, `.pdf`, `.xlsx`) analiz edip kelime ve noktalama istatistiklerini raporlayan ve aynı türdeki iki dosyanın metnini satır satır karşılaştıran bir .NET 10 uygulamasıdır. İş mantığı `FileAnalyzer.Core` class library'sindedir ve iki arayüz tarafından kullanılır: bir konsol uygulaması ve bir Windows Forms uygulaması. Core ileride MailWorker Service projesinde de aynen kullanılacaktır.

## Solution yapısı

```
FileAnalyzer.slnx
├── src/FileAnalyzer.Core/          Class library (net10.0): okuyucular, analiz, metin karşılaştırma (TextComparison/, DiffPlex), dışa aktarma, kimlik doğrulama, modeller, exception'lar, servisler
├── src/FileAnalyzer.ConsoleApp/    Konsol arayüzü: giriş noktası, menüler, konsol raporlama, logging kurulumu
├── src/FileAnalyzer.WinForms/      WinForms arayüzü (net10.0-windows): Program.cs (host), Logging/, Presentation/, Settings/, Views/ (LoginForm, MainForm, SettingsForm, CompareForm)
├── tests/FileAnalyzer.Core.Tests/  Core için xUnit testleri
└── Directory.Build.props           Ortak ayarlar (LangVersion, ImplicitUsings, Nullable)
```

## Mimari kurallar
 
### Katmanlar ve bağımlılıklar
 
- **Core hiçbir arayüze bağımlı olamaz.** `System.Console` veya `System.Windows.Forms` kullanmaz, ConsoleApp veya WinForms projesine referans vermez. Core veri döndürür ve anlamlı exception'lar fırlatır; nasıl gösterileceğine arayüz karar verir.
- Bağımlılık yönü: `ConsoleApp → Core`, `WinForms → Core`, `Tests → Core`. Ters yön ve arayüzler arası referans yasaktır.
- Core servisleri `AddFileAnalyzerCore()` ile DI'a kaydedilir; `IFileReader` ve `IResultExporter` uygulayan sınıflar assembly taramasıyla otomatik bulunur (soyut sınıflar atlanır).
- Hata tipleri `FileAnalyzerException` sınıfından türer. Arayüz bilinen hataları türlerine göre ayrı ayrı veya bu temel sınıfla yakalar.
 
### Okuma ve analiz
 
- **Yeni dosya türü** (örn. `.csv`, `.rtf`) eklemek yalnızca yeni bir `IFileReader` sınıfı yazmayı gerektirmelidir. Desteklenen uzantılar, uzantı menüsü, ComboBox, OpenFileDialog filtresi ve sürükle-bırak kontrolü kayıtlı okuyuculardan üretilir, elle yazılmaz. Mevcut okuyucular: `.docx`, `.pdf`, `.txt`, `.xlsx`. Desteklenen uzantılar alfabetik sıralanır.
- Bir dosyanın desteklenip desteklenmediği `FileReaderFactory.IsSupported` ile sorulur. Arayüzde uzantı karşılaştırması yapılmaz.
- Dosyadan metin okuma `DocumentTextReader` ile yapılır: varlık kontrolü, okuyucu seçimi, Unicode FormC ve satır sonlarının `\n`'e çevrilmesi, hataların `DocumentNotFoundException` / `FileReadException`'a çevrilmesi. `DocumentAnalysisService` ve `TextComparisonService` bunu kullanır; okuma kodu başka yerde tekrar yazılmaz. Boş metin burada hata değildir; hata olup olmadığına kullanan servis karar verir (analiz için `EmptyDocumentException`).
- Okuma, analiz ve gösterme ayrı sınıflardadır (`IFileReader` → `TextAnalyzer` / `PunctuationAnalyzer` → reporter / form).
- Analiz sonuçları değişmez (`record`) tiplerdir; analizörler ortak bir nesneyi değiştirmez, sonuç döndürür.
- Klasör listeleme (`DocumentFolderService`) ve okuma-analiz akışı (`DocumentAnalysisService`) Core'dadır. Klasör yolu çalışma anında `DocumentFolderService.ChangeFolder` ile değiştirilebilir; servis Singleton olduğu için değişiklik tüm oturumlarda geçerlidir.
- Doküman klasörü `DocumentFolderWatcher` (Core, `FileSystemWatcher` sarmalayıcısı) ile izlenir. Desteklenen uzantılardaki değişiklikler 500 ms debounce ile tek bir `DocumentsChanged` olayına dönüştürülür. Olay arka plan thread'inde tetiklenir; arayüz UI thread'ine kendisi geçer. Watcher durum tuttuğu için DI'a `Transient` kaydedilir; her kullanan kendi örneğini alır. MailWorker Service de aynı sınıfı kullanacaktır.
- `DocumentAnalysisService.Analyze` opsiyonel bir `IProgress<AnalysisStage>` alır ve aşamaları (`Reading`, `AnalyzingWords`, `AnalyzingPunctuation`, `Completed`) bildirir. Parametre verilmezse davranış değişmez.
- Toplu analiz `BatchAnalysisService` ile yapılır; bilinen hatalar dosyayı atlatır (`SkippedDocument`), işlem durmaz. Kelime ve noktalama frekansları birleştirilir. Opsiyonel `IProgress<BatchProgress>` ile her dosyanın başında ve işlem sonunda ilerleme bildirilir.
- `BatchAnalysisResult.ToCombinedResult(sourceName)` birleşik sonucu bir `AnalysisResult` olarak döndürür; böylece sonuç ekranı ve tüm exporter'lar değişmeden kullanılır. Bu durumda `FilePath` bir dosya yolu değil, sonucun kaynağını tanımlayan addır (örn. `combined_3_documents`). 

### Dışa aktarma
 
- Analiz sonuçları `IResultExporter` ile dışa aktarılır. Exporter'lar `ResultExporterBase`'den türer ve yalnızca `WriteFile` metodunu uygular (Template Method). Klasör oluşturma ve dosya sistemi hatalarını `ResultExportException`'a çevirme taban sınıftadır; `TargetPath` her zaman tam dosya yoludur. Yeni bir format için yalnızca yeni bir exporter sınıfı yazılır.
- Mevcut formatlar: JSON, CSV (UTF-8 BOM) ve Excel (`XlsxResultExporter`; Summary, Words ve Punctuation sayfaları, sayılar sayısal hücre olarak).
- `Export(result, outputFolder)` dosyayı verilen klasöre `ExportFileName.Create` ile üretilen otomatik adla yazar (ConsoleApp, klasör `FileAnalyzer:ExportFolder` ayarından). `ExportToFile(result, filePath)` dosyayı verilen tam yola yazar (WinForms, SaveFileDialog).
 
### Metin karşılaştırma

- İki dosyanın metni satır satır karşılaştırılır; değişen satırlarda fark karakter düzeyinde gösterilir. Yalnızca aynı uzantıdaki dosyalar karşılaştırılır (`TextComparisonService.AreSameFileType`, büyük-küçük harf duyarsız). Arayüz bu kuralı ayrıca yazmaz, bu metodu kullanır.
- Fark hesaplama DiffPlex ile yapılır ve DiffPlex yalnızca `TextDiffer` içinde kullanılır. WinForms ve testler DiffPlex tiplerini görmez; Core'un kendi modelleri (`DiffLine`, `DiffSegment`, `DiffLineType`, `TextComparisonResult`) kullanılır.
- `TextComparisonResult`'ta sol ve sağ satır listeleri her zaman aynı uzunluktadır; karşılığı olmayan satırın karşısına `DiffLineType.Empty` konur. Aynı konumda silinen ve eklenen satırlar eşleştirilip `Modified` olur.
- `TextComparisonService.Load` dosyayı bir kez okuyup `LoadedDocument` döndürür; `Compare` dosyaya tekrar dokunmaz, yüklenmiş metinlerle çalışır. Okuma hataları `TextComparisonException` ile sarılır (`Side`: hangi taraf); farklı uzantılar `FileTypeMismatchException` verir.
- Dosya içerikleri loglanmaz; yalnızca dosya adı/yolu, benzerlik oranı ve satır sayıları loglanır.

### Ayarlar ve loglama
 
- Ayarlar `appsettings.json` dosyasından `Microsoft.Extensions.Configuration` ve Options pattern ile okunur.
- `FileAnalyzerOptions` Core'dadır ama ayar okuma ve `DocumentFolderService` kaydı uygulama projesinin (`Program.cs`) işidir; Core, Configuration paketlerine bağımlı değildir.
- Loglama .NET'in `ILogger<T>` arayüzüyle yapılır; Serilog dosyaya yazar (`Logs/log-yyyyMMdd.txt`, format `[yyyy-MM-dd HH:mm:ss] LEVEL - mesaj`). Log mesajlarında string interpolation değil, mesaj şablonu (`{Property}`) kullanılır.
- Serilog kurulumu (`LoggingSetup`, `LevelNameEnricher`) her uygulama projesinde ayrı tutulur; Core Serilog'a bağımlı değildir.
- `appsettings.json` uygulamanın varsayılan ayarlarıdır ve uygulama tarafından yazılmaz. Kullanıcının değiştirdiği ayarlar exe klasöründeki `usersettings.json` dosyasına (`UserSettingsStore`) yazılır. Bu dosya `appsettings.json`'dan sonra yapılandırma kaynağı olarak eklenir ve aynı anahtarları ezer; silinirse varsayılanlara dönülür. JSON anahtarları `FileAnalyzerOptions.SectionName` ve `nameof(...)` ile üretilir.

### Kimlik doğrulama
 
- Kimlik doğrulama (`AuthService`, `PasswordHasher`, `IUserRepository`, `TxtUserRepository`) Core'dadır. `AuthService` log yazmaz; doğrulama ve iş kuralı hatalarını `AuthResult.Fail` olarak döndürür, depolama hataları `UserStoreException` olarak fırlatılır.
- Şifreler PBKDF2-HMAC-SHA256 ile saklanır (600 000 iterasyon, 16 byte salt, 32 byte hash). `users.txt` satır formatı: `username|iterations|salt|hash`. Bu format ve parametreler eski kayıtlarla uyumluluk için değiştirilmez.
- "Kullanıcı bulunamadı" ve "şifre yanlış" durumları aynı mesajı döndürür (kullanıcı adı ifşası önlenir).
 
### ConsoleApp
 
- `Program.cs` yalnızca host'u kurar; konsol akışını (menü döngüsü) `FileAnalyzerApp` yönetir. Menü bileşenleri `ConsoleApp/UI` altındadır ve geçersiz girişte tekrar sorar.
 
### WinForms
 
**Yapı ve akış**
 
- **Form sınıflarında dosya okuma veya analiz mantığı yoktur.** Formlar yalnızca Core servislerini çağırır ve sonucu gösterir.
- `Program.cs` composition root'tur: Serilog'u kurar, host'u (config, DI, logging) oluşturur, global hata yakalayıcıları bağlar, doküman klasörünü hazırlar ve formları DI'dan alarak açar. Host çalıştırılmaz (`host.Run()` yok); yalnızca altyapı için kullanılır.
- Formlar bağımlılıklarını constructor'dan alır, `new` ile oluşturmaz. Formlar DI'a `Transient` kaydedilir.
- Uygulama akışını `Program.cs` yönetir: her oturum ayrı bir DI scope'unda çalışır (LoginForm → MainForm). Logout, MainForm'daki `LogoutRequested` özelliğiyle bildirilir ve yeni bir LoginForm açılır. Formlar birbirini oluşturmaz.
- Auth servisleri ve kullanıcı dosyası yolu (`Users/users.txt`) WinForms `Program.cs`'te kaydedilir; ConsoleApp kimlik doğrulama kullanmaz.
- Form dosyaları `Views/` altındadır; namespace `FileAnalyzer.WinForms.Views`. Görünüme özel yardımcılar (`FileTypeOption`, `DisplayFormatter`, `DiffRtfBuilder`, `RichTextBoxScroll`) `Presentation/` altındadır; iş mantığı içermez, Core'dan gelen veriyi gösterime hazırlar.
- Bir form başka bir formu açacaksa formu `new` ile değil, DI'a kaydedilmiş bir factory (`Func<SettingsForm>`, `Func<CompareForm>`) ile alır.

**Olaylar ve hata yönetimi**
 
- Olay metotları ince tutulur; `sender` parametresi `object?` olarak yazılır. `async void` yalnızca olay metotlarında kullanılır ve asıl işi yapan `async Task` metotlarını çağırır; try/catch bu metotlarda, arayüz sınırında yapılır.
- Durum çubuğu mesajlarını olay metotları yazar; `LoadDocuments` durum mesajı yazmaz (aksi halde analiz hatası gibi daha önemli mesajların üzerine yazar).
 
**Ana ekran ve doküman listesi**
 
- MainForm yerleşimi `Dock` ile yapılır (pnlHeader → pnlToolbar → splitMain, en altta statusMain). Sol panel doküman listesi, sağ panel analiz sonuçları içindir.
- Dosya türü ComboBox'ı `FileTypeOption.CreateAll(FileReaderFactory.SupportedExtensions)` ile doldurulur; ilk seçenek "All" tüm uzantıları kapsar. Seçili öğe doğrudan `DocumentFolderService.GetDocuments()` metoduna verilir.
- Doküman listesinde her satırın `Tag` özelliği ilgili `DocumentInfo` nesnesini tutar.
- Boş klasör ve klasör erişim hataları liste alanındaki `lblEmptyFolder` etiketinde gösterilir (MessageBox kullanılmaz); erişim hataları ERROR olarak loglanır.
- Toplu analizde `catch` bloğu yoktur; bilinen hatalar `BatchAnalysisService` içinde atlanan dosyalara dönüşür. Atlanan her dosya WARN olarak (exception ile) loglanır ve işlem sonunda kullanıcıya en fazla 10 tanesi anlaşılır nedenleriyle listelenir. Tek dosya başarılı olduysa o dosyanın kendi sonucu, birden fazlaysa birleşik sonuç gösterilir; birleşik sonuç da dışa aktarılabilir.

**Analiz**
 
- Core senkrondur. Analiz `await Task.Run(() => _analysisService.Analyze(path, progress))` ile arka plana alınır, arayüz donmaz. İlerleme için `Progress<AnalysisStage>` UI thread'inde oluşturulur; böylece raporlar `Invoke` gerekmeden UI thread'ine gelir.
- İşlem sırasında `SetBusy(true)` ile kontroller kilitlenir. `_isBusy` bayrağı ikinci bir analizi engeller ve analiz sürerken form kapatılamaz.
- Analiz hataları tipine göre yakalanır: `DocumentNotFoundException`, `EmptyDocumentException` ve `UnsupportedFileTypeException` WARN, `FileReadException` ERROR olarak loglanır. Beklenmeyen hatalar global `Application.ThreadException` yakalayıcısına bırakılır.
- Sonuç tabloları `DataSource` ile doldurulur; sıralama Core'dan geldiği gibi kullanılır.
- Liste, `DocumentFolderWatcher` ile otomatik yenilenir: `DocumentsChanged` olayı `BeginInvoke` ile UI thread'ine taşınır. Form kapanınca (`FormClosed`) abonelik kaldırılır ve watcher durdurulur; `Dispose` işini oturumun DI scope'u yapar. Klasör yeniden oluşturulursa izleme yeniden başlatılır.
- `LoadDocuments` yenilemeden önce seçili dosyayı hatırlar ve yeniden seçer.

**Dosya seçimi**
 
- Analiz edilecek dosyalar üç yoldan gelir (liste, Gözat, sürükle-bırak) ve her biri birden fazla dosya verebilir. Gözat ve sürükle-bırak `AnalyzeExternalFilesAsync`'ten geçer: desteklenmeyen dosyalar `IsSupported` ile ayrılır, kullanıcıya listelenir ve WARN loglanır; diğerlerinin analizine devam edilir. Sürükle-bırakta klasörler yok sayılır.
- Karar `AnalyzeFilesAsync`'te verilir: tek dosya `AnalyzeAsync`'e, birden fazla dosya `AnalyzeBatchAsync`'e gider. Tek dosyalık akış toplu analizden etkilenmez.
- Doküman listesi çoklu seçimlidir (`MultiSelect`). Liste yenilendiğinde tüm seçimler korunur. Birden fazla dosya seçiliyken Analyze düğmesinde seçili dosya sayısı görünür.
- OpenFileDialog filtresi `FileTypeOption.ToFileDialogFilter()` ile üretilir; dialog doküman klasöründe açılır.
- Sürükle-bırak olayları üst kaba iletilmediği için `EnableFileDrop(this)` ile formdaki tüm kontrollere bağlanır. `DragDrop` içinde MessageBox gösterilmeden önce `await Task.Yield()` çağrılır; böylece Explorer donmaz.
 
**Dışa aktarma**
 
- SaveFileDialog filtresi `FormatName`'e göre sıralanmış exporter'lardan üretilir. Dialog `ExportFolder` klasöründe, `ExportFileName.Create` ile üretilen önerilen adla açılır.
- Kullanıcı tanınan bir uzantı yazdıysa o uzantının formatı, yazmadıysa seçili filtrenin formatı kullanılır; böylece üzerine yazma uyarısı her zaman gerçekten yazılan dosya için gösterilir.
- Dışa aktarılan sonuç, ekranda gösterilen sonuçtur (`_lastResult`). Başarılı export INFO, başarısız export ERROR olarak loglanır.

**Karşılaştırma**

- `CompareForm` modal açılır. MainForm'daki `btnCompareFiles`, ana ekranda aynı türde tam 2 dosya seçiliyse bunları `SetInitialFiles` ile verir; form `Shown` olayında dosyaları yükler ve karşılaştırmayı kendiliğinden yapar. Diğer durumlarda form boş açılır.
- Formun durumu `_left`, `_right`, `_isBusy` ve `_hasComparison` alanlarıdır; buton kuralları yalnızca `UpdateControls` içindedir. Bir taraf değişince eski renkler ve özet temizlenir (`ShowPlainTexts`). Switch, karşılaştırma yapılmışsa dosyaları tekrar okumadan yeniden karşılaştırır.
- Okuma ve karşılaştırma `Task.Run` ile arka planda yapılır. Renkli gösterim `DiffRtfBuilder` ile tek seferde RTF olarak oluşturulur ve `RichTextBox.Rtf`'e atanır; satır satır seçip boyama yapılmaz. RTF'de `\`, `{`, `}` kaçışlanır, ASCII dışı karakterler `\uN?` ile yazılır.
- İki `RichTextBox` birlikte kayar (`RichTextBoxScroll`, `EM_GETSCROLLPOS` / `EM_SETSCROLLPOS`); eşitleme sırasında tekrar girişi `_isSyncingScroll` engeller. Karşılaştırma sürerken form kapatılamaz.
- Yükleme başarısı ve karşılaştırma sonucu INFO, okuma hatası ve tür uyuşmazlığı WARN olarak loglanır.

**Ayarlar**

- SettingsForm yalnızca arayüzdür: mevcut yolu gösterir ve kullanıcının seçtiği yolu `DocumentsFolder` özelliğiyle geri verir. Yol yalnızca `FolderBrowserDialog` ile seçilebilir (kutu ReadOnly), böylece her zaman var olan bir klasördür.
- Klasör değiştirme sırası (`ChangeDocumentsFolder`): önce `usersettings.json`'a kaydet, sonra `ChangeFolder`, watcher'ı yeniden başlat ve listeyi yenile. Kayıt başarısız olursa hiçbir şey değişmez ve kullanıcıya bildirilir.

**Loglama**
 
- Eski log dosyaları Serilog'un `retainedFileTimeLimit` özelliğiyle uygulama açılışında silinir. Gün sayısı `FileAnalyzer:LogRetentionDays` ayarından okunur (varsayılan 30). Logger Host'tan önce oluşturulduğu için bu değer `LoggingSetup` içinde doğrudan `appsettings.json`'dan okunur. `retainedFileCountLimit` kapatılmıştır; tek kural gün sayısıdır.
 
**Designer**
 
- Docking sırası `Controls.Add` sırasıyla belirlenir (ilk eklenen en önde, en son yerleşir). Sıra Designer arayüzünden düzeltilemezse `*.Designer.cs` dosyasındaki `Controls.Add` satırlarının sırası değiştirilir (önce Designer sekmesi kapatılır).
- Formun fontu punto cinsindendir (`GraphicsUnit.Point`, `AutoScaleDimensions = 7F, 17F`).
- Kontroller dolu bir kaba eklenecekse önce hedef kap seçilip Toolbox'taki kontrole çift tıklanır.
- Formlardaki public, setter'ı da public olan özelliklere `[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]` eklenir; aksi halde build WFO1000 hatası verir.

## Analiz kuralları

- Kelimeler Türkçe kültürle (`tr-TR`) küçük harfe çevrilir; `Kitap` ve `kitap` aynı kelimedir.
- Kesme işaretinden sonraki ek atılır (`Bursa'ya` → `bursa`).
- Sayılar ve bağlaçlar (stop words) kelime sayımına dahil edilmez. Bağlaç listesi `appsettings.json` içindeki `FileAnalyzer:StopWords` dizisinden okunur; liste yoksa veya boşsa `StopWords.Default` kullanılır.
- Kelime frekansları önce sayıya göre azalan, eşitlikte Türkçe alfabetik sıralanır.
- "Tekrar eden kelime", sayısı birden büyük olan kelimedir.
- Noktalama işareti, `char.IsPunctuation` için true dönen her karakterdir.

## Karşılaştırma kuralları

- Benzerlik: `2 × eşleşen karakter / (sol + sağ karakter)`. Satır sonu yalnızca birebir aynı satırlarda eşleşmiş sayılır; değişen satırlarda yalnızca değişmeyen karakterler eşleşmiş sayılır. Aynı metin %100, ortak karakteri olmayan metin %0'dır.
- Boşluk ve harf büyüklüğü fark sayılır (`ignoreWhitespace: false`, `ignoreCase: false`). Satır sonu farkları (`\r\n` / `\n`) okuma sırasında normalize edildiği için fark sayılmaz.
- Boş bir dosya karşılaştırılabilir; diğer taraftaki her satır eklenmiş veya değişmiş görünür.

## Hata yönetimi

- Hatalar uygulamayı çökertmez: arayüz sınırında yakalanır, anlaşılır mesaj gösterilir, loglanır.
- Bilinen hatalar `FileAnalyzerException` türleriyle ayrı ayrı yakalanır. Core'da `catch (Exception)` kullanılmaz.
- ConsoleApp: menü döngüsünde beklenmeyen hatalar için tek bir son çare `catch (Exception)` vardır; hata loglanır ve menüye dönülür.
- WinForms: son çare olarak `Main` içinde `catch (Exception)`, ayrıca `Application.ThreadException` (ERROR, uygulama devam eder) ve `AppDomain.UnhandledException` (FATAL) yakalayıcıları vardır. Geçersiz ayar (`OptionsValidationException`) mesajla bildirilir ve uygulama kapanır.
- Teknik detay (inner exception dahil) kullanıcıya gösterilmez, log dosyasına yazılır.

## Kod kuralları

- Klasöre uyan block-scoped namespace: `FileAnalyzer.Core.<Klasör>`, `FileAnalyzer.ConsoleApp.<Klasör>`, `FileAnalyzer.WinForms.<Klasör>`.
- Private alanlar `_camelCase`, static readonly alanlar `PascalCase`. WinForms kontrolleri tür önekiyle adlandırılır (`btnAnalyze`, `cmbFileType`, `lvDocuments`, `dgvPunctuation`, `lblStatus`).
- Tek sorumluluklu küçük sınıflar; `Program.cs` ince tutulur.
- Nullable reference types açıktır. Null olabilecek değerler `?` ile işaretlenir; uyarılar `!` ile susturulmaz, gerçek bir null kontrolü yapılır. Designer'ın ürettiği alanlarda da tip doğru yazılır (örn. `IContainer? components`).

## Build, çalıştırma, test

```bash
dotnet build FileAnalyzer.slnx
dotnet run --project src/FileAnalyzer.ConsoleApp
dotnet run --project src/FileAnalyzer.WinForms
dotnet test FileAnalyzer.slnx
```

Her davranış değişikliğinden sonra testler yeşil kalmalıdır; Core'daki değişiklikler için test eklenir veya güncellenir. WinForms arayüzü Windows'ta elle test edilir.

## Git düzeni

- `main` her zaman çalışır durumdadır. Her adım kısa ömürlü bir branch'te yapılır: özellikler için `feature/<konu>`, bakım ve temizlik işleri için `chore/<konu>`. Branch pull request ile ("Create a merge commit") main'e birleştirilir ve silinir.
- Küçük, anlamlı, İngilizce ve emir kipinde commit mesajları (örn. `Add DocumentFolderService`).
- `bin/`, `obj/`, `Logs/` ve `Users/` asla commit'lenmez.

## Güncel durum

Console projesi (tamamlandı): Core / ConsoleApp / Tests ayrımı, .NET 10, Core servisleri, appsettings + DI + Serilog, menüler, hata senaryoları, 60 unit test, JSON/CSV export, toplu özet, README.

WinForms projesi:

- [x] Adım 0: Console projesinin geçmişiyle birlikte repoya alınması
- [x] Adım 1: WinForms projesi iskeleti (host, options, Serilog, global hata yakalayıcılar, boş MainForm)
- [x] Adım 2: `XlsxFileReader` Core'a taşınması ve testleri
- [x] Adım 3: Authentication Core'a, LoginForm WinForms'a taşınması
- [x] Adım 4: Eski .NET Framework projesinin kaldırılması
- [x] Adım 5: Dosya türü seçimi ve doküman listesi
- [x] Adım 6: Async analiz, ilerleme ve sonuç tabloları
- [x] Adım 7: Gözat ve sürükle-bırak
- [x] Adım 8: SaveFileDialog ile export
- [x] Adım 9: Bonuslar
  - [x] 9.1 Eski log dosyalarının temizlenmesi
  - [x] 9.2 Excel'e export
  - [x] 9.3 FileSystemWatcher ile klasör izleme
  - [x] 9.4 Ayarlar ekranı (FolderBrowserDialog)
  - [x] 9.5 Çoklu dosya seçimi
- [x] Adım 10: README, ekran görüntüleri, teslim

Ek özellikler:

- [x] Metin karşılaştırma (`feature/text-compare`)
  - [x] `DocumentTextReader`'ın ayrılması
  - [x] DiffPlex ile `TextDiffer` ve fark modelleri
  - [x] `TextComparisonService` ve exception'lar
  - [x] CompareForm (tasarım, yükleme, renkli gösterim, birlikte kaydırma, Switch, Clear)
  - [x] MainForm'da Compare... butonu
  - [x] Senaryo testleri (toplam 159 test), README ve CLAUDE.md