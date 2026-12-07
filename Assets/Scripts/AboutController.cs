using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class AboutData
{
    public string versi;
    public string deskripsi;
    public string sdgJudul;
    public string sdgTeks;
    public string ajakan;
    public string[] caraMenggunakan;
    public string tim;
    public string[] anggota;
    public string teknologi;
    public string[] kreditEksternal;
    public string[] kreditSendiri;
    public string[] kreditPustaka;
}

/// <summary>
/// Mengisi halaman Tentang Aplikasi dan Kredit dari Resources/about_data.json.
/// Teks bisa diubah tanpa mengubah kode: cukup edit file JSON-nya.
/// Dipasang di objek AboutPanel, diisi setiap kali panel dibuka.
/// </summary>
public class AboutController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI bodyText;
    [SerializeField] private ScrollRect scrollRect;

    private const string Dark = "#0B3C5D";
    private const string Accent = "#1CA7C9";
    private const string Muted = "#5C7A8C";

    private void OnEnable()
    {
        TextAsset json = Resources.Load<TextAsset>("about_data");
        if (json == null)
        {
            Debug.LogError("[AboutController] about_data.json tidak ditemukan di Assets/Resources.");
            return;
        }

        AboutData d = JsonUtility.FromJson<AboutData>(json.text);
        if (d == null) return;

        StringBuilder sb = new StringBuilder();

        Heading(sb, "AR Ocean Explorer");
        sb.Append(d.deskripsi).Append("\n<size=70%><color=").Append(Muted).Append(">").Append(d.versi).Append("</color></size>\n\n");

        Heading(sb, d.sdgJudul);
        sb.Append(d.sdgTeks).Append("\n\n").Append(d.ajakan).Append("\n\n");

        Heading(sb, "Cara menggunakan");
        if (d.caraMenggunakan != null)
            for (int i = 0; i < d.caraMenggunakan.Length; i++)
                sb.Append("<b><color=").Append(Accent).Append(">").Append((i + 1).ToString("00")).Append("</color></b>   ")
                  .Append(d.caraMenggunakan[i]).Append("\n");
        sb.Append("\n");

        Heading(sb, "Tim pengembang");
        sb.Append("<b>").Append(d.tim).Append("</b>\n");
        if (d.anggota != null)
            foreach (string a in d.anggota) sb.Append(a).Append("\n");
        sb.Append("\n");

        Heading(sb, "Teknologi");
        sb.Append(d.teknologi).Append("\n\n");

        Heading(sb, "Kredit aset");
        Sub(sb, "Aset eksternal");
        Lines(sb, d.kreditEksternal);
        Sub(sb, "Dibuat sendiri oleh tim");
        Lines(sb, d.kreditSendiri);
        Sub(sb, "Font dan perangkat lunak");
        Lines(sb, d.kreditPustaka);

        if (bodyText != null) bodyText.text = sb.ToString();

        if (scrollRect != null && scrollRect.content != null)
        {
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.content);
            scrollRect.verticalNormalizedPosition = 1f;
        }
    }

    private static void Heading(StringBuilder sb, string text)
    {
        sb.Append("<size=115%><b><color=").Append(Dark).Append(">").Append(text).Append("</color></b></size>\n");
    }

    private static void Sub(StringBuilder sb, string text)
    {
        sb.Append("<b><color=").Append(Accent).Append(">").Append(text).Append("</color></b>\n");
    }

    private static void Lines(StringBuilder sb, string[] lines)
    {
        if (lines != null)
            foreach (string l in lines) sb.Append("\u2022 ").Append(l).Append("\n");
        sb.Append("\n");
    }
}
