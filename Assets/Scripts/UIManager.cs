using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Vuforia;

// Vuforia juga punya class bernama "Image". Alias ini memastikan "Image"
// di script ini selalu berarti Image milik UI Unity.
using Image = UnityEngine.UI.Image;

/// <summary>
/// Mengatur semua halaman UI (sesuai desain Figma).
///
/// Alur:
///  Home -> Scan Marker -> Info Overlay -> (Preview 3D | Informasi Selengkapnya | Ganti Biota)
///  Home -> Ocean Quiz -> Hasil Kuis
///  Home -> Tentang Aplikasi (dan Kredit)
///
/// Halaman kamera (Scan, Info Overlay, Ganti Biota, Preview 3D) menampilkan
/// kamera AR di belakang UI. Halaman lain memakai latar penuh.
/// UI memakai Canvas Screen Space - Overlay, jadi TIDAK ikut bergerak mengikuti marker.
/// </summary>
public class UIManager : MonoBehaviour
{
    [Header("Referensi")]
    [Tooltip("Boleh dikosongkan. Kalau kosong, dicari otomatis di scene.")]
    [SerializeField] private MarkerTrackingManager trackingManager;
    [SerializeField] private QuizManager quizManager;

    [Header("Halaman")]
    [SerializeField] private GameObject homePanel;
    [SerializeField] private GameObject scanPanel;
    [SerializeField] private GameObject infoPanel;
    [SerializeField] private GameObject pickerPanel;
    [SerializeField] private GameObject previewPanel;
    [SerializeField] private GameObject detailPanel;
    [SerializeField] private GameObject aboutPanel;
    [SerializeField] private GameObject quizPanel;
    [SerializeField] private GameObject quizResultPanel;

    [Header("Lapisan lain")]
    [SerializeField] private GameObject trackingLostBanner;
    [Tooltip("Area sentuh untuk memutar model. Aktif di Info Overlay dan Preview 3D.")]
    [SerializeField] private GameObject modelTouchArea;

    [Header("Visual Scanner")]
    [SerializeField] private Image scanFrameImage;
    [SerializeField] private Image statusChipImage;
    [SerializeField] private Sprite frameSearching;
    [SerializeField] private Sprite frameFound;
    [SerializeField] private Sprite chipSearching;
    [SerializeField] private Sprite chipFound;
    [Tooltip("Lama tampilan 'Marker terdeteksi' sebelum pindah ke Info Overlay (detik).")]
    [SerializeField] private float foundDelaySeconds = 0.8f;

    private enum Page { Home, Scan, Info, Picker, Preview, Detail, About, Quiz, QuizResult }
    private Page page = Page.Home;
    private Coroutine foundRoutine;

    private void Start()
    {
        if (trackingManager == null)
            trackingManager = FindFirstObjectByType<MarkerTrackingManager>();

        if (trackingManager != null)
        {
            trackingManager.AnchorSet += OnAnchorSet;
            trackingManager.AnchorCleared += OnAnchorStateChanged;
            trackingManager.AnchorValidityChanged += OnValidityChanged;
        }
        else
        {
            Debug.LogError("[UIManager] MarkerTrackingManager tidak ditemukan.");
        }

        if (quizManager != null) quizManager.Finished += GoQuizResult;

        GoHome();
    }

    private void OnDestroy()
    {
        if (trackingManager != null)
        {
            trackingManager.AnchorSet -= OnAnchorSet;
            trackingManager.AnchorCleared -= OnAnchorStateChanged;
            trackingManager.AnchorValidityChanged -= OnValidityChanged;
        }
        if (quizManager != null) quizManager.Finished -= GoQuizResult;
    }

    // ---------- Event dari MarkerTrackingManager ----------

    private void OnAnchorSet(ObserverBehaviour anchor)
    {
        if (page == Page.Scan && foundRoutine == null)
            foundRoutine = StartCoroutine(FoundThenInfo());
        else
            Apply();
    }

    private void OnAnchorStateChanged() { Apply(); }
    private void OnValidityChanged(bool valid) { Apply(); }

    private IEnumerator FoundThenInfo()
    {
        SetScannerVisual(true);   // bingkai putih + chip "Marker terdeteksi"
        yield return new WaitForSeconds(foundDelaySeconds);
        foundRoutine = null;
        if (page == Page.Scan) GoInfo();
    }

    // ---------- Fungsi publik (dipanggil tombol UI) ----------

    public void GoHome() { SetPage(Page.Home); }

    /// <summary>"Mulai Eksplorasi": buka Scan Marker.</summary>
    public void GoScan()
    {
        StopFound();
        SetScannerVisual(false);
        SetPage(Page.Scan);

        // Kalau marker sudah terdeteksi, langsung lanjut ke Info Overlay
        if (trackingManager != null && trackingManager.ActiveAnchor != null && trackingManager.IsAnchorValid)
            foundRoutine = StartCoroutine(FoundThenInfo());
    }

    /// <summary>"Kembali ke Scanner": lepas marker sekarang supaya bisa memindai marker lain.</summary>
    public void BackToScanner()
    {
        if (trackingManager != null) trackingManager.ReleaseAnchor();
        GoScan();
    }

    public void GoInfo() { StopFound(); SetPage(Page.Info); }
    public void OpenPicker() { SetPage(Page.Picker); }
    public void ClosePicker() { SetPage(Page.Info); }
    public void GoPreview() { SetPage(Page.Preview); }
    public void GoDetail() { SetPage(Page.Detail); }
    public void GoAbout() { SetPage(Page.About); }

    public void GoQuiz()
    {
        if (quizManager != null) quizManager.StartQuiz();
        SetPage(Page.Quiz);
    }

    public void GoQuizResult() { SetPage(Page.QuizResult); }

    /// <summary>Ganti anchor ke marker lain yang sedang terlihat (belum dipasang ke tombol).</summary>
    public void SwitchAnchor()
    {
        if (trackingManager != null) trackingManager.SwitchAnchor();
    }

    /// <summary>Keluar dari aplikasi (di Editor: menghentikan Play Mode).</summary>
    public void QuitApp()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ---------- Internal ----------

    private void SetPage(Page p)
    {
        page = p;
        Apply();
    }

    private void StopFound()
    {
        if (foundRoutine != null)
        {
            StopCoroutine(foundRoutine);
            foundRoutine = null;
        }
    }

    private void SetScannerVisual(bool found)
    {
        if (scanFrameImage != null)
        {
            Sprite f = found ? frameFound : frameSearching;
            if (f != null) scanFrameImage.sprite = f;
        }
        if (statusChipImage != null)
        {
            Sprite c = found ? chipFound : chipSearching;
            if (c != null)
            {
                statusChipImage.sprite = c;
                statusChipImage.SetNativeSize();
            }
        }
    }

    private void Apply()
    {
        SetActive(homePanel, page == Page.Home);
        SetActive(scanPanel, page == Page.Scan);
        SetActive(infoPanel, page == Page.Info || page == Page.Picker);   // lembar tetap terlihat di bawah pilihan biota
        SetActive(pickerPanel, page == Page.Picker);
        SetActive(previewPanel, page == Page.Preview);
        SetActive(detailPanel, page == Page.Detail);
        SetActive(aboutPanel, page == Page.About);
        SetActive(quizPanel, page == Page.Quiz);
        SetActive(quizResultPanel, page == Page.QuizResult);

        // Banner "Marker hilang" hanya di halaman kamera yang menampilkan model
        bool cameraWithModel = page == Page.Info || page == Page.Picker || page == Page.Preview;
        bool lost = cameraWithModel && trackingManager != null && !trackingManager.IsAnchorValid;
        SetActive(trackingLostBanner, lost);

        SetActive(modelTouchArea, page == Page.Info || page == Page.Preview);
    }

    private static void SetActive(GameObject go, bool active)
    {
        if (go != null) go.SetActive(active);
    }
}
