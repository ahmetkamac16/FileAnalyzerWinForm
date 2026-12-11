# CLAUDE.md

Bu dosya, bu repoda çalışan AI kodlama asistanları için kuralları ve proje bilgisini içerir. Mimari, kurallar veya çalışma düzeni değiştiğinde güncel tutulmalıdır.

# Çalışma Kuralları

## İletişim

- Türkçe yanıt ver. Kod ve dokümantasyonda projenin mevcut dilini kullan.
- Bir gereksinim, beklenen davranış veya kapsam belirsiz olduğunda tahmin etmek yerine kısa bir soru sor.

## Çalışma şekli

- Kodu geliştirici yazar. Asistan her adımı, ne yapılacağını ve nedenini açıklayarak yönlendirir.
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

FileAnalyzer, yapılandırılmış bir doküman klasöründeki metin tabanlı dosyaları (`.txt`, `.docx`, `.pdf`, `.xlsx`) analiz edip kelime ve noktalama istatistiklerini raporlayan bir .NET 10 uygulamasıdır. İş mantığı `FileAnalyzer.Core` class library'sindedir ve iki arayüz tarafından kullanılır: bir konsol uygulaması ve bir Windows Forms uygulaması. Core ileride MailWorker Service projesinde de aynen kullanılacaktır.

## Solution yapısı

```
FileAnalyzer.slnx
├── src/FileAnalyzer.Core/          Class library (net10.0): okuyucular, analiz, modeller, exception'lar, servisler
├── src/FileAnalyzer.ConsoleApp/    Konsol arayüzü: giriş noktası, menüler, konsol raporlama, logging kurulumu
├── src/FileAnalyzer.WinForms/      WinForms arayüzü (net10.0-windows): Program.cs (host), Logging/, Views/
├── tests/FileAnalyzer.Core.Tests/  Core için xUnit testleri
└── Directory.Build.props           Ortak ayarlar (LangVersion, ImplicitUsings, Nullable)
```

## Mimari kurallar

- **Core hiçbir arayüze bağımlı olamaz.** `Console`, WinForms, ConsoleApp veya WinForms projesi referansı içermez. Core veri döndürür ve anlamlı exception'lar fırlatır; nasıl gösterileceğine arayüz karar verir.
- Bağımlılık yönü: `ConsoleApp → Core`, `WinForms → Core`, `Tests → Core`. Ters yön ve arayüzler arası referans yasaktır.
- **Yeni dosya türü** (örn. `.csv`, `.xlsx`) eklemek yalnızca yeni bir `IFileReader` sınıfı yazmayı gerektirmelidir. Desteklenen uzantılar, uzantı menüsü, ComboBox, OpenFileDialog filtresi ve sürükle-bırak kontrolü kayıtlı okuyuculardan üretilir, elle yazılmaz.
- Bir dosyanın desteklenip desteklenmediği `FileReaderFactory.IsSupported` ile sorulur. Arayüzde uzantı karşılaştırması yapılmaz.
- Okuma, analiz ve gösterme ayrı sınıflardadır (`IFileReader` → `TextAnalyzer` / `PunctuationAnalyzer` → reporter / form).
- Analiz sonuçları değişmez (`record`) tiplerdir; analizörler ortak bir nesneyi değiştirmez, sonuç döndürür.
- Klasör listeleme (`DocumentFolderService`) ve okuma-analiz akışı (`DocumentAnalysisService`) Core'dadır.
- `DocumentAnalysisService.Analyze` opsiyonel bir `IProgress<AnalysisStage>` alır ve aşamaları (`Reading`, `AnalyzingWords`, `AnalyzingPunctuation`, `Completed`) bildirir. Parametre verilmezse davranış değişmez.
- Ayarlar `appsettings.json` dosyasından `Microsoft.Extensions.Configuration` ve Options pattern ile okunur.
- Core servisleri `AddFileAnalyzerCore()` ile DI'a kaydedilir; `IFileReader` ve `IResultExporter` uygulayan sınıflar assembly taramasıyla otomatik bulunur. Desteklenen uzantılar alfabetik sıralanır.
- Hata tipleri `FileAnalyzerException` sınıfından türer; arayüz bilinen hataları bu temel sınıfla yakalar.
- Loglama .NET'in `ILogger<T>` arayüzüyle yapılır; Serilog dosyaya yazar (`Logs/log-yyyyMMdd.txt`, format `[yyyy-MM-dd HH:mm:ss] LEVEL - mesaj`). Log mesajlarında string interpolation değil, mesaj şablonu (`{Property}`) kullanılır. Serilog kurulumu (`LoggingSetup`, `LevelNameEnricher`) her uygulama projesinde ayrı tutulur; Core Serilog'a bağımlı değildir.
- `FileAnalyzerOptions` Core'dadır ama ayar okuma ve `DocumentFolderService` kaydı uygulama projesinin (`Program.cs`) işidir; Core, Configuration paketlerine bağımlı değildir.
- Analiz sonuçları `IResultExporter` ile dışa aktarılır. Exporter'lar `ResultExporterBase`'den türer ve yalnızca `WriteFile` metodunu uygular (Template Method). Klasör oluşturma ve dosya sistemi hatalarını `ResultExportException`'a çevirme taban sınıftadır; `TargetPath` her zaman tam dosya yoludur. Yeni bir format için yalnızca yeni bir exporter sınıfı yazılır.
- `Export(result, outputFolder)` dosyayı verilen klasöre `ExportFileName.Create` ile üretilen otomatik adla yazar (ConsoleApp, klasör `FileAnalyzer:ExportFolder` ayarından). `ExportToFile(result, filePath)` dosyayı verilen tam yola yazar (WinForms, SaveFileDialog).- Toplu analiz `BatchAnalysisService` ile yapılır; bilinen hatalar dosyayı atlatır, işlem durmaz.
- Kimlik doğrulama (`AuthService`, `PasswordHasher`, `IUserRepository`, `TxtUserRepository`) Core'dadır. `AuthService` log yazmaz; doğrulama ve iş kuralı hatalarını `AuthResult.Fail` olarak döndürür, depolama hataları `UserStoreException` olarak fırlatılır.
- Şifreler PBKDF2-HMAC-SHA256 ile saklanır (600 000 iterasyon, 16 byte salt, 32 byte hash). `users.txt` satır formatı: `username|iterations|salt|hash`. Bu format ve parametreler eski kayıtlarla uyumluluk için değiştirilmez.
- "Kullanıcı bulunamadı" ve "şifre yanlış" durumları aynı mesajı döndürür (kullanıcı adı ifşası önlenir).

### ConsoleApp

- `Program.cs` yalnızca host'u kurar; konsol akışını (menü döngüsü) `FileAnalyzerApp` yönetir. Menü bileşenleri `ConsoleApp/UI` altındadır ve geçersiz girişte tekrar sorar.

### WinForms

- **Form sınıflarında dosya okuma veya analiz mantığı yoktur.** Formlar yalnızca Core servislerini çağırır ve sonucu gösterir.
- `Program.cs` composition root'tur: Serilog'u kurar, host'u (config, DI, logging) oluşturur, global hata yakalayıcıları bağlar, doküman klasörünü hazırlar ve formu DI'dan alarak açar. Host çalıştırılmaz (`host.Run()` yok); yalnızca altyapı için kullanılır.
- Formlar bağımlılıklarını constructor'dan alır, `new` ile oluşturmaz. Formlar DI'a `Transient` kaydedilir.
- Core senkrondur; uzun işlemler formda `await Task.Run(...)` ile arka plana alınır, ilerleme `IProgress<T>` ile bildirilir. Arayüz işlem sırasında donmaz.
- Olay metotları (`async void`) ince tutulur ve `async Task` metotları çağırır; try/catch bu metotlarda, arayüz sınırında yapılır.
- Form dosyaları `Views/` altındadır; namespace `FileAnalyzer.WinForms.Views`.
- Uygulama akışını `Program.cs` yönetir: her oturum ayrı bir DI scope'unda çalışır (LoginForm → MainForm). Logout, MainForm'daki `LogoutRequested` özelliğiyle bildirilir ve yeni bir LoginForm açılır. Formlar birbirini oluşturmaz.
- Auth servisleri ve kullanıcı dosyası yolu (`Users/users.txt`) WinForms `Program.cs`'te kaydedilir; ConsoleApp kimlik doğrulama kullanmaz.
- Olay metotlarında `sender` parametresi `object?` olarak yazılır.
- Görünüme özel yardımcılar (`FileTypeOption`, `DisplayFormatter`) `Presentation/` altındadır; iş mantığı içermez, Core'dan gelen veriyi gösterime hazırlar.
- Dosya türü ComboBox'ı `FileTypeOption.CreateAll(FileReaderFactory.SupportedExtensions)` ile doldurulur; ilk seçenek "All" tüm uzantıları kapsar. Seçili öğe doğrudan `DocumentFolderService.GetDocuments()` metoduna verilir.
- Doküman listesinde her satırın `Tag` özelliği ilgili `DocumentInfo` nesnesini tutar.
- Boş klasör ve klasör erişim hataları liste alanındaki `lblEmptyFolder` etiketinde gösterilir (MessageBox kullanılmaz); erişim hataları ERROR olarak loglanır.
- MainForm yerleşimi `Dock` ile yapılır (pnlHeader → pnlToolbar → splitMain). Sol panel doküman listesi, sağ panel analiz sonuçları içindir.
- Analiz `await Task.Run(() => _analysisService.Analyze(path, progress))` ile yapılır. İlerleme için `Progress<AnalysisStage>` UI thread'inde oluşturulur; böylece raporlar `Invoke` gerekmeden UI thread'ine gelir.
- İşlem sırasında `SetBusy(true)` ile kontroller kilitlenir. `_isBusy` bayrağı ikinci bir analizi engeller ve analiz sürerken form kapatılamaz.
- Analiz hataları tipine göre yakalanır: `DocumentNotFoundException`, `EmptyDocumentException` ve `UnsupportedFileTypeException` WARN, `FileReadException` ERROR olarak loglanır. Beklenmeyen hatalar global `Application.ThreadException` yakalayıcısına bırakılır.
- Sonuç tabloları `DataSource` ile doldurulur; sıralama Core'dan geldiği gibi kullanılır.
- Designer: Docking sırası `Controls.Add` sırasıyla belirlenir (ilk eklenen en önde). Formun fontu punto cinsindendir (`GraphicsUnit.Point`, `AutoScaleDimensions = 7F, 17F`). Kontroller dolu bir kaba eklenecekse önce hedef kap seçilip Toolbox'taki kontrole çift tıklanır.
- Analiz edilecek dosya üç yoldan gelir (liste, Gözat, sürükle-bırak) ve hepsi `AnalyzeAsync(filePath)` metoduna gider. Dışarıdan gelen dosyalar (Gözat, sürükle-bırak) önce `AnalyzeExternalFileAsync` içinde `IsSupported` ile kontrol edilir; desteklenmeyen dosyada kullanıcıya desteklenen türler listelenir ve WARN loglanır.
- OpenFileDialog filtresi `FileTypeOption.ToFileDialogFilter()` ile üretilir; dialog doküman klasöründe açılır.
- Sürükle-bırak olayları üst kaba iletilmediği için `EnableFileDrop(this)` ile formdaki tüm kontrollere bağlanır. `DragDrop` içinde MessageBox gösterilmeden önce `await Task.Yield()` çağrılır; böylece Explorer donmaz.
- Analiz sonuçları `IResultExporter` ile dışa aktarılır. Exporter'lar `ResultExporterBase`'den türer ve yalnızca `WriteFile` metodunu uygular (Template Method). Klasör oluşturma ve dosya sistemi hatalarını `ResultExportException`'a çevirme taban sınıftadır; `TargetPath` her zaman tam dosya yoludur. Yeni bir format için yalnızca yeni bir exporter sınıfı yazılır.
- `Export(result, outputFolder)` dosyayı verilen klasöre `ExportFileName.Create` ile üretilen otomatik adla yazar (ConsoleApp, klasör `FileAnalyzer:ExportFolder` ayarından). `ExportToFile(result, filePath)` dosyayı verilen tam yola yazar (WinForms, SaveFileDialog).
- Eski log dosyaları Serilog'un `retainedFileTimeLimit` özelliğiyle uygulama açılışında silinir. Gün sayısı `FileAnalyzer:LogRetentionDays` ayarından okunur (varsayılan 30). Logger Host'tan önce oluşturulduğu için bu değer `LoggingSetup` içinde doğrudan `appsettings.json`'dan okunur. `retainedFileCountLimit` kapatılmıştır; tek kural gün sayısıdır.

## Analiz kuralları

- Kelimeler Türkçe kültürle (`tr-TR`) küçük harfe çevrilir; `Kitap` ve `kitap` aynı kelimedir.
- Kesme işaretinden sonraki ek atılır (`Bursa'ya` → `bursa`).
- Sayılar ve bağlaçlar (stop words) kelime sayımına dahil edilmez. Bağlaç listesi `appsettings.json` içindeki `FileAnalyzer:StopWords` dizisinden okunur; liste yoksa veya boşsa `StopWords.Default` kullanılır.
- Kelime frekansları önce sayıya göre azalan, eşitlikte Türkçe alfabetik sıralanır.
- "Tekrar eden kelime", sayısı birden büyük olan kelimedir.
- Noktalama işareti, `char.IsPunctuation` için true dönen her karakterdir.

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

- `main` her zaman çalışır durumdadır. Her adım kısa ömürlü bir `feature/<konu>` branch'inde yapılır, pull request ile ("Create a merge commit") main'e birleştirilir ve branch silinir.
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
- [ ] Adım 9: Bonuslar (log temizliği, Excel export, FileSystemWatcher, ayarlar ekranı, çoklu seçim)
- [ ] Adım 10: README, ekran görüntüleri, teslim