#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Membangun seluruh UI AR Ocean Explorer sesuai desain Figma dengan satu klik:
///   menu  Tools > AR Ocean > Bangun UI
///
/// Halaman: Home, Scan Marker, Info Overlay, Ganti Biota, Preview 3D,
///          Informasi Selengkapnya, Tentang Aplikasi, Ocean Quiz, Hasil Kuis,
///          banner Marker Hilang, dan area sentuh untuk memutar model.
///
/// Aset dibaca dari Assets/UI (sub-folder mana pun), nama file seperti di paket
/// UI_Figma_Siap_Unity. Font: Poppins (TMP Font Asset) dari Assets/UI.
/// Aman dijalankan berulang: semua panel lama dihapus lalu dibuat ulang.
/// </summary>
public static class AROceanUIBuilder
{
    // ---------- Data ----------
    private static readonly string[] BiotaNames =
    {
        "Ikan Badut", "Penyu", "Lumba-lumba", "Gurita", "Bintang Laut",
        "Ubur-ubur", "Ikan Pari", "Hiu Karang", "Kuda Laut", "Terumbu Karang"
    };

    private static readonly string[][] ThumbKeys =
    {
        new[] { "clownfish" }, new[] { "seaturtle" }, new[] { "dolphin" },
        new[] { "octopus" }, new[] { "starfish" }, new[] { "jellyfish" },
        new[] { "stringray", "stingray" }, new[] { "reefshark" },
        new[] { "seahorse" }, new[] { "coralreef" }
    };

    private static readonly string[] PanelNames =
    {
        "ModelTouchArea", "TrackingLostBanner",
        "ScannerPanel", "BiotaSelectionPanel", "InformationPanel",            // nama versi lama
        "HomePanel", "ScanPanel", "InfoOverlayPanel", "BiotaPickerPanel", "Preview3DPanel",
        "DetailPanel", "AboutPanel", "QuizPanel", "QuizResultPanel"
    };

    private static readonly List<string> missing = new List<string>();

    // Palet dari desain Figma
    private static readonly Color Navy = Hex("0B3C5D");
    private static readonly Color Cyan = Hex("1CA7C9");
    private static readonly Color CyanLight = Hex("7FD6E6");
    private static readonly Color Coral = Hex("FF6F5B");
    private static readonly Color White = Color.white;

    private static TMP_FontAsset fontRegular;
    private static TMP_FontAsset fontBold;

    private class Ctx
    {
        public Sprite bgHome, bgContent, homeFull, btnSecondary, bottomAction, panelInfo, round;
        public Sprite iconBack, icon3D, iconReset, iconClose, iconTrophy;
        public Sprite chipSearching, chipFound, chipLost, frame01, frame02, frame03;
        public Sprite[] thumbs = new Sprite[10];
    }

    private class Refs
    {
        // Home
        public RectTransform home; public Button homeStart, homeQuiz, homeAbout, homeQuit;
        // Scan
        public RectTransform scan; public Image scanFrame, scanChip; public Button scanBack;
        // Info Overlay
        public RectTransform info; public Button infoBackArrow, infoModel, infoDetail, infoPick, infoScanner;
        public TextMeshProUGUI infoLabel, infoIndex, infoName, infoSci, infoCatText, infoDesc, infoHabitat, infoFact;
        public GameObject infoCatChip; public Image infoThumb;
        // Picker
        public RectTransform picker; public Button pickerClose; public Button[] pickerCards = new Button[10];
        // Preview 3D
        public RectTransform preview; public Button previewReset, previewClose; public TextMeshProUGUI previewName;
        // Detail
        public RectTransform detail; public Button detailBack; public TextMeshProUGUI detailName, detailBody; public ScrollRect detailScroll;
        // About
        public RectTransform about; public Button aboutBack; public TextMeshProUGUI aboutBody; public ScrollRect aboutScroll;
        // Quiz
        public RectTransform quiz; public Button quizBack, quizNext; public RectTransform quizFill; public Image quizFeedbackBox;
        public TextMeshProUGUI quizProgress, quizQuestion, quizFbTitle, quizFbBody, quizNextLabel;
        public Button[] quizAnswers = new Button[4]; public TextMeshProUGUI[] quizAnswerTexts = new TextMeshProUGUI[4];
        public TextMeshProUGUI[] quizStateTexts = new TextMeshProUGUI[4];
        // Result
        public RectTransform result; public Button resAgain, resHome; public TextMeshProUGUI resScore, resSummary, resCorrect, resWrong;
        // Lost banner
        public RectTransform lost;
    }

    // =====================================================================
    [MenuItem("Tools/AR Ocean/Bangun UI")]
    public static void Build()
    {
        missing.Clear();
        LoadFonts();

        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            EditorUtility.DisplayDialog("AR Ocean", "Canvas tidak ditemukan di scene.", "OK");
            return;
        }
        RectTransform canvasRt = canvas.GetComponent<RectTransform>();

        // Canvas: Overlay, Scale With Screen Size 1080x1920, cocokkan LEBAR (desain Figma 1080 lebar)
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler == null) scaler = canvas.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0f;
        if (canvas.GetComponent<GraphicRaycaster>() == null)
            canvas.gameObject.AddComponent<GraphicRaycaster>();

        // Bersihkan panel lama
        foreach (string n in PanelNames)
        {
            Transform old = canvas.transform.Find(n);
            if (old != null) Object.DestroyImmediate(old.gameObject);
        }
        Transform oldStatus = canvas.transform.Find("StatusText");
        if (oldStatus != null) oldStatus.gameObject.SetActive(false);

        // Aset
        Ctx c = new Ctx();
        c.round = GetRoundedRect();
        c.bgHome = Spr("BG_Home", 0);
        c.bgContent = Spr("BG_Content", 0);
        c.homeFull = Spr("Home_Full", 0);
        c.btnSecondary = Spr("Btn_Secondary", 44);
        c.bottomAction = Spr("Bottom_Action", 0);
        c.panelInfo = Spr("Panel_Info", 80);
        c.iconBack = Spr("Icon_Back", 0);
        c.icon3D = Spr("Icon_3D", 0);
        c.iconReset = Spr("Icon_Reset", 0);
        c.iconClose = Spr("Icon_Close", 0);
        c.iconTrophy = Spr("Icon_Trophy", 0);
        c.chipSearching = Spr("Chip_Searching", 0);
        c.chipFound = Spr("Chip_Found", 0);
        c.chipLost = Spr("Chip_Lost", 0);
        c.frame01 = Spr("Scan_Frame_01", 0);   // putih  = terdeteksi
        c.frame02 = Spr("Scan_Frame_02", 0);   // biru   = mencari
        c.frame03 = Spr("Scan_Frame_03", 0);   // merah  = hilang
        for (int i = 0; i < 10; i++) c.thumbs[i] = LoadThumb(i);

        Refs r = new Refs();

        // Area sentuh model (paling bawah, tombol tetap diprioritaskan)
        RectTransform touchArea = NewRect("ModelTouchArea", canvasRt);
        Stretch(touchArea);
        AddImage(touchArea, null, new Color(0, 0, 0, 0), true, false);
        ModelTouchController touchCtrl = touchArea.gameObject.AddComponent<ModelTouchController>();

        BuildHome(canvasRt, c, r);
        BuildScan(canvasRt, c, r);
        BuildInfo(canvasRt, c, r);
        BuildPicker(canvasRt, c, r);
        BuildPreview(canvasRt, c, r);
        BuildDetail(canvasRt, c, r);
        BuildAbout(canvasRt, c, r);
        BuildQuiz(canvasRt, c, r);
        BuildResult(canvasRt, c, r);
        BuildLost(canvasRt, c, r);

        touchArea.SetAsFirstSibling();

        // Awal: hanya Home yang aktif
        foreach (RectTransform p in new[] { r.scan, r.info, r.picker, r.preview, r.detail, r.about, r.quiz, r.result, r.lost })
            p.gameObject.SetActive(false);
        r.home.gameObject.SetActive(true);

        Wire(canvas, c, r, touchArea, touchCtrl);

        EditorUtility.SetDirty(canvas);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);

        string report = missing.Count == 0
            ? "UI selesai dibangun. Simpan scene (Ctrl+S) lalu coba Play."
            : "UI dibangun, tapi ada yang belum lengkap:\n- " + string.Join("\n- ", missing);
        Debug.Log("[AROceanUIBuilder] " + report);
        EditorUtility.DisplayDialog("AR Ocean", report, "OK");
    }

    // =====================================================================
    // HOME
    private static void BuildHome(RectTransform canvasRt, Ctx c, Refs r)
    {
        r.home = NewPanel("HomePanel", canvasRt);
        Background(r.home, c.bgHome, Navy);

        // Gambar Home Figma 1080x1920 di tengah, tombolnya berupa area ketuk transparan
        RectTransform full = NewRect("HomeFull", r.home);
        MC(full, 0, 1080, 1920);
        AddImage(full, c.homeFull, White, true, false);

        r.homeStart = HitBtn(full, "StartButton", 72, 1164, 936, 164);
        r.homeQuiz = HitBtn(full, "QuizButton", 72, 1352, 936, 144);
        r.homeAbout = HitBtn(full, "AboutButton", 72, 1520, 936, 144);
        r.homeQuit = HitBtn(full, "QuitButton", 380, 1699, 320, 116);
    }

    // SCAN MARKER
    private static void BuildScan(RectTransform canvasRt, Ctx c, Refs r)
    {
        r.scan = NewPanel("ScanPanel", canvasRt);

        RectTransform bar = TopBar(r.scan, c, "SCAN MARKER", true);

        RectTransform pill = NewRect("InstructionPill", r.scan);
        TC(pill, 330, 760, 84);
        AddImage(pill, c.round, WithAlpha(Navy, 0.88f), false, true);
        TextMeshProUGUI pt = Txt(pill, "Text", "Arahkan kamera ke marker", 36, White, TextAlignmentOptions.Center, FontStyles.Normal);
        Stretch(pt.rectTransform);

        RectTransform fr = NewRect("ScanFrame", r.scan);
        MC(fr, -20, 732, 732);
        r.scanFrame = AddImage(fr, c.frame02, White, false, false);

        RectTransform ch = NewRect("StatusChip", r.scan);
        Vector2 cs = SizeOf(c.chipSearching, new Vector2(378, 99));
        MC(ch, -440, cs.x, cs.y);
        r.scanChip = AddImage(ch, c.chipSearching, White, false, false);

        r.scanBack = BottomAction(r.scan, "BackButton", "Kembali ke Home", c, 70);
    }

    // INFO OVERLAY
    private static void BuildInfo(RectTransform canvasRt, Ctx c, Refs r)
    {
        r.info = NewPanel("InfoOverlayPanel", canvasRt);

        // Bar atas: panah kembali, judul, badge AR
        RectTransform bar = NewRect("TopBar", r.info);
        TC(bar, 90, 960, 150);
        AddImage(bar, Pick(c.panelInfo, c.round), WithAlpha(White, 0.92f), false, true);

        RectTransform arrow = NewRect("BackArrow", bar);
        TL(arrow, 30, 35, 80, 80);
        Image arrowImg = AddImage(arrow, c.iconBack, White, true, false);
        r.infoBackArrow = arrow.gameObject.AddComponent<Button>();
        r.infoBackArrow.targetGraphic = arrowImg;

        TextMeshProUGUI l = Txt(bar, "Label", "AR OCEAN EXPLORER", 26, CyanLight, TextAlignmentOptions.Left, FontStyles.Bold);
        l.characterSpacing = 6f;
        TL(l.rectTransform, 140, 28, 600, 36);
        TextMeshProUGUI s = Txt(bar, "Title", "Info Overlay", 40, White, TextAlignmentOptions.Left, FontStyles.Bold);
        TL(s.rectTransform, 140, 66, 600, 60);

        RectTransform badge = NewRect("Badge", bar);
        TR(badge, 30, 50, 90, 50);
        AddImage(badge, c.round, Cyan, false, true);
        TextMeshProUGUI bt = Txt(badge, "Text", "AR", 28, Navy, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(bt.rectTransform);

        // Chip "Marker terdeteksi" di atas lembar
        RectTransform chip = NewRect("StatusChip", r.info);
        Vector2 cs = SizeOf(c.chipFound, new Vector2(405, 99));
        BC(chip, 1075, cs.x, cs.y);
        AddImage(chip, c.chipFound, White, false, false);

        // Lembar bawah
        RectTransform sheet = NewRect("Sheet", r.info);
        Place(sheet, new Vector2(0.5f, 0), new Vector2(0, -60), new Vector2(1080, 1110));
        AddImage(sheet, Pick(c.panelInfo, c.round), White, true, true);

        r.infoLabel = Txt(sheet, "Label", "BIOTA", 28, CyanLight, TextAlignmentOptions.Left, FontStyles.Bold);
        r.infoLabel.characterSpacing = 4f;
        TL(r.infoLabel.rectTransform, 60, 40, 700, 40);
        r.infoIndex = Txt(sheet, "Index", "", 28, White, TextAlignmentOptions.Right, FontStyles.Normal);
        TR(r.infoIndex.rectTransform, 60, 40, 240, 40);

        RectTransform thumb = NewRect("Thumb", sheet);
        TL(thumb, 60, 100, 200, 200);
        r.infoThumb = AddImage(thumb, null, White, false, false);
        r.infoThumb.enabled = false;

        r.infoName = Txt(sheet, "Name", "", 56, White, TextAlignmentOptions.Left, FontStyles.Bold);
        TL(r.infoName.rectTransform, 290, 105, 730, 80);
        Auto(r.infoName, 32, 56);
        r.infoSci = Txt(sheet, "Scientific", "", 34, WithAlpha(White, 0.85f), TextAlignmentOptions.Left, FontStyles.Italic);
        TL(r.infoSci.rectTransform, 290, 185, 730, 50);
        Auto(r.infoSci, 22, 34);

        RectTransform cc = NewRect("CategoryChip", sheet);
        TL(cc, 290, 245, 340, 48);
        AddImage(cc, c.round, WithAlpha(Cyan, 0.28f), false, true);
        r.infoCatText = Txt(cc, "Text", "", 24, CyanLight, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(r.infoCatText.rectTransform);
        r.infoCatChip = cc.gameObject;

        r.infoDesc = Txt(sheet, "Description", "", 32, White, TextAlignmentOptions.TopLeft, FontStyles.Normal);
        TL(r.infoDesc.rectTransform, 60, 320, 960, 150);
        Auto(r.infoDesc, 22, 32);

        r.infoHabitat = InfoCard(sheet, "HabitatCard", "HABITAT", 60, c);
        r.infoFact = InfoCard(sheet, "FactCard", "FAKTA MENARIK", 550, c);

        r.infoModel = SpriteBtn(sheet, "ModelButton", "Lihat Model 3D", Pick(c.btnSecondary, c.round), Navy, 40);
        TL((RectTransform)r.infoModel.transform, 60, 695, 960, 110);
        AddIcon((RectTransform)r.infoModel.transform, c.icon3D, 40, 56);

        r.infoDetail = SolidBtn(sheet, "DetailButton", "Informasi Selengkapnya", c.round, Hex("0E4468"), White, 36);
        TL((RectTransform)r.infoDetail.transform, 60, 820, 960, 100);

        r.infoPick = SolidBtn(sheet, "PickButton", "Ganti Biota", c.round, WithAlpha(White, 0.14f), White, 32);
        TL((RectTransform)r.infoPick.transform, 60, 940, 470, 84);
        r.infoScanner = SolidBtn(sheet, "ScannerButton", "Kembali ke Scanner", c.round, WithAlpha(White, 0.14f), White, 32);
        TL((RectTransform)r.infoScanner.transform, 550, 940, 470, 84);
    }

    private static TextMeshProUGUI InfoCard(RectTransform sheet, string name, string title, float x, Ctx c)
    {
        RectTransform card = NewRect(name, sheet);
        TL(card, x, 485, 470, 190);
        AddImage(card, c.round, WithAlpha(White, 0.10f), false, true);
        TextMeshProUGUI t = Txt(card, "Title", title, 22, CyanLight, TextAlignmentOptions.Left, FontStyles.Bold);
        t.characterSpacing = 3f;
        TL(t.rectTransform, 24, 16, 420, 30);
        TextMeshProUGUI body = Txt(card, "Text", "", 28, White, TextAlignmentOptions.TopLeft, FontStyles.Normal);
        TL(body.rectTransform, 24, 52, 422, 126);
        Auto(body, 18, 28);
        return body;
    }

    // GANTI BIOTA (10 kartu)
    private static void BuildPicker(RectTransform canvasRt, Ctx c, Refs r)
    {
        r.picker = NewPanel("BiotaPickerPanel", canvasRt);

        RectTransform dim = NewRect("Dim", r.picker);
        Stretch(dim);
        AddImage(dim, null, new Color(0, 0, 0, 0.55f), true, false);

        RectTransform sheet = NewRect("Sheet", r.picker);
        Place(sheet, new Vector2(0.5f, 0), new Vector2(0, -60), new Vector2(1080, 900));
        AddImage(sheet, Pick(c.panelInfo, c.round), White, true, true);

        TextMeshProUGUI title = Txt(sheet, "Title", "Ganti Biota", 52, White, TextAlignmentOptions.Left, FontStyles.Bold);
        TL(title.rectTransform, 60, 45, 600, 80);

        r.pickerClose = SolidBtn(sheet, "CloseButton", "Tutup", c.round, WithAlpha(White, 0.18f), White, 34);
        TR((RectTransform)r.pickerClose.transform, 60, 45, 260, 80);

        RectTransform grid = NewRect("Grid", sheet);
        TL(grid, 37, 190, 1006, 514);
        GridLayoutGroup glg = grid.gameObject.AddComponent<GridLayoutGroup>();
        glg.cellSize = new Vector2(190, 250);
        glg.spacing = new Vector2(14, 14);
        glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        glg.constraintCount = 5;
        glg.childAlignment = TextAnchor.UpperLeft;

        for (int i = 0; i < BiotaNames.Length; i++)
        {
            RectTransform card = NewRect("Card_" + (i + 1).ToString("00"), grid);
            Image cardImg = AddImage(card, c.round, WithAlpha(White, 0.12f), true, true);
            Button b = card.gameObject.AddComponent<Button>();
            b.targetGraphic = cardImg;
            r.pickerCards[i] = b;

            RectTransform th = NewRect("Thumb", card);
            TC(th, 10, 170, 170);
            AddImage(th, c.thumbs[i], White, false, false);

            TextMeshProUGUI nm = Txt(card, "Name", BiotaNames[i], 24, White, TextAlignmentOptions.Center, FontStyles.Bold);
            BC(nm.rectTransform, 8, 186, 60);
            Auto(nm, 16, 24);
        }
    }

    // PREVIEW 3D
    private static void BuildPreview(RectTransform canvasRt, Ctx c, Refs r)
    {
        r.preview = NewPanel("Preview3DPanel", canvasRt);
        TopBar(r.preview, c, "Preview 3D", true);

        RectTransform np = NewRect("NamePill", r.preview);
        TC(np, 290, 760, 190);
        AddImage(np, c.round, WithAlpha(Navy, 0.85f), false, true);
        TextMeshProUGUI lab = Txt(np, "Label", "BIOTA LAUT", 24, CyanLight, TextAlignmentOptions.Center, FontStyles.Bold);
        lab.characterSpacing = 6f;
        TC(lab.rectTransform, 24, 700, 36);
        r.previewName = Txt(np, "Name", "", 64, White, TextAlignmentOptions.Center, FontStyles.Bold);
        TC(r.previewName.rectTransform, 70, 700, 100);
        Auto(r.previewName, 36, 64);

        RectTransform hp = NewRect("HintPill", r.preview);
        BC(hp, 330, 860, 130);
        AddImage(hp, c.round, WithAlpha(Navy, 0.88f), false, true);
        TextMeshProUGUI h1 = Txt(hp, "Label", "KONTROL MODEL", 22, CyanLight, TextAlignmentOptions.Center, FontStyles.Bold);
        h1.characterSpacing = 6f;
        TC(h1.rectTransform, 20, 800, 30);
        TextMeshProUGUI h2 = Txt(hp, "Text", "Geser untuk memutar, cubit untuk zoom", 32, White, TextAlignmentOptions.Center, FontStyles.Normal);
        TC(h2.rectTransform, 62, 820, 50);

        r.previewReset = SolidBtn(r.preview, "ResetButton", "Reset", c.round, WithAlpha(Navy, 0.92f), White, 40);
        Place((RectTransform)r.previewReset.transform, new Vector2(0.5f, 0), new Vector2(-250, 140), new Vector2(460, 120));
        AddIcon((RectTransform)r.previewReset.transform, c.iconReset, 40, 52);

        r.previewClose = SpriteBtn(r.preview, "CloseButton", "Tutup", Pick(c.btnSecondary, c.round), Navy, 40);
        Place((RectTransform)r.previewClose.transform, new Vector2(0.5f, 0), new Vector2(250, 140), new Vector2(460, 120));
        AddIcon((RectTransform)r.previewClose.transform, c.iconClose, 40, 52);
    }

    // INFORMASI SELENGKAPNYA
    private static void BuildDetail(RectTransform canvasRt, Ctx c, Refs r)
    {
        r.detail = NewPanel("DetailPanel", canvasRt);
        Background(r.detail, c.bgHome, Navy);

        TextMeshProUGUI lab = Txt(r.detail, "Label", "AR OCEAN EXPLORER", 26, CyanLight, TextAlignmentOptions.Left, FontStyles.Bold);
        lab.characterSpacing = 6f;
        TL(lab.rectTransform, 60, 85, 800, 40);
        TextMeshProUGUI t1 = Txt(r.detail, "Title", "Informasi Selengkapnya", 52, White, TextAlignmentOptions.Left, FontStyles.Bold);
        TL(t1.rectTransform, 60, 135, 960, 70);
        r.detailName = Txt(r.detail, "Name", "", 96, White, TextAlignmentOptions.Left, FontStyles.Bold);
        TL(r.detailName.rectTransform, 60, 205, 960, 130);
        Auto(r.detailName, 52, 96);
        TextMeshProUGUI sub = Txt(r.detail, "Subtitle", "Kenali ancamannya. Bantu jaga kehidupannya.", 32, WithAlpha(White, 0.85f), TextAlignmentOptions.Left, FontStyles.Normal);
        TL(sub.rectTransform, 60, 340, 960, 50);

        RectTransform card = WhiteCard(r.detail, c, 60, 430, 60, 300);
        r.detailScroll = BuildScroll(card, Hex("1F3F57"), 32, out r.detailBody);

        r.detailBack = SpriteBtn(r.detail, "BackButton", "Kembali", Pick(c.btnSecondary, c.round), Navy, 44);
        BC((RectTransform)r.detailBack.transform, 120, 960, 130);
        AddIcon((RectTransform)r.detailBack.transform, c.iconBack, 40, 48);

        TextMeshProUGUI foot = Txt(r.detail, "Footer", "Laut yang sehat, kehidupan yang terjaga.", 26, WithAlpha(White, 0.8f), TextAlignmentOptions.Center, FontStyles.Normal);
        BC(foot.rectTransform, 55, 960, 40);
    }

    // TENTANG APLIKASI
    private static void BuildAbout(RectTransform canvasRt, Ctx c, Refs r)
    {
        r.about = NewPanel("AboutPanel", canvasRt);
        Background(r.about, c.bgHome, Navy);

        TextMeshProUGUI lab = Txt(r.about, "Label", "AR OCEAN EXPLORER", 26, CyanLight, TextAlignmentOptions.Left, FontStyles.Bold);
        lab.characterSpacing = 6f;
        TL(lab.rectTransform, 60, 85, 800, 40);
        TextMeshProUGUI t1 = Txt(r.about, "Title", "Tentang Aplikasi", 64, White, TextAlignmentOptions.Left, FontStyles.Bold);
        TL(t1.rectTransform, 60, 135, 960, 90);
        TextMeshProUGUI sub = Txt(r.about, "Subtitle", "Kenali laut. Jelajahi. Ikut menjaga.", 32, WithAlpha(White, 0.85f), TextAlignmentOptions.Left, FontStyles.Normal);
        TL(sub.rectTransform, 60, 230, 960, 50);

        RectTransform card = WhiteCard(r.about, c, 60, 320, 60, 300);
        r.aboutScroll = BuildScroll(card, Hex("1F3F57"), 30, out r.aboutBody);

        r.aboutBack = SpriteBtn(r.about, "BackButton", "Kembali", Pick(c.btnSecondary, c.round), Navy, 44);
        BC((RectTransform)r.aboutBack.transform, 120, 960, 130);
        AddIcon((RectTransform)r.aboutBack.transform, c.iconBack, 40, 48);

        TextMeshProUGUI foot = Txt(r.about, "Footer", "Laut yang sehat, kehidupan yang terjaga.", 26, WithAlpha(White, 0.8f), TextAlignmentOptions.Center, FontStyles.Normal);
        BC(foot.rectTransform, 55, 960, 40);
    }

    // OCEAN QUIZ
    private static void BuildQuiz(RectTransform canvasRt, Ctx c, Refs r)
    {
        r.quiz = NewPanel("QuizPanel", canvasRt);
        Background(r.quiz, c.bgContent, Navy);

        RectTransform arrow = NewRect("BackArrow", r.quiz);
        TL(arrow, 40, 50, 80, 80);
        Image arrowImg = AddImage(arrow, c.iconBack, White, true, false);
        r.quizBack = arrow.gameObject.AddComponent<Button>();
        r.quizBack.targetGraphic = arrowImg;

        TextMeshProUGUI lab = Txt(r.quiz, "Label", "AR OCEAN EXPLORER", 26, CyanLight, TextAlignmentOptions.Left, FontStyles.Bold);
        lab.characterSpacing = 6f;
        TL(lab.rectTransform, 60, 140, 700, 36);
        TextMeshProUGUI title = Txt(r.quiz, "Title", "OCEAN QUIZ", 76, White, TextAlignmentOptions.Left, FontStyles.Bold);
        TL(title.rectTransform, 60, 175, 700, 100);
        TextMeshProUGUI sub = Txt(r.quiz, "Subtitle", "Jelajahi laut, uji pengetahuanmu.", 30, WithAlpha(White, 0.8f), TextAlignmentOptions.Left, FontStyles.Normal);
        TL(sub.rectTransform, 60, 285, 860, 40);

        RectTransform badge = NewRect("ProgressBadge", r.quiz);
        TR(badge, 60, 195, 170, 70);
        AddImage(badge, c.round, Coral, false, true);
        r.quizProgress = Txt(badge, "Text", "1/10", 36, Navy, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(r.quizProgress.rectTransform);

        RectTransform track = NewRect("ProgressTrack", r.quiz);
        TL(track, 60, 345, 960, 14);
        AddImage(track, null, WithAlpha(White, 0.2f), false, false);
        RectTransform fill = NewRect("Fill", track);
        fill.anchorMin = new Vector2(0, 0);
        fill.anchorMax = new Vector2(0.1f, 1);
        fill.offsetMin = Vector2.zero;
        fill.offsetMax = Vector2.zero;
        AddImage(fill, null, Cyan, false, false);
        r.quizFill = fill;

        RectTransform qcard = NewRect("QuestionCard", r.quiz);
        TL(qcard, 60, 385, 960, 300);
        AddImage(qcard, c.round, Hex("F2FAFD"), false, true);
        TextMeshProUGUI ql = Txt(qcard, "Label", "TENTANG BIOTA LAUT", 24, Cyan, TextAlignmentOptions.Left, FontStyles.Bold);
        ql.characterSpacing = 4f;
        TL(ql.rectTransform, 40, 30, 800, 30);
        r.quizQuestion = Txt(qcard, "Question", "", 42, Navy, TextAlignmentOptions.TopLeft, FontStyles.Bold);
        TL(r.quizQuestion.rectTransform, 40, 70, 880, 170);
        Auto(r.quizQuestion, 28, 42);
        TextMeshProUGUI hint = Txt(qcard, "Hint", "Pilih satu jawaban yang paling tepat.", 28, Hex("5C7A8C"), TextAlignmentOptions.Left, FontStyles.Normal);
        TL(hint.rectTransform, 40, 245, 880, 40);

        string[] letters = { "A", "B", "C", "D" };
        for (int i = 0; i < 4; i++)
        {
            RectTransform row = NewRect("Answer_" + letters[i], r.quiz);
            TL(row, 60, 715 + i * 130, 960, 115);
            Image rowImg = AddImage(row, c.round, Cyan, true, true);
            Button b = row.gameObject.AddComponent<Button>();
            b.targetGraphic = rowImg;
            b.transition = Selectable.Transition.None;
            r.quizAnswers[i] = b;

            RectTransform lt = NewRect("Letter", row);
            TL(lt, 18, 22, 70, 70);
            AddImage(lt, c.round, Navy, false, true);
            TextMeshProUGUI ltx = Txt(lt, "Text", letters[i], 40, White, TextAlignmentOptions.Center, FontStyles.Bold);
            Stretch(ltx.rectTransform);

            r.quizAnswerTexts[i] = Txt(row, "Text", "", 38, Navy, TextAlignmentOptions.Left, FontStyles.Normal);
            TL(r.quizAnswerTexts[i].rectTransform, 110, 20, 640, 76);
            Auto(r.quizAnswerTexts[i], 22, 38);

            r.quizStateTexts[i] = Txt(row, "State", "", 28, Navy, TextAlignmentOptions.Right, FontStyles.Bold);
            TR(r.quizStateTexts[i].rectTransform, 30, 35, 170, 46);
        }

        RectTransform fb = NewRect("Feedback", r.quiz);
        TL(fb, 60, 1250, 960, 230);
        r.quizFeedbackBox = AddImage(fb, c.round, Hex("1B4D6F"), false, true);
        r.quizFbTitle = Txt(fb, "Title", "", 32, White, TextAlignmentOptions.TopLeft, FontStyles.Bold);
        TL(r.quizFbTitle.rectTransform, 30, 20, 900, 70);
        Auto(r.quizFbTitle, 22, 32);
        r.quizFbBody = Txt(fb, "Body", "", 28, White, TextAlignmentOptions.TopLeft, FontStyles.Normal);
        TL(r.quizFbBody.rectTransform, 30, 95, 900, 125);
        Auto(r.quizFbBody, 18, 28);

        r.quizNext = SpriteBtn(r.quiz, "NextButton", "Lanjut", Pick(c.btnSecondary, c.round), Navy, 44);
        BC((RectTransform)r.quizNext.transform, 100, 960, 130);
        r.quizNextLabel = r.quizNext.GetComponentInChildren<TextMeshProUGUI>();
    }

    // HASIL KUIS
    private static void BuildResult(RectTransform canvasRt, Ctx c, Refs r)
    {
        r.result = NewPanel("QuizResultPanel", canvasRt);
        Background(r.result, c.bgContent, Navy);

        TextMeshProUGUI lab = Txt(r.result, "Label", "AR OCEAN EXPLORER", 26, CyanLight, TextAlignmentOptions.Left, FontStyles.Bold);
        lab.characterSpacing = 6f;
        TL(lab.rectTransform, 60, 100, 700, 36);
        TextMeshProUGUI title = Txt(r.result, "Title", "HASIL KUIS", 76, White, TextAlignmentOptions.Left, FontStyles.Bold);
        TL(title.rectTransform, 60, 135, 960, 100);
        TextMeshProUGUI sub = Txt(r.result, "Subtitle", "Semua soal telah kamu selesaikan.", 30, WithAlpha(White, 0.8f), TextAlignmentOptions.Left, FontStyles.Normal);
        TL(sub.rectTransform, 60, 245, 960, 40);

        RectTransform tr = NewRect("Trophy", r.result);
        TC(tr, 320, 300, 300);
        AddImage(tr, c.iconTrophy, White, false, false);

        TextMeshProUGUI hebat = Txt(r.result, "Praise", "Hebat, Penjelajah Laut!", 46, White, TextAlignmentOptions.Center, FontStyles.Bold);
        TC(hebat.rectTransform, 640, 960, 70);

        RectTransform card = NewRect("ScoreCard", r.result);
        TC(card, 740, 960, 520);
        AddImage(card, c.round, White, false, true);
        TextMeshProUGUI sl = Txt(card, "Label", "SKOR AKHIR", 26, Cyan, TextAlignmentOptions.Center, FontStyles.Bold);
        sl.characterSpacing = 6f;
        TC(sl.rectTransform, 30, 900, 40);
        r.resScore = Txt(card, "Score", "0", 150, Navy, TextAlignmentOptions.Center, FontStyles.Bold);
        TC(r.resScore.rectTransform, 65, 900, 200);
        r.resSummary = Txt(card, "Summary", "", 36, Navy, TextAlignmentOptions.Center, FontStyles.Bold);
        TC(r.resSummary.rectTransform, 280, 900, 50);
        TextMeshProUGUI mot = Txt(card, "Motivation", "Terus belajar dan jadi sahabat laut!", 28, Hex("5C7A8C"), TextAlignmentOptions.Center, FontStyles.Normal);
        TC(mot.rectTransform, 335, 900, 45);
        r.resCorrect = Txt(card, "Correct", "", 36, Cyan, TextAlignmentOptions.Left, FontStyles.Bold);
        TL(r.resCorrect.rectTransform, 120, 420, 350, 60);
        r.resWrong = Txt(card, "Wrong", "", 36, Hex("5C7A8C"), TextAlignmentOptions.Right, FontStyles.Bold);
        TR(r.resWrong.rectTransform, 120, 420, 350, 60);

        r.resAgain = SpriteBtn(r.result, "AgainButton", "Ulangi Kuis", Pick(c.btnSecondary, c.round), Navy, 44);
        BC((RectTransform)r.resAgain.transform, 270, 960, 130);
        r.resHome = SolidBtn(r.result, "HomeButton", "Kembali ke Menu Utama", c.round, WithAlpha(Navy, 0.92f), White, 38);
        BC((RectTransform)r.resHome.transform, 110, 960, 120);
    }

    // BANNER MARKER HILANG
    private static void BuildLost(RectTransform canvasRt, Ctx c, Refs r)
    {
        r.lost = NewPanel("TrackingLostBanner", canvasRt);

        RectTransform fr = NewRect("LostFrame", r.lost);
        MC(fr, -20, 732, 732);
        AddImage(fr, c.frame03, White, false, false);

        RectTransform ch = NewRect("LostChip", r.lost);
        Vector2 cs = SizeOf(c.chipLost, new Vector2(342, 99));
        TC(ch, 520, cs.x, cs.y);
        AddImage(ch, c.chipLost, White, false, false);

        RectTransform msg = NewRect("LostMessage", r.lost);
        TC(msg, 635, 820, 90);
        AddImage(msg, c.round, WithAlpha(Navy, 0.88f), false, true);
        TextMeshProUGUI t = Txt(msg, "Text", "Arahkan kamera kembali ke marker", 34, White, TextAlignmentOptions.Center, FontStyles.Normal);
        Stretch(t.rectTransform);
    }

    // =====================================================================
    // SAMBUNGAN KOMPONEN
    private static void Wire(Canvas canvas, Ctx c, Refs r, RectTransform touchArea, ModelTouchController touchCtrl)
    {
        ARModelController ar = Object.FindFirstObjectByType<ARModelController>();
        GameObject host = ar != null ? ar.gameObject : null;
        if (host == null)
        {
            missing.Add("ARModelController (komponen di GameManager) tidak ditemukan");
            host = new GameObject("GameManager");
        }

        // Komponen di GameManager
        if (Object.FindFirstObjectByType<BiotaInfoManager>() == null) host.AddComponent<BiotaInfoManager>();
        if (Object.FindFirstObjectByType<MarkerBiotaLinker>() == null) host.AddComponent<MarkerBiotaLinker>();

        // Komponen di objek UIManager
        UIManager ui = Object.FindFirstObjectByType<UIManager>();
        if (ui == null) ui = new GameObject("UIManager").AddComponent<UIManager>();
        InformationController info = ui.GetComponent<InformationController>();
        if (info == null) info = ui.gameObject.AddComponent<InformationController>();
        QuizManager quiz = ui.GetComponent<QuizManager>();
        if (quiz == null) quiz = ui.gameObject.AddComponent<QuizManager>();
        AboutController about = r.about.GetComponent<AboutController>();
        if (about == null) about = r.about.gameObject.AddComponent<AboutController>();

        // ----- UIManager -----
        SerializedObject so = new SerializedObject(ui);
        SetRef(so, "quizManager", quiz);
        SetRef(so, "homePanel", r.home.gameObject);
        SetRef(so, "scanPanel", r.scan.gameObject);
        SetRef(so, "infoPanel", r.info.gameObject);
        SetRef(so, "pickerPanel", r.picker.gameObject);
        SetRef(so, "previewPanel", r.preview.gameObject);
        SetRef(so, "detailPanel", r.detail.gameObject);
        SetRef(so, "aboutPanel", r.about.gameObject);
        SetRef(so, "quizPanel", r.quiz.gameObject);
        SetRef(so, "quizResultPanel", r.result.gameObject);
        SetRef(so, "trackingLostBanner", r.lost.gameObject);
        SetRef(so, "modelTouchArea", touchArea.gameObject);
        SetRef(so, "scanFrameImage", r.scanFrame);
        SetRef(so, "statusChipImage", r.scanChip);
        SetRef(so, "frameSearching", c.frame02);
        SetRef(so, "frameFound", c.frame01);
        SetRef(so, "chipSearching", c.chipSearching);
        SetRef(so, "chipFound", c.chipFound);
        so.ApplyModifiedPropertiesWithoutUndo();

        // ----- InformationController -----
        SerializedObject si = new SerializedObject(info);
        SetRef(si, "overlayLabel", r.infoLabel);
        SetRef(si, "overlayIndex", r.infoIndex);
        SetRef(si, "overlayThumb", r.infoThumb);
        SetRef(si, "overlayName", r.infoName);
        SetRef(si, "overlayScientific", r.infoSci);
        SetRef(si, "overlayCategoryChip", r.infoCatChip);
        SetRef(si, "overlayCategoryText", r.infoCatText);
        SetRef(si, "overlayDescription", r.infoDesc);
        SetRef(si, "overlayHabitat", r.infoHabitat);
        SetRef(si, "overlayFact", r.infoFact);
        SetRef(si, "modelButton", r.infoModel);
        SetRef(si, "detailButton", r.infoDetail);
        SetRef(si, "previewName", r.previewName);
        SetRef(si, "detailName", r.detailName);
        SetRef(si, "detailBody", r.detailBody);
        SetRef(si, "detailScroll", r.detailScroll);
        SetRefs(si, "thumbnails", Objs(c.thumbs));
        si.ApplyModifiedPropertiesWithoutUndo();

        // ----- QuizManager -----
        SerializedObject sq = new SerializedObject(quiz);
        SetRef(sq, "progressText", r.quizProgress);
        SetRef(sq, "questionText", r.quizQuestion);
        SetRef(sq, "progressFill", r.quizFill);
        SetRefs(sq, "answerButtons", Objs(r.quizAnswers));
        SetRefs(sq, "answerTexts", Objs(r.quizAnswerTexts));
        SetRefs(sq, "answerStateTexts", Objs(r.quizStateTexts));
        SetRef(sq, "feedbackBox", r.quizFeedbackBox);
        SetRef(sq, "feedbackTitle", r.quizFbTitle);
        SetRef(sq, "feedbackBody", r.quizFbBody);
        SetRef(sq, "nextButton", r.quizNext);
        SetRef(sq, "nextLabel", r.quizNextLabel);
        SetRef(sq, "scoreText", r.resScore);
        SetRef(sq, "summaryText", r.resSummary);
        SetRef(sq, "correctText", r.resCorrect);
        SetRef(sq, "wrongText", r.resWrong);
        sq.ApplyModifiedPropertiesWithoutUndo();

        // ----- AboutController -----
        SerializedObject sa = new SerializedObject(about);
        SetRef(sa, "bodyText", r.aboutBody);
        SetRef(sa, "scrollRect", r.aboutScroll);
        sa.ApplyModifiedPropertiesWithoutUndo();

        // ----- Tombol -----
        On(r.homeStart, ui.GoScan);
        On(r.homeQuiz, ui.GoQuiz);
        On(r.homeAbout, ui.GoAbout);
        On(r.homeQuit, ui.QuitApp);

        On(r.scanBack, ui.GoHome);

        On(r.infoBackArrow, ui.GoHome);
        On(r.infoModel, ui.GoPreview);
        On(r.infoDetail, ui.GoDetail);
        On(r.infoPick, ui.OpenPicker);
        On(r.infoScanner, ui.BackToScanner);

        On(r.pickerClose, ui.ClosePicker);
        for (int i = 0; i < r.pickerCards.Length; i++)
        {
            if (ar != null) OnInt(r.pickerCards[i], ar.ShowBiotaByIndex, i);
            On(r.pickerCards[i], ui.ClosePicker);
        }

        On(r.previewReset, touchCtrl.ResetModel);
        On(r.previewClose, ui.GoInfo);

        On(r.detailBack, ui.GoInfo);
        On(r.aboutBack, ui.GoHome);

        On(r.quizBack, ui.GoHome);
        for (int i = 0; i < r.quizAnswers.Length; i++) OnInt(r.quizAnswers[i], quiz.Answer, i);
        On(r.quizNext, quiz.Next);

        On(r.resAgain, ui.GoQuiz);
        On(r.resHome, ui.GoHome);

        EditorUtility.SetDirty(ui);
        EditorUtility.SetDirty(info);
        EditorUtility.SetDirty(quiz);
        EditorUtility.SetDirty(about);

        if (AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Resources/biota_data.json") == null)
            missing.Add("Assets/Resources/biota_data.json belum ada");
        if (AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Resources/quiz_data.json") == null)
            missing.Add("Assets/Resources/quiz_data.json belum ada");
        if (AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Resources/about_data.json") == null)
            missing.Add("Assets/Resources/about_data.json belum ada");
    }

    // =====================================================================
    // PEMBANTU: struktur UI
    private static RectTransform NewRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    private static RectTransform NewPanel(string name, RectTransform canvasRt)
    {
        RectTransform p = NewRect(name, canvasRt);
        Stretch(p);
        return p;
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    // Anchor dan pivot disamakan supaya posisi mudah dibayangkan
    private static void Place(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    private static void TL(RectTransform rt, float x, float y, float w, float h) { Place(rt, new Vector2(0, 1), new Vector2(x, -y), new Vector2(w, h)); }
    private static void TR(RectTransform rt, float x, float y, float w, float h) { Place(rt, new Vector2(1, 1), new Vector2(-x, -y), new Vector2(w, h)); }
    private static void TC(RectTransform rt, float y, float w, float h) { Place(rt, new Vector2(0.5f, 1), new Vector2(0, -y), new Vector2(w, h)); }
    private static void BC(RectTransform rt, float y, float w, float h) { Place(rt, new Vector2(0.5f, 0), new Vector2(0, y), new Vector2(w, h)); }
    private static void MC(RectTransform rt, float y, float w, float h) { Place(rt, new Vector2(0.5f, 0.5f), new Vector2(0, y), new Vector2(w, h)); }

    private static Image AddImage(RectTransform rt, Sprite sprite, Color color, bool raycast, bool sliced)
    {
        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        img.raycastTarget = raycast;
        if (sliced && sprite != null && sprite.border != Vector4.zero) img.type = Image.Type.Sliced;
        else img.preserveAspect = true;
        return img;
    }

    private static void Background(RectTransform panel, Sprite bg, Color fallback)
    {
        RectTransform rt = NewRect("Background", panel);
        Stretch(rt);
        Image img = AddImage(rt, bg, bg != null ? White : fallback, true, false);
        img.preserveAspect = false;
    }

    private static TextMeshProUGUI Txt(RectTransform parent, string name, string text, float size,
        Color color, TextAlignmentOptions align, FontStyles style)
    {
        RectTransform rt = NewRect(name, parent);
        TextMeshProUGUI t = rt.gameObject.AddComponent<TextMeshProUGUI>();

        bool bold = (style & FontStyles.Bold) != 0;
        if (bold && fontBold != null)
        {
            t.font = fontBold;
            style &= ~FontStyles.Bold;
        }
        else if (fontRegular != null)
        {
            t.font = fontRegular;
        }

        t.text = text;
        t.fontSize = size;
        t.color = color;
        t.alignment = align;
        t.fontStyle = style;
        t.raycastTarget = false;
        return t;
    }

    private static void Auto(TextMeshProUGUI t, float min, float max)
    {
        t.enableAutoSizing = true;
        t.fontSizeMin = min;
        t.fontSizeMax = max;
    }

    private static Button HitBtn(RectTransform parent, string name, float x, float y, float w, float h)
    {
        RectTransform rt = NewRect(name, parent);
        TL(rt, x, y, w, h);
        Image img = AddImage(rt, null, new Color(0, 0, 0, 0), true, false);
        Button b = rt.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        b.transition = Selectable.Transition.None;
        return b;
    }

    private static Button SolidBtn(RectTransform parent, string name, string label, Sprite round,
        Color fill, Color textColor, float fontSize)
    {
        RectTransform rt = NewRect(name, parent);
        Image img = AddImage(rt, round, fill, true, true);
        Button b = rt.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        TextMeshProUGUI t = Txt(rt, "Label", label, fontSize, textColor, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(t.rectTransform);
        return b;
    }

    private static Button SpriteBtn(RectTransform parent, string name, string label, Sprite sprite,
        Color textColor, float fontSize)
    {
        RectTransform rt = NewRect(name, parent);
        Image img = AddImage(rt, sprite, White, true, true);
        Button b = rt.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        TextMeshProUGUI t = Txt(rt, "Label", label, fontSize, textColor, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(t.rectTransform);
        return b;
    }

    private static void AddIcon(RectTransform parent, Sprite icon, float x, float size)
    {
        if (icon == null) return;
        RectTransform rt = NewRect("Icon", parent);
        Place(rt, new Vector2(0, 0.5f), new Vector2(x, 0), new Vector2(size, size));
        AddImage(rt, icon, White, false, false);
    }

    // Tombol dari gambar "Bottom Action" Figma (tulisan "Kembali ke Home" sudah ada di gambar)
    private static Button BottomAction(RectTransform parent, string name, string fallbackLabel, Ctx c, float y)
    {
        RectTransform rt = NewRect(name, parent);
        if (c.bottomAction == null)
        {
            Object.DestroyImmediate(rt.gameObject);
            Button fb = SolidBtn(parent, name, fallbackLabel, c.round, WithAlpha(Navy, 0.9f), White, 40);
            BC((RectTransform)fb.transform, y, 900, 120);
            return fb;
        }

        Vector2 sz = SizeOf(c.bottomAction, new Vector2(1080, 160));
        if (sz.x > 1080f) { sz.y *= 1080f / sz.x; sz.x = 1080f; }
        BC(rt, y, sz.x, sz.y);
        Image img = AddImage(rt, c.bottomAction, White, true, false);
        Button b = rt.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        return b;
    }

    // Bar judul di atas (Scan Marker dan Preview 3D)
    private static RectTransform TopBar(RectTransform parent, Ctx c, string title, bool centered)
    {
        RectTransform bar = NewRect("TopBar", parent);
        TC(bar, 90, 860, 190);
        AddImage(bar, Pick(c.panelInfo, c.round), WithAlpha(White, 0.92f), false, true);

        TextMeshProUGUI l = Txt(bar, "Label", "AR OCEAN EXPLORER", 26, CyanLight, TextAlignmentOptions.Center, FontStyles.Normal);
        l.characterSpacing = 8f;
        TC(l.rectTransform, 26, 800, 40);
        TextMeshProUGUI t = Txt(bar, "Title", title, 60, White, TextAlignmentOptions.Center, FontStyles.Bold);
        TC(t.rectTransform, 70, 800, 100);
        Auto(t, 36, 60);
        return bar;
    }

    private static RectTransform WhiteCard(RectTransform parent, Ctx c, float left, float top, float right, float bottom)
    {
        RectTransform card = NewRect("Card", parent);
        card.anchorMin = new Vector2(0, 0);
        card.anchorMax = new Vector2(1, 1);
        card.offsetMin = new Vector2(left, bottom);
        card.offsetMax = new Vector2(-right, -top);
        AddImage(card, c.round, White, false, true);
        return card;
    }

    private static ScrollRect BuildScroll(RectTransform card, Color textColor, float fontSize, out TextMeshProUGUI body)
    {
        RectTransform scrollRt = NewRect("Scroll", card);
        scrollRt.anchorMin = Vector2.zero;
        scrollRt.anchorMax = Vector2.one;
        scrollRt.offsetMin = new Vector2(40, 40);
        scrollRt.offsetMax = new Vector2(-40, -40);
        AddImage(scrollRt, null, new Color(0, 0, 0, 0), true, false);
        ScrollRect sr = scrollRt.gameObject.AddComponent<ScrollRect>();

        RectTransform vp = NewRect("Viewport", scrollRt);
        Stretch(vp);
        vp.gameObject.AddComponent<RectMask2D>();

        body = Txt(vp, "Content", "", fontSize, textColor, TextAlignmentOptions.TopLeft, FontStyles.Normal);
        RectTransform b = body.rectTransform;
        b.anchorMin = new Vector2(0, 1);
        b.anchorMax = new Vector2(1, 1);
        b.pivot = new Vector2(0.5f, 1);
        b.anchoredPosition = Vector2.zero;
        b.sizeDelta = Vector2.zero;
        ContentSizeFitter fit = b.gameObject.AddComponent<ContentSizeFitter>();
        fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        sr.viewport = vp;
        sr.content = b;
        sr.horizontal = false;
        sr.vertical = true;
        sr.movementType = ScrollRect.MovementType.Clamped;
        sr.scrollSensitivity = 40f;
        return sr;
    }

    // PEMBANTU: sambungan
    private static void SetRef(SerializedObject so, string prop, Object value)
    {
        SerializedProperty p = so.FindProperty(prop);
        if (p == null)
        {
            missing.Add("Field tidak ditemukan: " + so.targetObject.GetType().Name + "." + prop);
            return;
        }
        p.objectReferenceValue = value;
    }

    private static void SetRefs(SerializedObject so, string prop, Object[] values)
    {
        SerializedProperty p = so.FindProperty(prop);
        if (p == null)
        {
            missing.Add("Field tidak ditemukan: " + so.targetObject.GetType().Name + "." + prop);
            return;
        }
        p.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++)
            p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
    }

    private static Object[] Objs<T>(T[] arr) where T : Object
    {
        Object[] o = new Object[arr.Length];
        for (int i = 0; i < arr.Length; i++) o[i] = arr[i];
        return o;
    }

    private static void On(Button b, UnityAction action)
    {
        if (b != null) UnityEventTools.AddPersistentListener(b.onClick, action);
    }

    private static void OnInt(Button b, UnityAction<int> action, int value)
    {
        if (b != null) UnityEventTools.AddIntPersistentListener(b.onClick, action, value);
    }

    // PEMBANTU: warna dan ukuran
    private static Vector2 SizeOf(Sprite s, Vector2 fallback)
    {
        return s != null ? new Vector2(s.rect.width, s.rect.height) : fallback;
    }

    private static Sprite Pick(Sprite a, Sprite b) { return a != null ? a : b; }

    private static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color c);
        return c;
    }

    private static Color WithAlpha(Color c, float a)
    {
        c.a = a;
        return c;
    }

    // PEMBANTU: aset
    private static void LoadFonts()
    {
        fontRegular = null;
        fontBold = null;
        foreach (string guid in AssetDatabase.FindAssets("t:TMP_FontAsset", new[] { "Assets/UI" }))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            string n = Path.GetFileNameWithoutExtension(p);
            TMP_FontAsset f = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(p);
            if (n.StartsWith("Poppins-Regular")) fontRegular = f;
            else if (n.StartsWith("Poppins-Bold")) fontBold = f;
            else if (n.StartsWith("Poppins-SemiBold") && fontBold == null) fontBold = f;
        }
        if (fontRegular == null)
            missing.Add("Font Poppins belum dibuat (klik kanan file .ttf > Create > TextMeshPro > Font Asset). Teks memakai font bawaan.");
    }

    private static string FindPath(string fileNameNoExt)
    {
        foreach (string guid in AssetDatabase.FindAssets(fileNameNoExt + " t:Texture2D", new[] { "Assets/UI" }))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            if (Path.GetFileNameWithoutExtension(p) == fileNameNoExt) return p;
        }
        return null;
    }

    // Memuat gambar sebagai Sprite (mengubah pengaturan impor kalau perlu), border = potongan 9-slice
    private static Sprite Spr(string fileNameNoExt, int border)
    {
        string p = FindPath(fileNameNoExt);
        if (p == null)
        {
            missing.Add("Aset tidak ditemukan di Assets/UI: " + fileNameNoExt);
            return null;
        }
        return SpriteAt(p, border);
    }

    private static Sprite SpriteAt(string path, int border)
    {
        TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp != null)
        {
            bool changed = false;
            if (imp.textureType != TextureImporterType.Sprite)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.mipmapEnabled = false;
                imp.alphaIsTransparency = true;
                changed = true;
            }
            Vector4 wanted = new Vector4(border, border, border, border);
            if (border > 0 && imp.spriteBorder != wanted)
            {
                imp.spriteBorder = wanted;
                changed = true;
            }
            if (changed) imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static Sprite LoadThumb(int index)
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/UI" }))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            string fn = Path.GetFileNameWithoutExtension(p).ToLowerInvariant();
            if (!fn.Contains("_img")) continue;
            foreach (string key in ThumbKeys[index])
                if (fn.Contains(key)) return SpriteAt(p, 0);
        }
        missing.Add("Thumbnail tidak ditemukan: " + BiotaNames[index]);
        return null;
    }

    // Kotak membulat putih 128x128 (9-slice), warna diatur lewat Image.color.
    // Hanya dipakai untuk kartu, bar, dan baris jawaban yang tidak ada di ekspor Figma.
    private static Sprite GetRoundedRect()
    {
        const string path = "Assets/UI/Generated/RoundedRect.png";
        if (!File.Exists(path))
        {
            Directory.CreateDirectory("Assets/UI/Generated");
            const int size = 128;
            const int radius = 48;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float px = x + 0.5f;
                    float py = y + 0.5f;
                    float cx = Mathf.Clamp(px, radius, size - radius);
                    float cy = Mathf.Clamp(py, radius, size - radius);
                    float d = Vector2.Distance(new Vector2(px, py), new Vector2(cx, cy));
                    float a = Mathf.Clamp01(radius - d + 0.5f);
                    tex.SetPixel(x, y, new Color(1, 1, 1, a));
                }
            }
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);

            TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.spriteBorder = new Vector4(radius, radius, radius, radius);
                imp.mipmapEnabled = false;
                imp.alphaIsTransparency = true;
                imp.SaveAndReimport();
            }
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
#endif
