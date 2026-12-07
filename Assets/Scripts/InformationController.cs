using System;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Mengisi halaman yang menampilkan informasi biota:
///  - Info Overlay (lembar bawah: nama, deskripsi, habitat, fakta)
///  - Preview 3D (nama biota)
///  - Informasi Selengkapnya (ancaman, cara melindungi, status IUCN, sumber)
///
/// Sumber: biota yang dipilih (ARModelController) + data (BiotaInfoManager).
/// Diperbarui otomatis setiap kali pilihan biota berubah.
/// </summary>
public class InformationController : MonoBehaviour
{
    [Header("Info Overlay")]
    [SerializeField] private TextMeshProUGUI overlayLabel;
    [SerializeField] private TextMeshProUGUI overlayIndex;
    [SerializeField] private Image overlayThumb;
    [SerializeField] private TextMeshProUGUI overlayName;
    [SerializeField] private TextMeshProUGUI overlayScientific;
    [SerializeField] private GameObject overlayCategoryChip;
    [SerializeField] private TextMeshProUGUI overlayCategoryText;
    [SerializeField] private TextMeshProUGUI overlayDescription;
    [SerializeField] private TextMeshProUGUI overlayHabitat;
    [SerializeField] private TextMeshProUGUI overlayFact;
    [SerializeField] private Button modelButton;
    [SerializeField] private Button detailButton;

    [Header("Preview 3D")]
    [SerializeField] private TextMeshProUGUI previewName;

    [Header("Informasi Selengkapnya")]
    [SerializeField] private TextMeshProUGUI detailName;
    [SerializeField] private TextMeshProUGUI detailBody;
    [SerializeField] private ScrollRect detailScroll;

    [Tooltip("10 thumbnail sesuai urutan resmi (Clownfish ... CoralReef).")]
    [SerializeField] private Sprite[] thumbnails;

    private static readonly string[] Keys =
    {
        "Clownfish", "SeaTurtle", "Dolphin", "Octopus", "Starfish",
        "Jellyfish", "Stingray", "ReefShark", "Seahorse", "CoralReef"
    };

    private const string Dark = "#0B3C5D";
    private const string Muted = "#5C7A8C";

    private ARModelController arController;
    private BiotaInfoManager infoManager;

    private void Start()
    {
        arController = FindFirstObjectByType<ARModelController>();
        infoManager = FindFirstObjectByType<BiotaInfoManager>();
        if (arController != null) arController.SelectionChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        if (arController != null) arController.SelectionChanged -= Refresh;
    }

    public void Refresh()
    {
        string selected = arController != null ? arController.SelectedName : "";
        BiotaInfo info = (infoManager != null && !string.IsNullOrEmpty(selected)) ? infoManager.GetInfo(selected) : null;

        if (info == null)
        {
            ShowEmpty();
            return;
        }

        int idx = IndexOf(selected);
        string no = (idx + 1).ToString("00");

        SetText(overlayLabel, "BIOTA " + no + "  \u2022  " + info.namaIndonesia);
        SetText(overlayIndex, no + " / " + Keys.Length);
        SetText(overlayName, info.namaIndonesia);
        SetText(overlayScientific, info.namaIlmiah);
        SetText(overlayDescription, info.deskripsi);
        SetText(overlayHabitat, info.habitat);
        SetText(overlayFact, info.faktaMenarik);

        bool hasCategory = !string.IsNullOrEmpty(info.kategori);
        if (overlayCategoryChip != null) overlayCategoryChip.SetActive(hasCategory);
        SetText(overlayCategoryText, hasCategory ? info.kategori.ToUpperInvariant() : "");

        SetThumb(idx);
        if (modelButton != null) modelButton.interactable = true;
        if (detailButton != null) detailButton.interactable = true;

        SetText(previewName, info.namaIndonesia);
        SetText(detailName, info.namaIndonesia);
        SetText(detailBody, BuildDetail(info));
        ScrollToTop();
    }

    // ---------- Internal ----------

    private void ShowEmpty()
    {
        SetText(overlayLabel, "MARKER UMUM");
        SetText(overlayIndex, "");
        SetText(overlayName, "Belum ada biota");
        SetText(overlayScientific, "");
        SetText(overlayDescription, "Marker ini bisa menampilkan biota apa saja. Tekan Ganti Biota untuk memilih biota yang ingin dilihat.");
        SetText(overlayHabitat, "-");
        SetText(overlayFact, "-");
        if (overlayCategoryChip != null) overlayCategoryChip.SetActive(false);
        if (overlayThumb != null) overlayThumb.enabled = false;
        if (modelButton != null) modelButton.interactable = false;
        if (detailButton != null) detailButton.interactable = false;
        SetText(previewName, "");
        SetText(detailName, "");
        SetText(detailBody, "");
    }

    private static string BuildDetail(BiotaInfo i)
    {
        StringBuilder sb = new StringBuilder();

        Heading(sb, "Ancaman terhadap Biota");
        sb.Append(i.ancaman).Append("\n\n");

        Heading(sb, "Cara Melindungi");
        string[] steps = SplitSentences(i.caraMelindungi);
        if (steps.Length > 1)
        {
            for (int k = 0; k < steps.Length; k++)
                sb.Append("<b><color=").Append("#1CA7C9").Append(">").Append(k + 1).Append("</color></b>   ")
                  .Append(steps[k]).Append("\n");
            sb.Append("\n");
        }
        else
        {
            sb.Append(i.caraMelindungi).Append("\n\n");
        }

        if (!string.IsNullOrEmpty(i.statusIUCN))
        {
            Heading(sb, "Status IUCN");
            sb.Append(i.statusIUCN).Append("\n\n");
        }

        if (!string.IsNullOrEmpty(i.sumber))
            sb.Append("<size=70%><color=").Append(Muted).Append(">Sumber: ").Append(i.sumber).Append("</color></size>");

        return sb.ToString();
    }

    private static void Heading(StringBuilder sb, string text)
    {
        sb.Append("<size=115%><b><color=").Append(Dark).Append(">").Append(text).Append("</color></b></size>\n");
    }

    private static string[] SplitSentences(string text)
    {
        if (string.IsNullOrEmpty(text)) return new string[0];
        string[] parts = text.Split(new[] { ". " }, StringSplitOptions.RemoveEmptyEntries);
        for (int k = 0; k < parts.Length; k++)
        {
            parts[k] = parts[k].Trim();
            if (!parts[k].EndsWith(".")) parts[k] += ".";
        }
        return parts;
    }

    private static int IndexOf(string key)
    {
        for (int k = 0; k < Keys.Length; k++)
            if (string.Equals(Keys[k], key, StringComparison.OrdinalIgnoreCase)) return k;
        return -1;
    }

    private void SetThumb(int idx)
    {
        if (overlayThumb == null) return;
        overlayThumb.enabled = false;
        if (thumbnails == null || idx < 0 || idx >= thumbnails.Length || thumbnails[idx] == null) return;
        overlayThumb.sprite = thumbnails[idx];
        overlayThumb.enabled = true;
    }

    private void ScrollToTop()
    {
        if (detailScroll == null || detailScroll.content == null) return;
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(detailScroll.content);
        detailScroll.verticalNormalizedPosition = 1f;
    }

    private static void SetText(TextMeshProUGUI t, string value)
    {
        if (t != null) t.text = value ?? "";
    }
}
