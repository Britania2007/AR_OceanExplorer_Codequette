using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class QuizItem
{
    public int no;
    public string pertanyaan;
    public string[] pilihan;
    public string kunci;       // "A" sampai "D"
    public string penjelasan;
}

[Serializable]
internal class QuizList
{
    public QuizItem[] items;
}

/// <summary>
/// Ocean Quiz: 10 soal pilihan ganda dari Resources/quiz_data.json.
///
/// Alur: pilih jawaban -> baris benar menjadi hijau, pilihan salah menjadi merah,
/// pembahasan tampil -> tekan Lanjut -> ... -> hasil (skor = jawaban benar x 10).
/// </summary>
public class QuizManager : MonoBehaviour
{
    [Header("Soal")]
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private TextMeshProUGUI questionText;
    [SerializeField] private RectTransform progressFill;
    [SerializeField] private Button[] answerButtons;
    [SerializeField] private TextMeshProUGUI[] answerTexts;
    [SerializeField] private TextMeshProUGUI[] answerStateTexts;

    [Header("Pembahasan dan tombol lanjut")]
    [SerializeField] private Image feedbackBox;
    [SerializeField] private TextMeshProUGUI feedbackTitle;
    [SerializeField] private TextMeshProUGUI feedbackBody;
    [SerializeField] private Button nextButton;
    [SerializeField] private TextMeshProUGUI nextLabel;

    [Header("Hasil")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI summaryText;
    [SerializeField] private TextMeshProUGUI correctText;
    [SerializeField] private TextMeshProUGUI wrongText;

    /// <summary>Dipanggil saat semua soal selesai (UIManager membuka halaman hasil).</summary>
    public event Action Finished;

    private static readonly Color Normal = Hex("1CA7C9");
    private static readonly Color Right = Hex("2E9E6B");
    private static readonly Color Wrong = Hex("FF6F5B");
    private static readonly Color Navy = Hex("0B3C5D");
    private static readonly Color BoxNeutral = Hex("1B4D6F");
    private static readonly Color BoxRight = Hex("E8F6EE");
    private static readonly Color BoxWrong = Hex("FFEFEA");

    private QuizItem[] items;
    private int index;
    private int correct;
    private bool answered;

    /// <summary>Mulai atau ulang kuis dari soal pertama.</summary>
    public void StartQuiz()
    {
        if (items == null) LoadItems();
        if (items == null || items.Length == 0) return;

        index = 0;
        correct = 0;
        ShowQuestion();
    }

    /// <summary>Dipanggil tombol jawaban A sampai D (0 sampai 3).</summary>
    public void Answer(int choice)
    {
        if (answered || items == null) return;
        answered = true;

        QuizItem q = items[index];
        int correctIndex = Mathf.Clamp(q.kunci.Trim().ToUpperInvariant()[0] - 'A', 0, 3);
        bool isRight = choice == correctIndex;
        if (isRight) correct++;

        SetRow(correctIndex, Right, Color.white, "BENAR");
        if (!isRight) SetRow(choice, Wrong, Color.white, "SALAH");

        string letter = ((char)('A' + correctIndex)).ToString();
        string answerText = correctIndex < q.pilihan.Length ? q.pilihan[correctIndex] : "";
        string head = isRight
            ? "Benar! Jawabannya " + letter + ". " + answerText
            : "Belum tepat. Jawabannya " + letter + ". " + answerText;

        SetFeedback(head, q.penjelasan,
            isRight ? BoxRight : BoxWrong,
            isRight ? Hex("1E6B47") : Hex("A33A2B"));

        if (nextButton != null) nextButton.interactable = true;
    }

    /// <summary>Dipanggil tombol Lanjut / Lihat Hasil.</summary>
    public void Next()
    {
        if (!answered || items == null) return;

        if (index < items.Length - 1)
        {
            index++;
            ShowQuestion();
        }
        else
        {
            Finish();
        }
    }

    // ---------- Internal ----------

    private void LoadItems()
    {
        TextAsset json = Resources.Load<TextAsset>("quiz_data");
        if (json == null)
        {
            Debug.LogError("[QuizManager] quiz_data.json tidak ditemukan di Assets/Resources.");
            return;
        }
        QuizList list = JsonUtility.FromJson<QuizList>(json.text);
        items = list != null ? list.items : null;
        Debug.Log("[QuizManager] Jumlah soal dimuat: " + (items != null ? items.Length : 0));
    }

    private void ShowQuestion()
    {
        answered = false;
        QuizItem q = items[index];

        SetText(progressText, (index + 1) + "/" + items.Length);
        SetText(questionText, q.pertanyaan);
        if (progressFill != null)
            progressFill.anchorMax = new Vector2((index + 1f) / items.Length, 1f);

        for (int i = 0; i < answerButtons.Length; i++)
        {
            bool has = i < q.pilihan.Length;
            answerButtons[i].gameObject.SetActive(has);
            if (!has) continue;
            SetText(answerTexts[i], q.pilihan[i]);
            SetRow(i, Normal, Navy, "");
        }

        SetFeedback("Siap menjawab?", "Pilih satu jawaban. Pembahasan akan tampil setelah kamu menjawab.",
            BoxNeutral, Color.white);

        if (nextButton != null) nextButton.interactable = false;
        SetText(nextLabel, index < items.Length - 1 ? "Lanjut" : "Lihat Hasil");
    }

    private void SetRow(int i, Color fill, Color textColor, string state)
    {
        if (i < 0 || i >= answerButtons.Length) return;

        Graphic g = answerButtons[i].targetGraphic;
        if (g != null) g.color = fill;
        if (answerTexts[i] != null) answerTexts[i].color = textColor;
        SetText(answerStateTexts[i], state);
        if (answerStateTexts[i] != null) answerStateTexts[i].color = textColor;
    }

    private void SetFeedback(string title, string body, Color box, Color text)
    {
        if (feedbackBox != null) feedbackBox.color = box;
        SetText(feedbackTitle, title);
        SetText(feedbackBody, body);
        if (feedbackTitle != null) feedbackTitle.color = text;
        if (feedbackBody != null) feedbackBody.color = text;
    }

    private void Finish()
    {
        int total = items.Length;
        SetText(scoreText, (correct * 100 / total).ToString());
        SetText(summaryText, correct + " dari " + total + " jawaban benar");
        SetText(correctText, correct.ToString("00") + " Benar");
        SetText(wrongText, (total - correct).ToString("00") + " Salah");
        Finished?.Invoke();
    }

    private static void SetText(TextMeshProUGUI t, string value)
    {
        if (t != null) t.text = value ?? "";
    }

    private static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color c);
        return c;
    }
}
