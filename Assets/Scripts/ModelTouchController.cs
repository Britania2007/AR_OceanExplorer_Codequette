using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Memutar dan memperbesar model biota yang sedang tampil di atas marker.
///
/// Dipasang di objek UI transparan layar penuh ("ModelTouchArea") yang berada
/// DI BAWAH semua panel, jadi tombol UI tetap diprioritaskan.
///
/// Gestur:
/// - Geser 1 jari (atau drag mouse)  : putar model ke segala arah
/// - Cubit 2 jari (atau scroll mouse): perbesar / perkecil
/// - Tombol Reset                    : kembali ke posisi, arah, dan ukuran awal
///
/// Model diputar mengelilingi pusat badannya (bukan titik pivot FBX), dan
/// sumbu putar mengikuti kamera, jadi arah geser selalu terasa wajar.
/// </summary>
public class ModelTouchController : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler, IDragHandler, IScrollHandler
{
    [Tooltip("Boleh dikosongkan. Kalau kosong, dicari otomatis di scene.")]
    [SerializeField] private ARModelController modelController;

    [Header("Pengaturan")]
    [Tooltip("Derajat putaran per piksel geseran.")]
    [SerializeField] private float rotateSpeed = 0.35f;
    [Tooltip("Batas perbesaran, dibanding ukuran awal.")]
    [SerializeField] private float minScale = 0.5f;
    [SerializeField] private float maxScale = 3f;
    [SerializeField] private float scrollZoomSpeed = 0.1f;

    // Kondisi awal tiap model, dicatat saat pertama kali disentuh
    private class StartPose
    {
        public Vector3 localPosition;
        public Quaternion localRotation;
        public Vector3 localScale;
        public Vector3 localCenter;   // pusat badan, dalam koordinat lokal model
    }

    private readonly Dictionary<Transform, StartPose> startPoses = new Dictionary<Transform, StartPose>();
    private readonly Dictionary<int, Vector2> pointers = new Dictionary<int, Vector2>();
    private float lastPinchDistance;

    private void Awake()
    {
        if (modelController == null)
            modelController = FindFirstObjectByType<ARModelController>();
    }

    // ---------- Event dari UI ----------

    public void OnPointerDown(PointerEventData e)
    {
        pointers[e.pointerId] = e.position;
        lastPinchDistance = 0f;
        Transform m = Target();
        if (m != null) EnsurePose(m);
    }

    public void OnPointerUp(PointerEventData e)
    {
        pointers.Remove(e.pointerId);
        lastPinchDistance = 0f;
    }

    public void OnDrag(PointerEventData e)
    {
        Transform m = Target();
        if (m == null) return;

        pointers[e.pointerId] = e.position;

        if (pointers.Count >= 2) Pinch(m);
        else Rotate(m, e.delta);
    }

    public void OnScroll(PointerEventData e)
    {
        Transform m = Target();
        if (m == null) return;
        ApplyScale(m, 1f + e.scrollDelta.y * scrollZoomSpeed);
    }

    // ---------- Dipanggil tombol Reset ----------

    public void ResetModel()
    {
        Transform m = Target();
        if (m == null) return;

        if (startPoses.TryGetValue(m, out StartPose p))
        {
            m.localPosition = p.localPosition;
            m.localRotation = p.localRotation;
            m.localScale = p.localScale;
        }
    }

    // ---------- Internal ----------

    // Model hanya bisa disentuh kalau sedang terlihat (anchor valid)
    private Transform Target()
    {
        if (modelController == null) return null;
        Transform m = modelController.ActiveModel;
        if (m == null || !m.gameObject.activeInHierarchy) return null;
        return m;
    }

    private void Rotate(Transform m, Vector2 delta)
    {
        StartPose p = EnsurePose(m);
        Camera cam = GetCamera();
        if (cam == null) return;

        Vector3 center = m.TransformPoint(p.localCenter);
        m.RotateAround(center, cam.transform.up, -delta.x * rotateSpeed);
        m.RotateAround(center, cam.transform.right, delta.y * rotateSpeed);
    }

    private void Pinch(Transform m)
    {
        Vector2 a = Vector2.zero;
        Vector2 b = Vector2.zero;
        int n = 0;
        foreach (KeyValuePair<int, Vector2> kv in pointers)
        {
            if (n == 0) a = kv.Value;
            else { b = kv.Value; break; }
            n++;
        }

        float distance = Vector2.Distance(a, b);
        if (lastPinchDistance > 0.01f)
            ApplyScale(m, distance / lastPinchDistance);
        lastPinchDistance = distance;
    }

    private void ApplyScale(Transform m, float factor)
    {
        StartPose p = EnsurePose(m);
        float baseScale = p.localScale.x;
        if (baseScale <= 0f) return;

        float current = m.localScale.x / baseScale;
        float next = Mathf.Clamp(current * factor, minScale, maxScale);
        m.localScale = p.localScale * next;
    }

    private StartPose EnsurePose(Transform m)
    {
        if (startPoses.TryGetValue(m, out StartPose existing)) return existing;

        // Pusat badan = pusat gabungan semua Renderer model
        Bounds bounds = new Bounds();
        bool has = false;
        foreach (Renderer r in m.GetComponentsInChildren<Renderer>())
        {
            if (!has) { bounds = r.bounds; has = true; }
            else bounds.Encapsulate(r.bounds);
        }

        StartPose p = new StartPose
        {
            localPosition = m.localPosition,
            localRotation = m.localRotation,
            localScale = m.localScale,
            localCenter = has ? m.InverseTransformPoint(bounds.center) : Vector3.zero
        };
        startPoses[m] = p;
        return p;
    }

    private static Camera GetCamera()
    {
        Camera cam = Camera.main;
        if (cam == null) cam = FindFirstObjectByType<Camera>();
        return cam;
    }
}
