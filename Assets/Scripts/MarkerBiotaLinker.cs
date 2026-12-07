using UnityEngine;
using Vuforia;

/// <summary>
/// Menghubungkan marker dengan biotanya (sesuai desain Figma: Marker 01 = Ikan badut, dst).
///
/// Saat sebuah marker menjadi Active Anchor, biota marker itu dipilih otomatis.
/// Marker "General" tidak punya biota sendiri, jadi pilihan dikosongkan dan
/// pengguna memilih lewat tombol "Ganti Biota".
///
/// Kalau anchor kembali ke marker yang SAMA (mis. marker sempat hilang sebentar),
/// pilihan biota pengguna tidak ditimpa.
/// </summary>
public class MarkerBiotaLinker : MonoBehaviour
{
    [Tooltip("Boleh dikosongkan. Kalau kosong, dicari otomatis di scene.")]
    [SerializeField] private MarkerTrackingManager trackingManager;
    [SerializeField] private ARModelController modelController;

    private string lastMarkerName = "";

    private void Start()
    {
        if (trackingManager == null)
            trackingManager = FindFirstObjectByType<MarkerTrackingManager>();
        if (modelController == null)
            modelController = FindFirstObjectByType<ARModelController>();

        if (trackingManager == null || modelController == null)
        {
            Debug.LogError("[MarkerBiotaLinker] MarkerTrackingManager atau ARModelController tidak ditemukan.");
            return;
        }

        trackingManager.AnchorSet += OnAnchorSet;
    }

    private void OnDestroy()
    {
        if (trackingManager != null) trackingManager.AnchorSet -= OnAnchorSet;
    }

    private void OnAnchorSet(ObserverBehaviour anchor)
    {
        string markerName = anchor.gameObject.name;
        if (markerName == lastMarkerName) return;   // marker sama: pilihan pengguna dipertahankan
        lastMarkerName = markerName;

        // "ImageTarget_Dolphin" -> "Dolphin"
        string key = markerName.Replace("ImageTarget_", "");

        if (key.ToLowerInvariant() == "general")
            modelController.ClearSelection();
        else
            modelController.ShowBiota(key);   // nama dicocokkan tanpa peduli huruf besar/kecil
    }
}
