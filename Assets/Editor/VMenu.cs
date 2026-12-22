using System.Linq;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Geçici: ayarlar menüsü, giriş sahnesi ve jenerik kurulumu
public static class VMenu
{
    static readonly Color Lacivert = new Color(0.043f, 0.102f, 0.18f), Altin = new Color(0.91f, 0.75f, 0.43f), AltinKoyu = new Color(0.62f, 0.48f, 0.24f);
    static TMP_FontAsset Inter => AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/UI/Fonts/Inter SDF.asset");
    static Sprite Spr(string ad, bool dilim = false)
    {
        var yol = "Assets/UI/Resimler/" + ad + ".png"; var im = (TextureImporter)AssetImporter.GetAtPath(yol);
        if (im.textureType != TextureImporterType.Sprite || im.spriteImportMode != SpriteImportMode.Single || ((ad == "KartBeyaz" || ad == "KartCerceve") && im.spriteBorder == Vector4.zero)) { im.spriteImportMode = SpriteImportMode.Single; im.textureType = TextureImporterType.Sprite; im.alphaIsTransparency = true; im.mipmapEnabled = false; if (ad == "KartBeyaz" || ad == "KartCerceve") im.spriteBorder = new Vector4(22, 22, 22, 22); im.SaveAndReimport(); }
        return AssetDatabase.LoadAssetAtPath<Sprite>(yol);
    }
    static RectTransform R(string ad, Transform ust, Vector2 anc, Vector2 pos, Vector2 boy, Vector2? piv = null)
    {
        var g = new GameObject(ad, typeof(RectTransform)); g.layer = 5; var r = (RectTransform)g.transform; r.SetParent(ust, false);
        r.anchorMin = r.anchorMax = anc; r.pivot = piv ?? new Vector2(.5f, .5f); r.anchoredPosition = pos; r.sizeDelta = boy; return r;
    }
    static RectTransform Tam(string ad, Transform ust) { var r = R(ad, ust, Vector2.zero, Vector2.zero, Vector2.zero); r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; return r; }
    static Image Img(RectTransform r, Sprite s, Color c, bool dilimli = false) { var i = r.gameObject.AddComponent<Image>(); i.sprite = s; i.color = c; if (dilimli) i.type = Image.Type.Sliced; return i; }
    static TMP_Text Yazi(RectTransform r, string t, float boy, Color c, TextAlignmentOptions h = TextAlignmentOptions.Center, bool kalin = false, float aralik = 0)
    { var m = r.gameObject.AddComponent<TextMeshProUGUI>(); m.font = Inter; m.text = t; m.fontSize = boy; m.color = c; m.alignment = h; m.characterSpacing = aralik; if (kalin) m.fontStyle = FontStyles.Bold; m.raycastTarget = false; return m; }

    static Button Dugme(Transform ust, string ad, string yazi, Vector2 pos, Vector2 boy, bool dolu, Color? yaziRengi = null)
    {
        var r = R(ad, ust, new Vector2(.5f, .5f), pos, boy); var z = Img(r, Spr("KartBeyaz"), dolu ? Altin : new Color(1, 1, 1, .06f), true);
        if (!dolu) Img(Tam("Cerceve", r), Spr("KartCerceve"), new Color(Altin.r, Altin.g, Altin.b, .75f), true).raycastTarget = false;
        Yazi(Tam("Yazi", r), yazi, 30, yaziRengi ?? (dolu ? Lacivert : Color.white), kalin: true, aralik: 4);
        var b = r.gameObject.AddComponent<Button>(); b.targetGraphic = z; var cb = b.colors; cb.pressedColor = new Color(.8f, .8f, .8f); b.colors = cb; return b;
    }

    static Slider Kaydirici(Transform ust, string etiket, float y, float min, float max, out TMP_Text deger)
    {
        var satir = R(etiket, ust, new Vector2(.5f, 1), new Vector2(0, y), new Vector2(760, 70));
        Yazi(R("Etiket", satir, new Vector2(0, .5f), new Vector2(0, 0), new Vector2(240, 60), new Vector2(0, .5f)), etiket, 30, Color.white, TextAlignmentOptions.Left);
        deger = Yazi(R("Deger", satir, new Vector2(1, .5f), new Vector2(0, 0), new Vector2(110, 60), new Vector2(1, .5f)), "%100", 28, Altin, TextAlignmentOptions.Right, true);
        var sr = R("Kaydirici", satir, new Vector2(.5f, .5f), new Vector2(45, 0), new Vector2(340, 40)); var s = sr.gameObject.AddComponent<Slider>();
        var bg = Tam("Zemin", sr); bg.offsetMin = new Vector2(0, 14); bg.offsetMax = new Vector2(0, -14); Img(bg, Spr("KartBeyaz"), new Color(1, 1, 1, .14f), true);
        var dol = Tam("DoluAlan", sr); dol.offsetMin = new Vector2(0, 14); dol.offsetMax = new Vector2(-14, -14); var fill = Img(Tam("Dolu", dol), Spr("KartBeyaz"), Altin, true);
        var kol = Tam("KolAlani", sr); kol.offsetMin = new Vector2(14, 0); kol.offsetMax = new Vector2(-14, 0); var k = R("Kol", kol, Vector2.zero, Vector2.zero, new Vector2(40, 0)); var ki = Img(k, Spr("Daire"), Color.white);
        var kh = R("Halka", k, new Vector2(.5f, .5f), Vector2.zero, new Vector2(44, 44)); Img(kh, Spr("Halka"), Altin).raycastTarget = false;
        s.fillRect = (RectTransform)fill.transform; s.handleRect = k; s.targetGraphic = ki; s.minValue = min; s.maxValue = max; s.value = 1; s.direction = Slider.Direction.LeftToRight;
        return s;
    }

    public static string AyarlarKur()
    {
        var kok = new GameObject("AyarlarMenusu"); var cv = kok.AddComponent<Canvas>(); cv.renderMode = RenderMode.ScreenSpaceOverlay; cv.sortingOrder = 150;
        var cs = kok.AddComponent<CanvasScaler>(); cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; cs.referenceResolution = new Vector2(1920, 1080); cs.matchWidthOrHeight = .5f; kok.AddComponent<GraphicRaycaster>();
        var a = kok.AddComponent<Ayarlar>();
        // dişli
        var dr = R("Disli", kok.transform, new Vector2(1, 1), new Vector2(-28, -28), new Vector2(84, 84), new Vector2(1, 1)); var dz = Img(dr, Spr("Daire"), new Color(Lacivert.r, Lacivert.g, Lacivert.b, .85f));
        Img(R("Halka", dr, new Vector2(.5f, .5f), Vector2.zero, new Vector2(84, 84)), Spr("Halka"), Altin).raycastTarget = false;
        Img(R("Simge", dr, new Vector2(.5f, .5f), Vector2.zero, new Vector2(46, 46)), Spr("Simge_Disli"), Altin).raycastTarget = false;
        a.acButonu = dr.gameObject.AddComponent<Button>(); a.acButonu.targetGraphic = dz;
        // panel
        var p = Tam("Panel", kok.transform); Img(p, null, new Color(0.01f, 0.03f, 0.06f, .78f)); a.panel = p.gameObject;
        var kart = R("Kart", p, new Vector2(.5f, .5f), Vector2.zero, new Vector2(900, 800)); Img(kart, Spr("KartBeyaz"), new Color(Lacivert.r, Lacivert.g, Lacivert.b, 1f), true);
        Img(Tam("Cerceve", kart), Spr("KartCerceve"), new Color(Altin.r, Altin.g, Altin.b, .7f), true).raycastTarget = false;
        Img(R("Amblem", kart, new Vector2(.5f, 1), new Vector2(0, -70), new Vector2(84, 84)), Spr("Amblem"), Color.white).raycastTarget = false;
        Yazi(R("Baslik", kart, new Vector2(.5f, 1), new Vector2(0, -150), new Vector2(700, 60)), "AYARLAR", 46, Altin, kalin: true, aralik: 28);
        Img(R("Susleme", kart, new Vector2(.5f, 1), new Vector2(0, -192), new Vector2(620, 30)), Spr("Susleme"), Color.white).raycastTarget = false;
        a.genelSes = Kaydirici(kart, "Genel ses", -250, 0, 1, out a.genelYazi);
        a.ortamSes = Kaydirici(kart, "Ortam sesi", -330, 0, 1, out a.ortamYazi);
        a.konusmaSes = Kaydirici(kart, "Konuşma sesi", -410, 0, 1, out a.konusmaYazi);
        a.tusBoyutu = Kaydirici(kart, "Tuş boyutu", -490, 0.7f, 1.4f, out a.tusYazi);
        var ks = R("Kalite", kart, new Vector2(.5f, 1), new Vector2(0, -570), new Vector2(760, 70));
        Yazi(R("Etiket", ks, new Vector2(0, .5f), Vector2.zero, new Vector2(240, 60), new Vector2(0, .5f)), "Grafik", 30, Color.white, TextAlignmentOptions.Left);
        a.kaliteButonlari = new[] { Dugme(ks, "Dusuk", "DÜŞÜK", new Vector2(-40, 0), new Vector2(170, 62), false), Dugme(ks, "Orta", "ORTA", new Vector2(145, 0), new Vector2(170, 62), false), Dugme(ks, "Yuksek", "YÜKSEK", new Vector2(330, 0), new Vector2(170, 62), false) };
        Img(R("Susleme2", kart, new Vector2(.5f, 1), new Vector2(0, -632), new Vector2(620, 30)), Spr("Susleme"), new Color(1, 1, 1, .6f)).raycastTarget = false;
        a.anaMenuButonu = Dugme(kart, "AnaMenu", "ANA MENÜ", new Vector2(-280, -320), new Vector2(230, 76), false);
        a.cikisButonu = Dugme(kart, "Cikis", "OYUNDAN ÇIK", new Vector2(0, -320), new Vector2(300, 76), false, new Color(1, .62f, .55f));
        a.devamButonu = Dugme(kart, "Devam", "DEVAM", new Vector2(280, -320), new Vector2(230, 76), true);
        System.IO.Directory.CreateDirectory("Assets/Resources");
        PrefabUtility.SaveAsPrefabAsset(kok, "Assets/Resources/AyarlarMenusu.prefab"); Object.DestroyImmediate(kok);
        return "ayarlar prefab kuruldu";
    }

    // Menüyü ekran görüntüsü için geçici olarak sahneye koyar, açık panelle çeker
    public static string AyarlarResim()
    {
        var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/AyarlarMenusu.prefab"));
        g.GetComponent<Ayarlar>().panel.SetActive(true); var cv = g.GetComponent<Canvas>(); var cam = new GameObject("k").AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.3f, .35f, .4f);
        cv.renderMode = RenderMode.ScreenSpaceCamera; cv.worldCamera = cam; cv.planeDistance = 5;
        var rt = new RenderTexture(1920, 1080, 24); cam.targetTexture = rt; Canvas.ForceUpdateCanvases(); cam.Render(); cam.Render();
        RenderTexture.active = rt; var t = new Texture2D(1920, 1080, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0); RenderTexture.active = null;
        System.IO.File.WriteAllBytes("D:/AkinOs/scratch/kopru/ayarlar.png", t.EncodeToPNG());
        Object.DestroyImmediate(cam.gameObject); Object.DestroyImmediate(g); rt.Release(); return "resim";
    }
    static Sprite SprDuz(string ad)
    {
        var yol = "Assets/UI/Resimler/" + ad + ".png"; var im = (TextureImporter)AssetImporter.GetAtPath(yol);
        if (im.textureType != TextureImporterType.Sprite || im.spriteImportMode != SpriteImportMode.Single) { im.textureType = TextureImporterType.Sprite; im.spriteImportMode = SpriteImportMode.Single; im.alphaIsTransparency = true; im.mipmapEnabled = false; im.SaveAndReimport(); }
        return AssetDatabase.LoadAssetAtPath<Sprite>(yol);
    }
    // Video koordinatı (1280x720, üstten) → çapa
    static RectTransform VideoKutu(string ad, Transform ust, float x0, float y0, float x1, float y1)
    {
        var r = Tam(ad, ust); r.anchorMin = new Vector2(x0 / 1280f, 1 - y1 / 720f); r.anchorMax = new Vector2(x1 / 1280f, 1 - y0 / 720f); r.offsetMin = r.offsetMax = Vector2.zero; return r;
    }
    public static string GirisKur()
    {
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        var sc = UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single);
        var kam = new GameObject("Kamera"); var c = kam.AddComponent<Camera>(); c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = Color.black; kam.tag = "MainCamera"; kam.AddComponent<AudioListener>();
        const string rtYol = "Assets/EnterenceVideo/GirisVideo.renderTexture";
        var rt = AssetDatabase.LoadAssetAtPath<RenderTexture>(rtYol);
        if (rt == null) { rt = new RenderTexture(1280, 720, 0) { name = "GirisVideo" }; AssetDatabase.CreateAsset(rt, rtYol); }
        var vp = kam.AddComponent<UnityEngine.Video.VideoPlayer>(); vp.clip = AssetDatabase.LoadAssetAtPath<UnityEngine.Video.VideoClip>(AssetDatabase.FindAssets("t:VideoClip", new[] { "Assets/EnterenceVideo" }).Select(AssetDatabase.GUIDToAssetPath).First());
        vp.renderMode = UnityEngine.Video.VideoRenderMode.RenderTexture; vp.targetTexture = rt; vp.playOnAwake = false; vp.isLooping = false; vp.waitForFirstFrame = true; vp.audioOutputMode = UnityEngine.Video.VideoAudioOutputMode.Direct;
        var kok = new GameObject("Arayuz"); var cv = kok.AddComponent<Canvas>(); cv.renderMode = RenderMode.ScreenSpaceOverlay; var cs = kok.AddComponent<CanvasScaler>(); cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; cs.referenceResolution = new Vector2(1920, 1080); cs.matchWidthOrHeight = .5f; kok.AddComponent<GraphicRaycaster>();
        // video, ekranı kaplar (kenarlar taşabilir)
        var vr = R("Video", kok.transform, new Vector2(.5f, .5f), Vector2.zero, new Vector2(1920, 1080)); var raw = vr.gameObject.AddComponent<RawImage>(); raw.texture = rt; raw.raycastTarget = false;
        var fit = vr.gameObject.AddComponent<AspectRatioFitter>(); fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; fit.aspectRatio = 16f / 9f;
        // videodaki yazının üstü örtülür (video koordinatı), yerine ekranın altına sabit hareketli yazı
        Graphic ya = null;   // yeni videoda "dokunun" yazısı yok, yama gerekmez
        var sk = R("SonKatman", kok.transform, new Vector2(.5f, 0), new Vector2(0, 0), new Vector2(1200, 260), new Vector2(.5f, 0)); var grup = sk.gameObject.AddComponent<CanvasGroup>(); grup.alpha = 0; grup.blocksRaycasts = false; grup.interactable = false;
        var par = Img(R("Parilti", sk, new Vector2(.5f, 0), new Vector2(0, 150), new Vector2(900, 160)), SprDuz("Giris_Parilti"), new Color(1, 1, 1, .4f)); par.raycastTarget = false;
        var yz = R("Yazi", sk, new Vector2(.5f, 0), new Vector2(0, 150), new Vector2(620, 56)); var yzi = Yazi(yz, "BAŞLAMAK İÇİN DOKUNUN", 31, new Color(0.97f, 0.91f, 0.8f), aralik: 9);
        var okr = R("Ok", sk, new Vector2(.5f, 0), new Vector2(0, 82), new Vector2(60, 60)); var oki = Img(okr, SprDuz("Giris_Ok2"), Color.white); oki.raycastTarget = false;
        var d = Tam("Dokunma", kok.transform); var di = Img(d, null, new Color(0, 0, 0, 0)); var db = d.gameObject.AddComponent<Button>(); db.targetGraphic = di; db.transition = Selectable.Transition.None;
        var p = Tam("Perde", kok.transform); var pi = Img(p, null, Color.black);
        var es = new GameObject("EventSystem"); es.AddComponent<UnityEngine.EventSystems.EventSystem>(); es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        var go = new GameObject("Giris"); var g = go.AddComponent<GirisEkrani>(); g.video = vp; g.dokunma = db; g.perde = pi; g.ilkSahne = "Islands";
        g.sonKatman = grup; g.yama = ya; g.yazi = yz; g.ok = okr; g.yaziGrafik = yzi; g.okGrafik = oki; g.parilti = par; g.yaziBas = 7.2f;
        var m = go.AddComponent<AudioSource>(); m.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sesler/Giris_Muzik.wav"); m.loop = true; m.playOnAwake = false; m.spatialBlend = 0; m.volume = 0; g.muzik = m;
        const string yol = "Assets/Scenes/Giris.unity"; UnityEditor.SceneManagement.EditorSceneManager.SaveScene(sc, yol);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(yol, true), new EditorBuildSettingsScene("Assets/Scenes/Islands.unity", true), new EditorBuildSettingsScene("Assets/Scenes/Liman.unity", true) };
        return "giris sahnesi: " + string.Join(", ", EditorBuildSettings.scenes.Select(x => x.path)) + " muzik=" + (m.clip != null);
    }
    public static string GirisDurum()
    {
        var g = Object.FindAnyObjectByType<GirisEkrani>(); if (g == null) return "giris yok, sahne " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        var v = g.video;
        return $"oyun={EditorApplication.isPlaying} durak={EditorApplication.isPaused} enabled={g.enabled} aktif={g.gameObject.activeInHierarchy} clip={(v.clip ? v.clip.name : "yok")} hazir={v.isPrepared} oynuyor={v.isPlaying} t={v.time:F2} mod={v.renderMode} rt={(v.targetTexture ? v.targetTexture.name : "yok")} perde={g.perde.color.a:F2} dinleyici={g.dokunma.onClick.GetPersistentEventCount()} timeScale={Time.timeScale} kare={Time.frameCount}";
    }
    // Oyun sonu ekranı (Liman): giriş videosunun son karesi (altın pusula ve PUSULA) arkada, altında alt yazı ve düğme
    public static string BitisKur()
    {
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        var sc = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Liman.unity");
        var ly = Object.FindAnyObjectByType<LimanYoneticisi>(); var bp = (RectTransform)ly.bitisPaneli.transform;
        for (int i = bp.childCount - 1; i >= 0; i--) Object.DestroyImmediate(bp.GetChild(i).gameObject);
        foreach (var c in bp.GetComponents<Component>()) if (c is Graphic || c is CanvasGroup || c is AudioSource) Object.DestroyImmediate(c);
        Img(bp, null, new Color(0.02f, 0.06f, 0.11f, 1));                         // kenar boşluklarında lacivert
        var imp = (TextureImporter)AssetImporter.GetAtPath("Assets/UI/Resimler/Bitis_Arka.png"); imp.textureType = TextureImporterType.Default; imp.mipmapEnabled = false; imp.npotScale = TextureImporterNPOTScale.None; imp.textureCompression = TextureImporterCompression.CompressedHQ; imp.SaveAndReimport();
        var ar = R("Arka", bp, new Vector2(.5f, .5f), new Vector2(0, 90), new Vector2(1920, 1080)); var raw = ar.gameObject.AddComponent<RawImage>(); raw.texture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/UI/Resimler/Bitis_Arka.png"); raw.raycastTarget = true;
        var fit = ar.gameObject.AddComponent<AspectRatioFitter>(); fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; fit.aspectRatio = 16f / 9f;
        // alt yazı, süs ve düğme arka plan resmine bağlı (video koordinatı, 720 yükseklik): her ekran oranında PUSULA'nın altında kalır
        System.Func<float, Vector2> V = y => new Vector2(.5f, 1 - y / 720f);
        var ay = R("AltYazi", ar, V(562), Vector2.zero, new Vector2(1300, 56)); Yazi(ay, "KUZEYİ DEĞİL, SENİ BEKLEYEN YERİ GÖSTERİR", 28, new Color(0.97f, 0.91f, 0.8f), aralik: 7);
        Img(R("Susleme", ar, V(585), Vector2.zero, new Vector2(620, 30)), Spr("Susleme"), new Color(1, 1, 1, .8f)).raycastTarget = false;
        var b = Dugme(ar, "Tekrar", "BAŞTAN OYNA", Vector2.zero, new Vector2(340, 78), false, new Color(0.97f, 0.9f, 0.75f));
        var br = (RectTransform)b.transform; br.anchorMin = br.anchorMax = V(618); br.anchoredPosition = Vector2.zero;
        b.GetComponent<Image>().color = new Color(0.04f, 0.1f, 0.18f, .75f);
        ly.tekrarButonu = b; EditorUtility.SetDirty(ly);
        // aynı müzik
        var m = bp.gameObject.AddComponent<AudioSource>(); m.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sesler/Giris_Muzik.wav"); m.loop = true; m.playOnAwake = true; m.spatialBlend = 0; m.volume = 0.9f;
        bp.gameObject.AddComponent<CanvasGroup>();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(sc); UnityEditor.SceneManagement.EditorSceneManager.SaveScene(sc);
        return "bitis kuruldu";
    }
    public static string BitisResim()
    {
        var ly = Object.FindAnyObjectByType<LimanYoneticisi>(); var cv = ly.bitisPaneli.GetComponentInParent<Canvas>().rootCanvas; ly.bitisPaneli.SetActive(true);
        var eski = cv.renderMode; var cam = new GameObject("k").AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black; cv.renderMode = RenderMode.ScreenSpaceCamera; cv.worldCamera = cam; cv.planeDistance = 5;
        var sb = new System.Text.StringBuilder();
        foreach (var (w, h) in new[] { (2280, 1080), (1920, 1080) })
        {
            var rt = new RenderTexture(w, h, 24); cam.targetTexture = rt; foreach (Transform c in cv.transform) if (c != ly.bitisPaneli.transform) c.gameObject.SetActive(false);
            Canvas.ForceUpdateCanvases(); cam.Render(); cam.Render(); RenderTexture.active = rt; var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, w, h), 0, 0); RenderTexture.active = null;
            System.IO.File.WriteAllBytes($"D:/AkinOs/scratch/kopru/bitis_{w}.png", t.EncodeToPNG()); rt.Release();
        }
        Object.DestroyImmediate(cam.gameObject);
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Liman.unity");   // değişiklikleri at
        return "resim";
    }
    const string Bayrak = "D:/AkinOs/scratch/kopru/giris_bayrak.txt";
    static double gBas; static int gAdim;
    public static string GirisTest() { UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes(); UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Giris.unity"); System.IO.File.WriteAllText(Bayrak, "1"); EditorApplication.isPlaying = true; return "giris oynuyor"; }
    [InitializeOnLoadMethod] static void Kur() { EditorApplication.playModeStateChanged += d => { if (d == PlayModeStateChange.EnteredPlayMode && System.IO.File.Exists(Bayrak)) { System.IO.File.Delete(Bayrak); Application.runInBackground = true; EditorApplication.isPaused = false; gBas = EditorApplication.timeSinceStartup; gAdim = 0; EditorApplication.update -= Tik; EditorApplication.update += Tik; } }; }
    static void Cek(string ad) { ScreenCapture.CaptureScreenshot($"D:/AkinOs/scratch/kopru/G_{ad.Split(' ')[0]}.png"); System.IO.File.AppendAllText("D:/AkinOs/scratch/kopru/G_log.txt", $"{ad} t={EditorApplication.timeSinceStartup - gBas:F1} kare={Time.frameCount} oyun={Time.unscaledTime:F1} sahne={UnityEngine.SceneManagement.SceneManager.GetActiveScene().name} ayarlar={(Ayarlar.Ornek != null)}\n"); }
    static void Tik()
    {
        if (!EditorApplication.isPlaying) { EditorApplication.update -= Tik; return; }
        double t = EditorApplication.timeSinceStartup - gBas;
        var g = Object.FindAnyObjectByType<GirisEkrani>();
        var m = g != null ? g.muzik : null;
        System.Func<string> durum = () => $" video={(g != null ? g.video.time : -1):F2} muzik={(m != null && m.isPlaying)} vol={(m != null ? m.volume : -1):F2} kat={(g != null ? g.sonKatman.alpha : -1):F2}";
        switch (gAdim)
        {
            case 0: if (t > 3) { Cek("1_video"); gAdim++; } break;
            case 1: if (t > 9.4) { Cek("2_gecis" + durum()); gAdim++; } break;
            case 2: if (t > 11.5) { Cek("3_sonA" + durum()); gAdim++; } break;
            case 3: if (t > 12.2) { Cek("4_sonB" + durum()); gAdim++; } break;
            case 4: if (t > 16) { Cek("5_bekliyor" + durum()); gAdim++; } break;
            case 5: if (t > 16.5) { g?.dokunma.onClick.Invoke(); gAdim++; } break;
            case 6: if (t > 16.85) { Cek("6_karariyor" + durum()); gAdim++; } break;
            case 7: if (t > 17.9) { Cek("7_ada_acilis"); gAdim++; } break;
            case 8: if (t > 21) { Cek("8_ada"); gAdim++; } break;
            case 9: if (t > 22) { Ayarlar.Ornek?.acButonu.onClick.Invoke(); gAdim++; } break;
            case 10: if (t > 22.8) { Cek("9_ayarlar"); gAdim++; } break;
            case 11: if (t > 23.5) { Ayarlar.Ornek.kaliteButonlari[0].onClick.Invoke(); Ayarlar.Ornek.devamButonu.onClick.Invoke(); gAdim++; } break;
            case 12: if (t > 25) { Cek("10_dusuk q=" + QualitySettings.GetQualityLevel() + " fps=" + Application.targetFrameRate + " olcek=" + ((UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset)QualitySettings.renderPipeline).renderScale); gAdim++; } break;
            case 13: if (t > 25.5) { Ayarlar.Ornek.kaliteButonlari[2].onClick.Invoke(); gAdim++; } break;
            case 14: if (t > 27) { Cek("11_yuksek q=" + QualitySettings.GetQualityLevel() + " olcek=" + ((UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset)QualitySettings.renderPipeline).renderScale); gAdim++; } break;
            case 15: if (t > 27.5) { Ayarlar.Ornek.kaliteButonlari[1].onClick.Invoke(); Ayarlar.Ornek.ortamSes.value = 0.3f; gAdim++; } break;
            case 16: if (t > 28.5) { var ss = string.Join(" ", Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None).Where(a => a.loop).Select(a => a.name + ":" + a.volume.ToString("F2")).Take(12)); Cek("12_ortam30 " + ss); Ayarlar.Ornek.ortamSes.value = 1; gAdim++; } break;
            case 17: if (t > 29.5) { EditorApplication.update -= Tik; EditorApplication.isPlaying = false; } break;
        }
    }
    public static string JenerikKur()
    {
        var lim = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Liman.unity", UnityEditor.SceneManagement.OpenSceneMode.Additive);
        LimanYoneticisi l = null; foreach (var r0 in lim.GetRootGameObjects()) { var x = r0.GetComponentInChildren<LimanYoneticisi>(true); if (x) l = x; }
        foreach (var r0 in lim.GetRootGameObjects()) if (r0.name == "Jenerik") Object.DestroyImmediate(r0);
        var kok = new GameObject("Jenerik"); UnityEditor.SceneManagement.EditorSceneManager.MoveGameObjectToScene(kok, lim);
        var cv = kok.AddComponent<Canvas>(); cv.renderMode = RenderMode.ScreenSpaceOverlay; cv.sortingOrder = 200; var cs = kok.AddComponent<CanvasScaler>(); cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; cs.referenceResolution = new Vector2(1920, 1080); cs.matchWidthOrHeight = .5f; kok.AddComponent<GraphicRaycaster>();
        var p = Tam("Panel", kok.transform); Img(p, null, Lacivert); p.gameObject.AddComponent<RectMask2D>();
        var vg = Tam("Video", p); var ri = vg.gameObject.AddComponent<RawImage>(); ri.color = Color.white; var vp = vg.gameObject.AddComponent<UnityEngine.Video.VideoPlayer>(); vp.playOnAwake = false; vp.audioOutputMode = UnityEngine.Video.VideoAudioOutputMode.Direct; vg.gameObject.SetActive(false);
        var y = R("Yazilar", p, new Vector2(.5f, .5f), Vector2.zero, new Vector2(1300, 100)); var fit = y.gameObject.AddComponent<ContentSizeFitter>(); fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        string A(string t) => $"<color=#E8BF6E><b><cspace=10>{t}</cspace></b></color>";
        string metin =
            "<size=120><color=#F3E6C8><cspace=40>PUSULA</cspace></color></size>\n<size=34><color=#C9D3DC>Kuzeyi değil, seni bekleyen yeri gösterir.</color></size>\n\n\n" +
            A("YAPIM") + "\nAkın Tokmak\n\n" +
            A("DERS") + "\nSanal ve Artırılmış Gerçeklik — Final Projesi\nProf. Dr. Kaan Erarslan\n\n" +
            A("OYUN MOTORU") + "\nUnity 6 · Universal Render Pipeline\n\n" +
            A("KARAKTERLER VE ANİMASYONLAR") + "\nMixamo (Adobe)\nPirate karakter paketi (Unity Asset Store)\nStarter Assets — Third Person (Unity)\n\n" +
            A("LİMAN KADROSU") + "\n<size=30><color=#C9D3DC>Sketchfab, CC BY 4.0</color></size>\nFemale ve Male Ramp Worker — Swissport Academy\nPete — drifter33\nWorker talk animation — Bazsi1986\nLow-poly Construction workers — jungle_jim\nKSB Worker — edouard77\nConstruction Worker — Mmmighty_Atom\nForklift with Rig — danorzc\n\n" +
            A("ÇEVRE") + "\nKorsan adası ve liman modelleri\nSketchfab ve Unity Asset Store\n\n" +
            A("SESLER") + "\nFreesound.org topluluğu\n\n" +
            A("GİRİŞ VİDEOSU") + "\nGoogle Gemini ile üretildi\n\n\n" +
            A("TEŞEKKÜRLER") + "\nOynadığın için teşekkürler.";
        var t = Yazi(y, metin, 40, Color.white); t.lineSpacing = 12; t.enableWordWrapping = true; t.fontSize = 40;
        var hz = Tam("Hizlandir", p); var hi = Img(hz, null, new Color(0, 0, 0, 0)); var hb = hz.gameObject.AddComponent<Button>(); hb.targetGraphic = hi; hb.transition = Selectable.Transition.None;
        var j = kok.AddComponent<Jenerik>(); j.panel = p.gameObject; j.yazilar = y; j.video = vp; j.videoGoruntu = ri; j.hiz = 75; j.hizlandir = hb;
        l.jenerik = j; EditorUtility.SetDirty(l);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(lim); UnityEditor.SceneManagement.EditorSceneManager.SaveScene(lim); UnityEditor.SceneManagement.EditorSceneManager.CloseScene(lim, true);
        return "jenerik kuruldu";
    }
}
