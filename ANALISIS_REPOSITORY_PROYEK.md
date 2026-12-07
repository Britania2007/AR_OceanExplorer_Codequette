# Analisis Repository Proyek AR Ocean Explorer

> **Tujuan dokumen:** bahan faktual untuk penyusunan laporan akhir akademik. Analisis ini didasarkan pada file yang tersedia pada branch `main` saat pemeriksaan, termasuk source C#, scene Unity, konfigurasi proyek, aset dan data JSON. Tidak ada source code aplikasi yang diubah. Dokumen ini mendeskripsikan artefak repository; aplikasi tidak dijalankan atau diuji pada perangkat selama analisis ini.
>
> **Repository:** `Britania2007/AR_OceanExplorer_Codequette`  
> **Snapshot yang diperiksa:** commit `07240ffa54e89fc3da4c6752f9898bafba95c75b`  
> **Tanggal pemeriksaan:** 7 Desember 2026.

## Ringkasan Eksekutif

AR Ocean Explorer adalah proyek aplikasi edukasi Augmented Reality (AR) berbasis Unity untuk Android. Implementasi menggabungkan pelacakan image target menggunakan Vuforia, model 3D biota laut yang ditempatkan pada marker, materi informasi lokal dari JSON, interaksi rotasi/zoom model, dan kuis pilihan ganda. Antarmuka memiliki navigasi menu Home, Scanner, informasi biota, pemilih biota, preview model, detail, Tentang Aplikasi, kuis, dan hasil kuis.

Aplikasi tidak memakai backend atau database relasional. Informasi biota, kuis, dan konten Tentang disimpan sebagai aset JSON di `Assets/Resources`, dibaca melalui `Resources.Load` dan `JsonUtility`, lalu digunakan di memori selama aplikasi berjalan. Scene yang tercatat aktif untuk build adalah `Assets/Scenes/ScannerScene.unity`; `SampleScene` tidak aktif dalam daftar build. Keberadaan aset UI atau skrip tidak dengan sendirinya membuktikan setiap skenario berhasil dijalankan di perangkat; pengujian runtime perlu dilakukan terpisah.

## A. Identitas dan Gambaran Umum Proyek

| Aspek | Temuan berbasis repository |
|---|---|
| Nama proyek | **AR Ocean Explorer**; `ProjectSettings/ProjectSettings.asset` menetapkan `productName: AROceanExplorer`. Nama repository adalah `AR_OceanExplorer_Codequette`. |
| Tujuan | Aplikasi edukasi AR untuk mengenal biota laut, memahami ancaman terhadapnya, dan belajar menjaga ekosistem laut. Teks ini tercantum di `Assets/Resources/about_data.json` dan sejalan dengan implementasi model/informasi/kuis. |
| Latar belakang | Repository menunjukkan materi terkait pengenalan biota laut, ancaman, konservasi, serta SDG 14 / Life Below Water. Alasan atau data penelitian yang melatarbelakangi kebutuhan sistem secara lebih luas: **Tidak ditemukan dalam repository**. |
| Permasalahan | Implementasi diarahkan untuk memberikan media visual-interaktif guna melihat model biota dan membaca informasi edukatif. Pernyataan formal mengenai masalah pengguna/analisis kebutuhan: **Tidak ditemukan dalam repository**. |
| Solusi | Aplikasi mobile menampilkan model 3D pada image target, menyediakan lembar informasi biota dan detail konservasi, serta kuis edukasi lokal. |
| Target pengguna | Pengguna umum/pelajar yang ingin mempelajari biota laut; disebut sebagai aplikasi edukasi dan terdapat alur instruksi dalam `about_data.json`. Batas usia atau segmentasi pengguna formal: **Tidak ditemukan dalam repository**. |
| Platform dan jenis | Aplikasi Unity AR untuk Android. `about_data.json` menyebut “Versi 1.0 • Android”; `ProjectSettings/ProjectSettings.asset` memiliki identifier Android `com.codequette.aroceanexplorer`, minimum SDK 29, serta pengaturan Android. |
| Bahasa | C# untuk perilaku runtime/editor; JSON untuk data konten; YAML Unity untuk scene/settings/assets; XML untuk konfigurasi dataset Vuforia. |
| Mesin dan versi | Unity Editor `6000.3.28f1` pada `ProjectSettings/ProjectVersion.txt` (Unity 6). |
| AR | Vuforia Engine `11.4.4` tercantum di `Packages/manifest.json`; API `Vuforia` digunakan oleh skrip pelacakan. |
| UI dan render | Unity UI (uGUI), TextMesh Pro, Universal Render Pipeline (URP). Versi yang terdaftar: uGUI `2.0.0`, URP `17.3.0`. |
| Input dan XR | Input System `1.20.1`, XR Management `4.7.0`; build settings mengandung konfigurasi XR/ARCore. |
| Tools/aset yang dikreditkan | `about_data.json` menyebut Blender, Figma, Canva, Unity Editor, Vuforia, Poppins. Repo memuat model FBX, aset grafis dan font; penggunaan tools di luar artefak itu mengikuti keterangan kredit proyek. |
| Framework/pustaka lain | Unity Test Framework `1.6.0` terdaftar sebagai dependensi; tidak ditemukan suite pengujian proyek. Unity AI Navigation, Timeline, Visual Scripting dan paket lainnya juga tercantum pada manifest, tetapi keberadaan dependensi bukan bukti fitur terkait dipakai aplikasi. |

## B. Analisis Struktur Repository

### B.1 Struktur folder dan file utama

Berikut struktur yang relevan secara fungsional. File `.meta` Unity menyimpan metadata/GUID untuk aset dan folder; sebagian besar aset memiliki pasangan `.meta` yang tidak dirinci satu per satu.

```text
.
├── .gitattributes
├── .gitignore
├── .vsconfig
├── AROceanExplorer.slnx
├── Assembly-CSharp-Editor.csproj          # file proyek hasil generator Unity
├── Assembly-CSharp.csproj                 # file proyek hasil generator Unity
├── .utmp/                                 # artefak/cache build Android/CMake/Ninja
├── Assets/
│   ├── Editor/
│   │   ├── AROceanUIBuilder.cs
│   │   ├── Migration/AddVuforiaEnginePackage.cs
│   │   └── Vuforia/ImageTargetTextures/biota_test/*.jpg
│   ├── InputSystem_Actions.inputactions
│   ├── Markers/
│   │   ├── Clownfish.jpeg
│   │   └── OceanMarkerLibrary.asset
│   ├── Materials/                         # Mat_Clownfish.mat
│   ├── Models/                            # model FBX, material, tekstur
│   ├── Prefabs/                           # prefab biota laut
│   ├── Resources/
│   │   ├── VuforiaConfiguration.asset
│   │   ├── about_data.json
│   │   ├── biota_data.json
│   │   └── quiz_data.json
│   ├── Scenes/
│   │   ├── HomeScene.unity
│   │   ├── QuizScene.unity
│   │   ├── SampleScene.unity
│   │   └── ScannerScene.unity
│   ├── Scripts/
│   │   ├── AboutController.cs
│   │   ├── ARModelController.cs
│   │   ├── BiotaInfoManager.cs
│   │   ├── InformationController.cs
│   │   ├── MarkerBiotaLinker.cs
│   │   ├── MarkerTrackingManager.cs
│   │   ├── ModelTouchController.cs
│   │   ├── QuizManager.cs
│   │   └── UIManager.cs
│   ├── Settings/                          # URP dan Build Profile Android
│   ├── StreamingAssets/Vuforia/
│   │   ├── biota_test.dat
│   │   └── biota_test.xml
│   ├── TextMesh Pro/                       # font/resource/shader TMP
│   ├── Textures/                           # Atlas_Pirate.png
│   ├── TutorialInfo/                       # readme dan skrip template tutorial
│   ├── UI/
│   │   ├── 08_BiotaImages/                 # thumbnail biota
│   │   ├── Generated/                      # lokasi aset RoundedRect hasil editor tool
│   │   └── aset gambar UI, icon, frame, font Poppins dan varian ekspor desain
│   ├── XR/
│   └── _Recovery/
├── Packages/
│   ├── com.ptc.vuforia.engine-11.4.4.tgz
│   ├── manifest.json
│   └── packages-lock.json
├── ProjectSettings/
│   ├── EditorBuildSettings.asset
│   ├── ProjectSettings.asset
│   ├── ProjectVersion.txt
│   └── aset pengaturan Unity lainnya
└── QCAR/
    ├── lh
    └── somedata16
```

> Repository memiliki banyak aset gambar dan aset Unity biner/serialisasi; struktur di atas merangkum pohon folder serta file yang berperan langsung atau penting untuk memahami proyek. Folder `Assets/UI` berisi beragam ekspor/varian desain yang nama dan isinya tidak semuanya terkait runtime; detail daftar semua gambar bukan inventaris fungsi satu per satu.

### B.2 Fungsi folder dan file penting

| Lokasi | Fungsi dan hubungan sistem |
|---|---|
| `Assets/Scripts/` | Implementasi C# runtime utama: pelacakan marker, pemilihan/penempatan model, data informasi, halaman UI, kuis, interaksi model, dan konten Tentang. Ini pusat implementasi perilaku aplikasi. |
| `Assets/Editor/AROceanUIBuilder.cs` | Unity Editor utility pada menu `Tools > AR Ocean > Bangun UI`; membuat panel uGUI, menghubungkan referensi dan listener tombol. Ini tooling editor, bukan UI generator saat aplikasi berjalan. Dapat mengubah scene/aset ketika operator menjalankannya di Unity; tidak dijalankan sebagai bagian dari runtime. |
| `Assets/Editor/Migration/AddVuforiaEnginePackage.cs` | Editor script untuk membantu memasukkan/memperbarui paket Vuforia dan dependensi dari tarball. |
| `Assets/Resources/biota_data.json` | Data 10 entri biota, dipetakan `BiotaInfoManager` lalu ditampilkan `InformationController`. |
| `Assets/Resources/quiz_data.json` | Sepuluh soal pilihan ganda dan kunci/pembahasan, dibaca `QuizManager`. |
| `Assets/Resources/about_data.json` | Versi, deskripsi, petunjuk pemakaian, tim, teknologi dan kredit, dibaca `AboutController`. |
| `Assets/Models/` dan `Assets/Prefabs/` | Model 3D dan prefab yang ditata untuk digunakan sebagai anak `MarineLifeContainer` di scene scanner. Terdapat aset untuk Clownfish, SeaTurtle, Dolphin, Octopus, Starfish, Jellyfish, Stingray, ReefShark, Seahorse, dan CoralReef. |
| `Assets/Markers/`, `Assets/StreamingAssets/Vuforia/`, `Assets/Editor/Vuforia/ImageTargetTextures/` | Aset gambar/metadata marker, library referensi, dan data dataset Vuforia. `biota_test.xml` mendeskripsikan 11 image target (10 biota dan satu target umum bernama `general_vuforia_rgb`). |
| `Assets/Scenes/ScannerScene.unity` | Scene yang enabled untuk build. Memuat komponen dan hierarki aplikasi utama, termasuk UI serta container model. |
| Scene `HomeScene`, `QuizScene`, `SampleScene` | Scene Unity yang ada dalam repository, tetapi bukan scene runtime terpisah dalam build settings yang teramati. `HomeScene` dan `QuizScene` pada file yang diperiksa tampak scene template dengan kamera/lampu; UI Home/Quiz justru merupakan panel pada ScannerScene. |
| `Assets/Settings/` | Profil build Android dan pengaturan URP mobile/PC, renderer dan volume. |
| `Assets/TextMesh Pro/` | Font Liberation Sans, resource dan shader TMP. UI builder juga merujuk font Poppins di `Assets/UI`. |
| `Packages/manifest.json` | Deklarasi dependensi Unity, termasuk Vuforia, Input System, URP, uGUI, XR Management dan Test Framework. |
| `Packages/packages-lock.json` | Versi hasil resolusi dependensi beserta sumber/dependensi transitive. |
| `ProjectSettings/` | Versi Unity, daftar scene build, player settings Android, input, grafis, paket, dan konfigurasi proyek. |
| `.utmp/` | Artefak sementara build native Android (antara lain CMake, Ninja, `armeabi-v7a` dan `arm64-v8a`). Bukan source runtime yang ditulis tim. Kehadirannya tidak membuktikan APK final tersimpan di repo. |
| `QCAR/` | File bernama `lh` dan `somedata16`; peran aplikasi spesifiknya **Tidak ditemukan dalam repository**. |
| `.gitattributes`, `.gitignore`, `.vsconfig`, `*.slnx`, `*.csproj` | Konfigurasi Git/IDE serta project files untuk membuka kode Unity di IDE. `*.csproj` menyatakan dirinya file generated Unity; bukan sumber utama perilaku aplikasi. |
| `Assets/TutorialInfo/` dan `Assets/Readme.asset` | Materi/template tutorial Unity; bukan modul fungsional biota yang ditemukan. |

### B.3 Aset konten yang penting

- `Assets/Models/`: `clownfishh.fbx`, `SeaTurtle.fbx`, `Dolphin.fbx`, `Octopus.fbx`, `Starfish.fbx`, `Jellyfish.fbx`, `Stingray.fbx`, `ReefShark.fbx`, `Seahorse.fbx`, `CoralReef.fbx`, serta material/tekstur terkait.
- `Assets/Prefabs/`: prefab dengan nama sesuai 10 model di atas.
- `Assets/UI/08_BiotaImages/`: gambar thumbnail biota. `InformationController` menerima array thumbnail 10 item; UI builder mencari gambar berakhiran/pola `_img` dengan kunci nama.
- `Assets/StreamingAssets/Vuforia/biota_test.xml`: mendata `general_vuforia_rgb`, sembilan nama biota selain target Clownfish dengan variasi nama normal, dan `clownfish_vuforia`; ukuran image target 0,2 m, kecuali Clownfish 0,1 m.
- `Assets/Markers/OceanMarkerLibrary.asset`: asset bertipe `XRReferenceImageLibrary`; serialisasi yang terlihat menunjukkan entri `01_Clownfish`. Jangan menyamakan asset library XR ini begitu saja dengan seluruh target yang didefinisikan dalam file dataset Vuforia.

## C. Analisis Fitur dan Fungsionalitas

Tabel berikut membedakan implementasi kode/config yang ditemukan dari asumsi hasil uji runtime.

| Fitur | Tujuan dan proses | Input → output | File/komponen dan keterhubungan |
|---|---|---|---|
| Pemindaian image target & penetapan anchor | Mencari `ImageTargetBehaviour`, menilai status target, memilih marker valid pertama sebagai `ActiveAnchor`; anchor dipertahankan hingga hilang melewati grace period. | Status Vuforia (`TRACKED`, opsional `EXTENDED_TRACKED`) → event `AnchorSet`, validitas, dan pelepasan anchor. | `MarkerTrackingManager.cs`; event dipakai `ARModelController`, `MarkerBiotaLinker`, dan `UIManager`. |
| Toleransi kehilangan tracking | Ketika target aktif tidak valid, model/UI diberi sinyal hilang segera; setelah `lostGraceSeconds` (default 1,5 s) anchor dibersihkan, lalu marker valid lain dapat dipilih. | Perubahan status target + waktu → banner/visibilitas model dan kemungkinan anchor baru. | `MarkerTrackingManager.cs`, `ARModelController.cs`, `UIManager.cs`. |
| Hubungan marker dengan biota | Nama target yang dimulai `ImageTarget_` diubah menjadi key model. Target `general` mengosongkan pilihan; marker sama mempertahankan pilihan pengguna. | Nama GameObject anchor → pemilihan key/biota atau pilihan kosong. | `MarkerBiotaLinker.cs` mengirim perintah ke `ARModelController.cs`. |
| Menampilkan satu model 3D pada marker | Anak `MarineLifeContainer` dicatat sebagai model, semua dimatikan di awal, container di-parent ke anchor dan hanya model terpilih diaktifkan ketika tracking valid. | Anchor valid + pilihan biota → satu model 3D mengikuti posisi marker. | `ARModelController.cs`, `Assets/Prefabs/`, `ScannerScene.unity`. |
| Pemilihan/ganti biota | Pilih menurut nama atau indeks; urutan resmi 10 biota. Pemilih UI menampilkan 10 kartu, klik kartu memilih model lalu menutup panel. | Klik kartu/indeks atau nama → model dan data biota terpilih. | `ARModelController.ShowBiota`, `ShowBiotaByIndex`; `UIManager.OpenPicker`; tombol dikabelkan oleh scene/editor builder. |
| Informasi biota | Data lokal memuat nama Indonesia/ilmiah, kategori, deskripsi, habitat, fakta, ancaman, tindakan perlindungan, status IUCN dan sumber. | Key biota terpilih → teks, thumbnail, overlay dan halaman detail. | `biota_data.json`, `BiotaInfoManager.GetInfo`, `InformationController.Refresh` dan `BuildDetail`. |
| Preview/manipulasi model | Geser satu jari/drag untuk rotasi; pinch dua jari atau scroll mouse untuk zoom; tombol reset mengembalikan pose awal yang tersimpan. | Pointer/touch dan input scroll → rotasi/skala model aktif. | `ModelTouchController.cs`; target model berasal dari `ARModelController.ActiveModel`; area sentuh berada di bawah panel supaya tombol tetap diutamakan. |
| UI navigasi | Mengelola status halaman, scanner, overlay informasi, picker, preview, detail, tentang, kuis dan hasil; layar kamera/model berbeda dari layar konten penuh. | Tekan tombol/event tracking → panel yang aktif dan tampilan status. | `UIManager.cs`, panel pada `ScannerScene.unity`, wiring listener di `AROceanUIBuilder.cs`. |
| Status scanner | Mengubah sprite frame/chip saat mencari atau marker ditemukan; setelah jeda default 0,8 detik berpindah ke info overlay. Menampilkan banner saat marker hilang pada halaman kamera yang menampilkan model. | Event anchor/validitas → visual scanner/banner. | `UIManager.FoundThenInfo`, `SetScannerVisual`, `Apply`; aset `Assets/UI/`. |
| Ocean Quiz | Memuat soal JSON, menampilkan pilihan, menandai jawaban benar/salah, memberi pembahasan, berpindah soal, lalu menampilkan skor dan ringkasan. | Pilihan indeks A–D → feedback; total jawaban benar → skor persentase dan jumlah benar/salah. | `QuizManager.cs`, `quiz_data.json`; `UIManager` berpindah ke hasil ketika event `Finished`. |
| Tentang aplikasi dan kredit | Merender deskripsi, SDG 14, petunjuk, tim, teknologi, aset eksternal/dibuat tim/pustaka dari JSON saat halaman aktif. | `about_data.json` → teks scrollable. | `AboutController.cs`, `UIManager.GoAbout`, scene panel About. |
| Keluar aplikasi | Keluar dari Play Mode di Editor dan memanggil `Application.Quit()` pada aplikasi. | Klik tombol → permintaan keluar. | `UIManager.QuitApp`; tombol dibuat/dihubungkan oleh UI builder. |
| Fitur ganti anchor secara sengaja | `MarkerTrackingManager.SwitchAnchor()` memilih marker valid selain anchor saat ini. Fungsi tersedia di kode; komentar UI menyebut belum dipasang ke tombol. | Panggilan fungsi → anchor diganti bila ada marker lain. | `MarkerTrackingManager.cs`; `UIManager.SwitchAnchor()` meneruskan panggilan, tetapi koneksi tombol aktual tidak dibuktikan. |

**Data biota yang tercantum:** ikan badut, penyu hijau, lumba-lumba hidung botol, gurita, bintang laut, ubur-ubur, pari bintik biru, hiu sirip hitam, kuda laut kuning, dan terumbu karang. Nama key/model digunakan untuk mencocokkan marker/model dengan JSON.

**Batas klaim:** code dan scene menunjukkan rancangan implementasi serta konfigurasi. Tanpa menjalankan build, dokumen ini tidak mengklaim bahwa kamera, lisensi/konfigurasi Vuforia, izin perangkat, semua marker fisik, atau performa telah terverifikasi di setiap perangkat.

## D. Analisis Arsitektur dan Alur Sistem

### D.1 Arsitektur

Arsitektur adalah aplikasi Unity client-side, berbasis komponen `MonoBehaviour` dan scene. Tidak ditemukan layanan backend, API aplikasi, autentikasi pengguna, atau database server. Input kamera dan pelacakan image target ditangani Vuforia; presentasi/UI menggunakan uGUI dan TextMesh Pro; data konten dibaca lokal dari JSON Unity Resources.

```mermaid
flowchart LR
    User[Pengguna] --> UI[UIManager / UI uGUI]
    Camera[Kamera perangkat] --> Vuforia[Vuforia Engine]
    Targets[Image Target / dataset] --> Vuforia
    Vuforia --> Tracking[MarkerTrackingManager]
    Tracking --> Linker[MarkerBiotaLinker]
    Linker --> Model[ARModelController]
    Tracking --> Model
    Model --> Prefabs[Prefab model 3D]
    Model --> Touch[ModelTouchController]
    Touch --> Model
    UI --> Model
    BioJSON[(biota_data.json)] --> BioMgr[BiotaInfoManager]
    BioMgr --> Info[InformationController]
    Model --> Info
    Info --> UI
    QuizJSON[(quiz_data.json)] --> Quiz[QuizManager]
    UI --> Quiz
    Quiz --> UI
    AboutJSON[(about_data.json)] --> About[AboutController]
    UI --> About
```

Diagram ini menunjukkan hubungan berdasarkan script, bukan bukti bahwa seluruh kemungkinan perangkat telah diuji. Data JSON merupakan aset yang dibundel bersama proyek dan dibaca lokal; tidak ada jalur pemanggilan endpoint web untuk mengambil konten. URL pada kolom `sumber` biota adalah referensi bibliografis yang ditampilkan sebagai teks, bukan bukti integrasi API.

### D.2 Alur aplikasi dan data

```mermaid
flowchart TD
    A[App membuka ScannerScene] --> B[UIManager menampilkan Home]
    B -->|Mulai Eksplorasi| C[Halaman Scan]
    C --> D{Vuforia mendeteksi marker TRACKED?}
    D -->|Tidak| C
    D -->|Ya| E[MarkerTrackingManager menetapkan ActiveAnchor]
    E --> F[MarkerBiotaLinker membaca nama marker]
    F --> G{Marker General?}
    G -->|Ya| H[Pilihan biota dikosongkan]
    G -->|Tidak| I[Biota dari nama marker dipilih]
    H --> J[ARModelController re-parent container ke target]
    I --> J
    J --> K[Model terlihat bila anchor valid]
    K --> L[InformationController mengambil JSON dan memperbarui UI]
    L --> M{Interaksi}
    M -->|Pilih biota| N[Picker: pilih salah satu dari 10 biota]
    N --> K
    M -->|Preview| O[Rotasi/zoom/reset model]
    O --> K
    M -->|Detail| P[Tampilkan ancaman, tindakan, status, sumber]
    M -->|Kembali ke scanner| C
    K --> Q{Tracking hilang?}
    Q -->|Sementara| R[Model disembunyikan; pilihan dipertahankan]
    R -->|Tracking kembali| K
    Q -->|Melewati grace period| C
    B -->|Ocean Quiz| S[QuizManager membaca quiz_data.json]
    S --> T[Pilih jawaban → feedback → lanjut]
    T -->|Soal terakhir| U[Hitung dan tampilkan hasil]
    B -->|Tentang| V[AboutController membaca about_data.json]
```

### D.3 Hubungan komponen

- **Vuforia → tracking:** `MarkerTrackingManager.Start()` mencari `ImageTargetBehaviour` saja dan berlangganan `OnTargetStatusChanged`.
- **Tracking → model:** event `AnchorSet`, `AnchorCleared`, dan `AnchorValidityChanged` digunakan `ARModelController` untuk parent container dan mengatur visibilitas.
- **Tracking → pilihan biota:** `MarkerBiotaLinker` menentukan biota berdasarkan nama GameObject marker.
- **Pilihan biota → data/info:** `ARModelController.SelectionChanged` memicu `InformationController.Refresh`; `BiotaInfoManager` menyediakan lookup berdasarkan key.
- **UI → kuis:** `UIManager.GoQuiz()` memanggil `StartQuiz`; event `Finished` meminta UIManager membuka halaman hasil.
- **UI → interaksi model:** tombol preview/reset dan `ModelTouchArea` menggunakan `ModelTouchController`.
- **Backend/database/API:** **Tidak ditemukan dalam repository**.

## E. Analisis Implementasi Kode

### E.1 Class dan prosedur penting

| File / class | Fungsi penting dan teknik |
|---|---|
| `Assets/Scripts/MarkerTrackingManager.cs` — `MarkerTrackingManager : MonoBehaviour` | `Start()` mengumpulkan `ImageTargetBehaviour`, `OnTargetStatusChanged()` menentukan validitas dan menetapkan anchor, `Update()` menjalankan timer grace period, `SetAnchor()`/`ClearAnchor()` mengubah state dan mengirim event, `SwitchAnchor()` dan `ReleaseAnchor()` menyediakan pergantian/pelepasan. Menggunakan `Dictionary<ObserverBehaviour,bool>` untuk status target. Default grace period 1,5 detik; default `allowExtendedTracked=false`. |
| `Assets/Scripts/ARModelController.cs` — `ARModelController : MonoBehaviour` | `Awake()` mendaftarkan anak container ke dictionary dan mematikannya; `Start()` berlangganan event tracking; `OnAnchorSet()` memindahkan container dan reset transform; `ShowBiota()`, `ShowBiotaByIndex()`, `ClearSelection()` memperbarui pilihan; `Refresh()` menjaga hanya satu model aktif dan mensyaratkan anchor valid; `EnsureRenderersEnabled()` mengaktifkan renderer anak. `Normalize()` mengakomodasi variasi ejaan `Stringray`/`Stingray`. Ada `previewIndex` untuk uji di Inspector saat Play Mode. |
| `Assets/Scripts/MarkerBiotaLinker.cs` — `MarkerBiotaLinker : MonoBehaviour` | `OnAnchorSet()` mengubah nama target seperti `ImageTarget_Dolphin` menjadi key Dolphin; nama `General` mengosongkan seleksi. Mengabaikan event marker yang sama agar pilihan pengguna tidak ditimpa saat tracking pulih. |
| `Assets/Scripts/BiotaInfoManager.cs` — `BiotaInfo`, `BiotaInfoList`, `BiotaInfoManager` | Model data serializable; `Awake()` membaca `Resources/biota_data`, parse memakai `JsonUtility`, dan membuat dictionary key-normalized; `GetInfo()` lookup data. Validasi keberadaan asset dan `items` menghasilkan `Debug.LogError`. |
| `Assets/Scripts/InformationController.cs` — `InformationController` | `Refresh()` mengambil nama biota aktif dan data JSON, memperbarui teks UI/thumbnail; `ShowEmpty()` menampilkan status belum ada biota; `BuildDetail()` menyusun teks ancaman, cara melindungi, status IUCN dan sumber; `SplitSentences()` membagi langkah perlindungan; `ScrollToTop()` menata ulang layout dan mengembalikan scroll ke awal. |
| `Assets/Scripts/ModelTouchController.cs` — `ModelTouchController` | Mengimplementasikan `IPointerDownHandler`, `IPointerUpHandler`, `IDragHandler`, `IScrollHandler`. `Rotate()` memakai sumbu kamera dan pusat bounds gabungan Renderer; `Pinch()` menghitung jarak dua pointer; `ApplyScale()` membatasi rasio skala 0,5–3 kali; `ResetModel()` mengembalikan transform awal yang dicatat oleh `EnsurePose()`. |
| `Assets/Scripts/UIManager.cs` — `UIManager` | State machine enum `Page`; `GoHome`, `GoScan`, `GoInfo`, `GoPreview`, `GoDetail`, `GoAbout`, `GoQuiz` dan lainnya beralih halaman; `FoundThenInfo()` menunggu jeda sebelum info; `Apply()` memilih panel/banner/area sentuh sesuai state; `QuitApp()` menangani Editor dan runtime. |
| `Assets/Scripts/QuizManager.cs` — `QuizItem`, `QuizList`, `QuizManager` | `LoadItems()` membaca JSON; `StartQuiz()` reset kuis; `ShowQuestion()` memuat soal dan mengatur pilihan/progress; `Answer()` mencegah menjawab ganda, menentukan indeks kunci A–D, mengubah warna baris dan menampilkan pembahasan; `Next()` berpindah soal; `Finish()` menghitung skor dan mengirim event selesai. Skor dihitung `correct * 100 / total`. |
| `Assets/Scripts/AboutController.cs` — `AboutData`, `AboutController` | `OnEnable()` membaca JSON, membangun teks terformat untuk halaman Tentang dan mengatur scroll ke atas. `AboutData` mendefinisikan field versi/deskripsi/SDG/petunjuk/tim/kredit. |
| `Assets/Editor/AROceanUIBuilder.cs` — `AROceanUIBuilder` | Menu Unity Editor `Tools/AR Ocean/Bangun UI`; `Build()` membuat panel, Canvas Screen Space Overlay, scaler resolusi referensi 1080×1920, menghubungkan komponen lewat `SerializedObject`, dan mendaftarkan listener tombol. Menggunakan aset di `Assets/UI` dan mencari font/thumbnail. Ini alat authoring, bukan controller runtime. |
| `Assets/Editor/Migration/AddVuforiaEnginePackage.cs` — `AddVuforiaEnginePackage` | Kode editor `[InitializeOnLoad]` untuk memeriksa/memindah tarball paket Vuforia dan dependensi serta memperbarui manifest. Bukan logika pelacakan saat aplikasi digunakan. |

### E.2 Algoritma dan pengolahan data

1. **Pemilihan anchor:** target yang statusnya `TRACKED` dianggap valid; bila tidak ada anchor, target valid pertama menjadi anchor. Anchor yang sudah dipilih mengunci perebutan oleh target lain. Jika target hilang, `IsAnchorValid` berubah menjadi false dan penghitung waktu berjalan; setelah durasi grace, anchor dilepas dan target valid lain dapat diambil.
2. **Pemetaan marker-model:** nama marker diubah melalui penghapusan awalan `ImageTarget_`, lalu dicocokkan tanpa sensitivitas kapitalisasi oleh `ARModelController`. Normalisasi mengakomodasi salah eja `Stringray` pada aset marker.
3. **Lookup informasi:** JSON di-deserialisasi menjadi array `BiotaInfo`, kemudian disimpan dalam dictionary berdasar key yang dihilangkan spasinya dan diubah ke huruf kecil. Pencarian melalui `GetInfo`.
4. **Manipulasi 3D:** rotasi dihitung dari delta pointer terhadap sumbu atas/kanan kamera; pusat rotasi berdasarkan bounds renderers; zoom pinch memakai rasio jarak frame sekarang terhadap sebelumnya; skala dibatasi.
5. **Penilaian kuis:** kunci huruf dikonversi ke indeks 0–3; pilihan benar menambah counter; hasil akhir persentase benar dan total jawaban benar/salah dihitung saat soal terakhir.
6. **Penyusunan konten:** data dipisahkan dari kode sehingga teks dapat diedit pada JSON tanpa mengubah skrip, selama struktur field tetap sesuai class serializable.

### E.3 Validasi, error handling dan keamanan

- **Validasi yang ditemukan:** penolakan index biota di luar 0–9; pencarian biota yang tidak terdaftar menghasilkan warning; key kosong pada `GetInfo()` menghasilkan `null`; JSON/asset informasi yang hilang atau tidak punya `items` menghasilkan pesan error; kuis tidak mengizinkan jawaban kedua sebelum soal berganti; `Next()` tidak berjalan sebelum jawaban diberikan; input pointer model diabaikan jika tidak ada model aktif.
- **Batas validasi:** parser kuis mengecek keberadaan file, tetapi tidak memvalidasi secara lengkap null `QuizList`, bentuk setiap pilihan, panjang kunci, konsistensi jumlah array tombol, atau nilai soal sebelum mengindeks data. Kode aplikasi tidak menunjukkan pemulihan menyeluruh untuk JSON yang malformed. Kegagalan parsing/struktur perlu diuji.
- **Penanganan kesalahan:** pesan `Debug.LogError`/`Debug.LogWarning` digunakan terutama untuk referensi atau asset yang hilang, pilihan tidak dikenal dan keadaan scanner. Tidak tampak sistem logging eksternal/crash reporting buatan proyek.
- **Keamanan:** **Tidak ditemukan dalam repository** mekanisme akun, otorisasi, enkripsi data pengguna, validasi server atau penyimpanan kredensial. Karena konten yang terlihat disimpan lokal dan aplikasi tidak menunjukkan backend, keamanan jaringan/backend tidak dapat dinilai dari source ini. `ProjectSettings` menunjukkan permission internet dipaksa dan konfigurasi analytics Unity aktif di player settings; tidak ditemukan kode aplikasi yang mengirim data pribadi atau pemanggilan API khusus. Dampak konfigurasi engine tersebut perlu dikaji terpisah jika menjadi fokus laporan keamanan.

## F. Analisis Database dan Pengelolaan Data

Tidak ditemukan database relasional maupun database server. Mekanisme penyimpanan aktual adalah **aset statis lokal**:

| File data | Bentuk data | Pembaca | Penggunaan |
|---|---|---|---|
| `Assets/Resources/biota_data.json` | Objek root `items`, berisi 10 objek dengan `key`, nama Indonesia/ilmiah, kategori, deskripsi, habitat, fakta, ancaman, cara perlindungan, status IUCN dan sumber. Nilai berupa string; root `items` berupa array. | `BiotaInfoManager.Awake()` (`Resources.Load<TextAsset>`, `JsonUtility.FromJson`). | Lookup berdasarkan key, ditampilkan di overlay dan detail. |
| `Assets/Resources/quiz_data.json` | Root `items`, 10 objek dengan `no` (angka), `pertanyaan` (string), `pilihan` (array string), `kunci` dan `penjelasan` (string). | `QuizManager.LoadItems()`. | Soal, jawaban, feedback dan perhitungan skor. |
| `Assets/Resources/about_data.json` | Field string untuk versi/deskripsi/SDG/tim/teknologi dan array string untuk petunjuk, anggota, serta kredit. | `AboutController.OnEnable()`. | Konten halaman Tentang/kredit. |

Tidak ada proses CRUD terhadap data sumber pada aplikasi runtime. Aplikasi membaca data; kode yang diperiksa tidak menambah, mengubah, menghapus atau menyinkronkan record ke tempat lain. Pilihan biota, jawaban, skor dan state UI disimpan sebagai state objek di memori selama sesi; penyimpanan progres permanen setelah aplikasi ditutup **Tidak ditemukan dalam repository**. JSON bukan tabel database dan tidak memiliki relasi database formal. Relasi konten dilakukan melalui string `key` yang cocok dengan nama model/marker.

## G. Analisis Antarmuka Pengguna (UI/UX)

### G.1 Halaman dan navigasi yang direpresentasikan

| Halaman/panel | Tujuan/interaksi | Bukti utama |
|---|---|---|
| Home | Mulai eksplorasi, buka kuis, buka Tentang, keluar. | `UIManager.Page.Home`; `AROceanUIBuilder.BuildHome`; `ScannerScene.unity`. |
| Scan Marker | Instruksi arahkan kamera ke marker, bingkai dan status mencari/terdeteksi. | `UIManager.GoScan`, `FoundThenInfo`, `SetScannerVisual`; `BuildScan`. |
| Info Overlay | Thumbnail, nomor urut, nama lokal/ilmiah, kategori, deskripsi, habitat, fakta; tombol model, detail, ganti biota, kembali scanner. | `InformationController`; `BuildInfo`. |
| Picker/Ganti Biota | Grid 10 kartu thumbnail/nama; menampilkan lembar informasi di bawah panel pilihan. | `UIManager.OpenPicker`; `BuildPicker`; callback tombol `ShowBiotaByIndex`. |
| Preview 3D | Nama biota, petunjuk gestur, tombol reset dan tutup. Kamera AR/model tetap berada di belakang UI. | `ModelTouchController`; `UIManager.GoPreview`; `BuildPreview`. |
| Informasi Selengkapnya | Ancaman, langkah melindungi, status IUCN jika tersedia dan sumber; konten scroll. | `InformationController.BuildDetail`; `BuildDetail`. |
| Tentang Aplikasi | Deskripsi, SDG 14, cara penggunaan, tim, teknologi dan kredit; scroll. | `AboutController`; `BuildAbout`. |
| Ocean Quiz | Progress, pertanyaan, empat opsi, feedback/pembahasan dan tombol lanjut. | `QuizManager`; `BuildQuiz`. |
| Hasil Kuis | Skor, ringkasan jawaban benar/salah, ulang kuis atau kembali Home. | `QuizManager.Finish`; `BuildResult`. |
| Banner tracking hilang | Pesan agar kamera diarahkan kembali ke marker di halaman yang membutuhkan model. | `UIManager.Apply`; `BuildLost`. |

### G.2 Konsistensi dan responsivitas

- UI builder menetapkan Canvas `Screen Space - Overlay`, `CanvasScaler.ScaleWithScreenSize`, referensi 1080×1920, mode match width/height dan `matchWidthOrHeight = 0` (cocokkan lebar). Kode memberi dasar adaptasi skala tampilan mobile, tetapi tidak ada hasil uji pada berbagai rasio layar/perangkat.
- Palet dan tipografi yang dinyatakan builder memakai warna navy/cyan/coral serta Poppins bila TMP Font Asset ditemukan. Aset UI memuat Poppins Regular/Bold SDF dan gambar komponen desain. Jika font regular tidak ada, builder mencatat peringatan dan memakai font bawaan.
- Halaman kamera/AR menggunakan Canvas overlay sehingga UI tidak mengikuti transform marker. Area sentuh ditempatkan di belakang panel agar interaksi tombol diutamakan.
- Kemudahan penggunaan didukung label tombol, instruksi scanner, feedback kuis, banner kehilangan tracking dan alur kembali. Evaluasi usability formal, aksesibilitas pengguna, keterbacaan hasil di perangkat, dan uji responsivitas nyata: **Tidak ditemukan dalam repository**.

## H. Analisis Pengujian Sistem

### H.1 Pengujian yang tersedia

- Dependensi `com.unity.test-framework` versi `1.6.0` ada di `Packages/manifest.json` dan `ProjectSettings` menonaktifkan `playModeTestRunnerEnabled` pada setting yang terlihat.
- Tidak ditemukan direktori test proyek atau file test `*Tests.cs` dalam pohon Assets yang diperiksa. Tidak ditemukan laporan hasil unit, integration, blackbox atau uji pengguna.
- `previewIndex` pada `ARModelController` adalah fasilitas preview manual saat Play Mode, bukan suite test otomatis.
- Log error/warning runtime bukan hasil pengujian formal.

**Kesimpulan:** test framework tersedia sebagai package, tetapi kode/dokumentasi skenario pengujian dan hasilnya **Tidak ditemukan dalam repository**. Tidak ada klaim bahwa fitur lulus uji.

### H.2 Rekomendasi skenario pengujian

| Jenis | Skenario yang disarankan | Hasil yang diharapkan untuk diverifikasi |
|---|---|---|
| Unit: data biota | Jalankan `BiotaInfoManager` dengan file valid, file hilang, JSON malformed, `items` kosong, key tidak ditemukan, perbedaan kapitalisasi dan ejaan `Stringray`. | Dictionary berisi data yang benar atau kegagalan dicatat tanpa crash; normalisasi key konsisten. |
| Unit: navigasi UI | Verifikasi setiap fungsi `Go*` dan panel yang semestinya aktif, termasuk close picker, kembali ke info, dan kembali Home. | Satu halaman sesuai state aktif; banner dan touch area hanya muncul pada kondisi yang tepat. |
| Unit: quiz | Uji kunci A–D, pilihan benar/salah, jawaban ganda, tombol Next sebelum menjawab, soal terakhir, ulang kuis, data kosong/malformed. | Feedback dan counter tepat; state jawaban terkunci; skor cocok dengan jumlah benar. |
| Integration: AR tracking | Uji target dikenal, target umum, beberapa marker terlihat, target hilang/kembali sebelum grace period, kembali setelah grace period, dan marker alternatif masih terlihat. | Anchor stabil, model mengikuti marker, hilang/pulih sesuai aturan, biota marker tepat, pergantian anchor sesuai ketentuan. |
| Integration: model/UI/data | Pilih marker dan tiap kartu biota; periksa prefab, thumbnail, nama dan informasi yang cocok. | Hanya model terpilih terlihat; data/kartu tidak tertukar; tidak ada missing reference. |
| Fungsional: sentuhan | Satu jari rotasi; dua jari pinch in/out; zoom lewat mouse; reset; menyentuh tombol UI di atas touch area. | Rotasi/zoom terasa sesuai, skala tidak keluar batas, reset mengembalikan transform, tombol dapat dipakai. |
| Blackbox perangkat | Instal build Android yang benar, cek izin kamera, kondisi kamera ditolak, pencahayaan/jarak/kemiringan marker, perangkat tanpa dukungan yang diperlukan. | Aplikasi memberi status/perilaku yang dapat dipahami; kendala dan batas perangkat teridentifikasi. |
| UI/kompatibilitas | Uji rasio/aspek/ukuran layar berbeda, orientasi, safe area, teks panjang, scroll, dan aksesibilitas kontras. | Tidak ada clipping/overlap; layout dan teks tetap dapat dibaca/dioperasikan. |
| Build/regresi | Buka proyek pada versi Unity yang dikunci, resolve package, build Android, cek semua scene dan aset Vuforia. | Build dapat dibuat, scene aktif tepat, tidak ada package/import/reference error. |

## I. Evaluasi Proyek

### I.1 Kelebihan

1. Pembagian tanggung jawab cukup jelas melalui controller khusus untuk tracking, model, UI, informasi, kuis dan konten Tentang.
2. Konten informatif dipisah ke JSON; pembaruan teks dasar tidak memerlukan perubahan logika C#.
3. Siklus kehilangan tracking dipikirkan: model langsung disembunyikan, pilihan dipertahankan, dan ada grace period sebelum anchor dilepas.
4. Menyediakan pengalaman edukasi yang lebih dari sekadar model: data habitat/ancaman/konservasi, status yang tersedia, sumber, dan kuis dengan pembahasan.
5. Mendukung sentuhan langsung untuk rotasi/zoom serta reset; model hanya tampil satu pada satu waktu sesuai pilihan.
6. Ada tooling editor untuk membuat ulang UI dan melakukan wiring komponen, serta asset/build configuration Android dan Vuforia dalam repository.

### I.2 Keterbatasan dan risiko yang terlihat

1. Tidak ada test otomatis atau hasil test dokumentatif; perilaku AR, UI dan build Android belum dapat dianggap terverifikasi dari repository saja.
2. Sistem bergantung pada nama GameObject target, prefab, key JSON, urutan resmi biota dan array thumbnail yang cocok. Perubahan nama tanpa memperbarui seluruh pasangan dapat memutus pemetaan.
3. Validasi struktur konten terutama menangani file hilang dan beberapa kondisi sederhana. JSON salah format/field null/array tidak konsisten berpotensi menimbulkan kegagalan runtime, khususnya saat membaca kunci/pilihan quiz.
4. Daftar scene build mengaktifkan `ScannerScene` dan menonaktifkan `SampleScene`. `HomeScene`/`QuizScene` hadir tetapi tampak bukan scene terpisah yang digunakan di build; alur menu dan kuis ada sebagai panel dalam ScannerScene. Ini penting untuk dokumentasi dan konfigurasi build.
5. Asset `OceanMarkerLibrary.asset` yang terlihat hanya menunjukkan satu entri referensi, sedangkan file XML Vuforia mencantumkan 11 target. Relasi aktif antara kedua mekanisme tidak boleh diasumsikan; konfigurasi runtime aktual perlu diverifikasi di Unity/Vuforia.
6. Metode `SwitchAnchor()` tersedia tetapi komentar menyebut belum terpasang ke tombol; kontrol pengguna atas pergantian anchor secara eksplisit belum terbukti dari wiring.
7. `Assets/UI` menyimpan banyak variasi/ekspor aset. Peran setiap gambar yang tidak direferensikan oleh builder/scene tidak selalu dapat ditentukan hanya dari nama file.
8. File `.utmp` berisi artefak build yang umumnya dihasilkan; dapat menambah noise/versioning dan tidak menggantikan deliverable aplikasi final.
9. Tidak ada backend, sinkronisasi konten, akun, penyimpanan progres kuis persisten atau CRUD runtime yang ditemukan. Aplikasi beroperasi pada konten lokal yang dibundel.
10. Klaim minimum versi perangkat, jangkauan target, stabilitas, kualitas materi, dan usability perlu dipastikan melalui build dan pengujian langsung.

### I.3 Status fitur

**Terimplementasi pada source/config:** pemindaian berbasis event Vuforia, pemilihan anchor, relasi marker-biota, menampilkan model prefab, menjaga visibilitas berdasarkan validitas tracking, pilihan biota, informasi JSON, UI panel, rotasi/zoom/reset, kuis JSON dengan penilaian, halaman Tentang, dan keluar aplikasi.

**Belum dapat diklaim terbukti berjalan:** keberhasilan build/instalasi dan runtime pada perangkat tertentu, akurasi deteksi marker di kondisi nyata, pemenuhan seluruh target pada setiap build, serta kualitas usability. Bukti hasil pengujian: **Tidak ditemukan dalam repository**.

**Tidak ditemukan sebagai implementasi:** backend/API aplikasi, database, login, penyimpanan progres permanen, multiplayer, analitik hasil kuis buatan proyek, atau sistem manajemen konten runtime. Dependensi yang tersedia tidak cukup untuk menyatakan fitur-fitur tersebut telah dibuat.

### I.4 Potensi pengembangan

- Membuat unit dan integration test untuk normalisasi key, pembacaan JSON, alur quiz, state tracking serta wiring scene.
- Menjalankan pengujian perangkat Android nyata dan dokumentasikan spesifikasi, izin kamera, kondisi marker, hasil, screenshot, performa dan batas kompatibilitas.
- Menambah validasi schema untuk JSON dan fallback UI yang aman saat soal/konten tidak valid atau data kurang.
- Mengurangi ketergantungan pada string literal dan array paralel dengan satu definisi identitas biota yang menjadi sumber tunggal untuk model, marker, thumbnail dan data.
- Memastikan cakupan serta konfigurasi marker yang dibundel cocok dengan marker fisik/dataset Vuforia; dokumentasikan peran XR reference image library vs Vuforia image target.
- Memasang UI/aksi pergantian anchor bila memang diperlukan; dokumentasikan perilaku ketika lebih dari satu marker terlihat.
- Evaluasi usability, ukuran layar, safe area, aksesibilitas, konsumsi baterai/performa rendering model pada ponsel kelas berbeda.
- Jika kebutuhan produk memerlukan data dinamis atau progres lintas sesi, rancang backend/penyimpanan lokal secara eksplisit dan perhatikan privasi. Ini rekomendasi, bukan fitur saat ini.

## J. Bahan Penyusunan Laporan Akhir

Poin berikut merupakan dasar faktual yang dapat dikembangkan menjadi narasi akademik. Informasi metodologi penelitian, hasil wawancara/survei, kebutuhan pengguna terukur, evaluasi ahli dan hasil pengujian **Tidak ditemukan dalam repository**; jangan menyajikannya sebagai fakta proyek tanpa bukti tambahan.

### BAB I — Pendahuluan

- **Latar belakang:** aplikasi edukasi AR untuk memperkenalkan biota dan ekosistem laut; konten proyek mengangkat ancaman dan konservasi serta SDG 14 / Life Below Water (`about_data.json`).
- **Identifikasi masalah yang dapat diturunkan dari implementasi:** kebutuhan media untuk melihat model biota dan mengakses informasi habitat/ancaman secara interaktif; repository tidak menyediakan rumusan masalah akademik tertulis.
- **Rumusan masalah/tujuan penelitian:** perlu dirumuskan penulis laporan; jangan mengarang hasil studi pengguna. Ruang lingkup implementasi faktual adalah AR marker, 10 konten biota, UI informasi, interaksi model, dan kuis.
- **Manfaat:** potensi media pembelajaran interaktif; bedakan manfaat yang diharapkan dengan dampak yang sudah diukur (pengukuran dampak tidak ditemukan).
- **Batasan:** Android; Unity/Vuforia; target marker dan konten lokal; tidak ditemukan backend/database/progres persisten.

### BAB II — Landasan Teori

Teori yang relevan untuk disusun dan diberi sumber akademik eksternal oleh penulis laporan:

- Augmented Reality berbasis image target dan proses pelacakan objek/marker.
- Unity sebagai game engine dan arsitektur component-based `MonoBehaviour`.
- Vuforia Engine/Image Target dan status tracking.
- Model 3D, transform parent-child dan interaksi sentuh.
- Desain UI/UX mobile, uGUI, Canvas Screen Space Overlay dan TextMesh Pro.
- JSON sebagai format pertukaran/penyimpanan konten statis; bukan database.
- Kuis pilihan ganda, evaluasi skor dan media pembelajaran digital.
- Ekosistem/biota laut dan SDG 14 sebagaimana konten proyek.

Repository menyebut teknologi dan konsep melalui implementasi, tetapi tidak berisi tinjauan pustaka formal untuk semua teori tersebut. Landasan teori wajib dilengkapi referensi tepercaya yang benar-benar dibaca.

### BAB III — Analisis dan Perancangan Sistem

- Gambaran sistem client-side Unity mobile AR; Vuforia sebagai layanan/library pelacakan, tanpa backend/API aplikasi.
- Identifikasi aktor minimal: pengguna; perangkat berkamera; sistem runtime Vuforia/Unity.
- Kebutuhan fungsional yang didukung kode: scan marker, pilih anchor, tampilkan model, baca informasi, pilih biota, kontrol model, ikuti kuis, lihat hasil, buka Tentang.
- Kebutuhan nonfungsional yang dapat diturunkan: kompatibilitas Android dan kamera, respons UI, keterbacaan, stabilitas tracking; target numerik tidak ditemukan.
- Rancangan komponen dan aliran event dapat menggunakan diagram Mermaid di Bab D dokumen ini.
- Rancangan data lokal: `BiotaInfo`, `QuizItem`, `AboutData`; tidak ada skema tabel/relasi database.
- Rancangan layar: Home, Scanner, Overlay, Picker, Preview, Detail, About, Quiz, Result dan banner kehilangan marker.
- Jelaskan status marker dengan hati-hati: konfigurasi dataset XML vs `OceanMarkerLibrary.asset` memiliki bentuk/entri yang berbeda dan perlu verifikasi editor.

### BAB IV — Implementasi dan Pengujian Sistem

- Lingkungan: Unity `6000.3.28f1`, C#, Vuforia `11.4.4`, URP `17.3.0`, uGUI, TextMesh Pro, Android dan paket Input System.
- Bahas kode dengan bukti file/class/fungsi dari tabel Bab E: terutama `MarkerTrackingManager`, `ARModelController`, `InformationController`, `QuizManager`, `UIManager`, `ModelTouchController`.
- Jelaskan data JSON, prefabs, model FBX, scene ScannerScene dan build setting yang mengaktifkannya.
- Jelaskan implementasi UI dan kontrol gesture berdasar code; jangan menyatakan screenshot atau hasil uji jika tidak disediakan.
- Nyatakan bahwa Unity Test Framework terdaftar tetapi test suite/protokol/hasil tidak ditemukan.
- Tambahkan tabel pengujian aktual setelah pengujian dilakukan. Tabel rekomendasi di Bab H adalah rencana skenario, bukan hasil.

### BAB V — Penutup (Kesimpulan dan Saran)

- **Kesimpulan implementasi:** repository menyediakan aplikasi edukasi Android AR dengan marker tracking, model 3D biota, informasi dan kuis berbasis data lokal, serta beberapa layar UI.
- **Batas kesimpulan:** source membuktikan adanya implementasi/configuration tetapi tidak membuktikan kinerja, akurasi, kelayakan pengguna atau keberhasilan build di perangkat.
- **Saran:** lakukan dan dokumentasikan uji perangkat/marker/UI, tambahkan test otomatis, perkuat validasi data, pastikan cakupan marker, serta lakukan evaluasi usability dan performa.
- Saran lanjutan seperti backend/progres persisten hanya relevan jika kebutuhan proyek memang mengharuskannya; saat ini tidak ditemukan.

## K. Catatan Akurasi dan Batas Pemeriksaan

1. Sumber bukti primer adalah file yang dilacak di repository: script C#, JSON, scene Unity, package manifest/lock dan pengaturan proyek. README bukan satu-satunya sumber analisis.
2. File scene Unity dan prefab adalah serialisasi yang kompleks; pemeriksaan ini meninjau struktur dan referensi yang dapat diakses, tetapi bukan menjalankan Editor untuk memvalidasi seluruh binding runtime.
3. Aset gambar/model biner diinventarisasi menurut lokasi/nama, bukan diuji visual atau diukur kualitas/ukuran kinerjanya.
4. Klaim pada `about_data.json` (misalnya kredit/teknologi) diperlakukan sebagai metadata/keterangan yang ditulis proyek; tidak dianggap verifikasi eksternal atas lisensi/asal setiap aset.
5. Teks materi edukasi dan sumber URL tidak diaudit kebenaran ilmiahnya dalam analisis kode ini. Validasi akurasi biologi/status konservasi memerlukan pemeriksaan sumber independen.
6. Untuk informasi yang tidak tersedia, dokumen menggunakan frasa **“Tidak ditemukan dalam repository”** dan tidak mengisi dengan asumsi.

---

**Dokumen ini merupakan analisis statis repository dan bukan laporan hasil uji sistem.** Lengkapi BAB I–V dengan metodologi, referensi teori, bukti uji perangkat, hasil observasi dan artefak akademik lain yang benar-benar diperoleh selama pengerjaan proyek.
