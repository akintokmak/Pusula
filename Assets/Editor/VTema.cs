using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Geçici: arayüz renklerini lacivert temaya çevirme
public static class VTema
{
    static string Anahtar(Color c) => $"{Mathf.RoundToInt(c.r * 255)},{Mathf.RoundToInt(c.g * 255)},{Mathf.RoundToInt(c.b * 255)},{Mathf.RoundToInt(c.a * 100)}";

    public static string Renkler()
    {
        EditorSceneManager.SaveOpenScenes();
        var sb = new StringBuilder();
        foreach (var yol in new[] { "Assets/Scenes/Islands.unity", "Assets/Scenes/Liman.unity" })
        {
            EditorSceneManager.OpenScene(yol);
            var d = new Dictionary<string, List<string>>();
            foreach (var g in Object.FindObjectsByType<Graphic>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (g is TMPro.TMP_Text) continue;
                var k = Anahtar(g.color) + (g is Image im && im.sprite ? " " + im.sprite.name : "");
                if (!d.ContainsKey(k)) d[k] = new List<string>();
                d[k].Add(Yol(g.transform));
            }
            sb.AppendLine("== " + yol);
            foreach (var kv in d.OrderByDescending(x => x.Value.Count)) sb.AppendLine($"{kv.Key} x{kv.Value.Count}: {string.Join(" | ", kv.Value.Take(4))}");
        }
        System.IO.File.WriteAllText("D:/AkinOs/scratch/kopru/renkler.txt", sb.ToString());
        return "yazildi";
    }

    public static string SagUst()
    {
        EditorSceneManager.SaveOpenScenes();
        var sb = new StringBuilder();
        foreach (var yol in new[] { "Assets/Scenes/Islands.unity", "Assets/Scenes/Liman.unity" })
        {
            EditorSceneManager.OpenScene(yol); sb.AppendLine("== " + yol);
            foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!c.isRootCanvas) continue;
                var cs = c.GetComponent<CanvasScaler>();
                sb.AppendLine($"canvas {c.name} sort={c.sortingOrder} ref={(cs ? cs.referenceResolution.ToString() : "-")} match={(cs ? cs.matchWidthOrHeight : -1)}");
                foreach (RectTransform r in c.transform)
                    sb.AppendLine($"  {r.name} act={r.gameObject.activeSelf} anc={r.anchorMin}-{r.anchorMax} piv={r.pivot} pos={r.anchoredPosition} boy={r.sizeDelta}");
            }
        }
        System.IO.File.WriteAllText("D:/AkinOs/scratch/kopru/sagust.txt", sb.ToString());
        return "yazildi";
    }

    // Eski renk (0-255, alfa yok sayılır) → yeni renk
    static readonly (int r, int g, int b, Color yeni)[] Harita =
    {
        (12, 22, 32, new Color(14 / 255f, 33 / 255f, 62 / 255f)),     // paneller
        (10, 18, 26, new Color(9 / 255f, 24 / 255f, 48 / 255f)),      // harita, liste arka planı
        (18, 26, 36, new Color(16 / 255f, 36 / 255f, 66 / 255f)),     // mini harita zemini
        (255, 184, 77, new Color(232 / 255f, 191 / 255f, 110 / 255f)),// turuncu vurgu → altın
        (255, 184, 76, new Color(232 / 255f, 191 / 255f, 110 / 255f)),
        (245, 166, 36, new Color(232 / 255f, 191 / 255f, 110 / 255f)),
    };
    static bool Esit(Color c, int r, int g, int b) => Mathf.Abs(c.r * 255 - r) < 1.5f && Mathf.Abs(c.g * 255 - g) < 1.5f && Mathf.Abs(c.b * 255 - b) < 1.5f;

    static int Boya(Graphic gr)
    {
        var c = gr.color;
        foreach (var h in Harita) if (Esit(c, h.r, h.g, h.b)) { Undo.RecordObject(gr, "tema"); gr.color = new Color(h.yeni.r, h.yeni.g, h.yeni.b, c.a); EditorUtility.SetDirty(gr); return 1; }
        // ince beyaz çerçeveler → altın
        if (gr is Image im && im.sprite != null && im.sprite.name == "Cerceve" && Esit(c, 255, 255, 255) && c.a < 0.2f)
        { Undo.RecordObject(gr, "tema"); gr.color = new Color(232 / 255f, 191 / 255f, 110 / 255f, 0.30f); EditorUtility.SetDirty(gr); return 1; }
        return 0;
    }

    static void Tasi(string ad, Vector2 yeni)
    {
        foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!c.isRootCanvas || c.name != "Canvas") continue;
            var r = c.transform.Find(ad) as RectTransform; if (r == null) continue;
            Undo.RecordObject(r, "tasi"); r.anchoredPosition = yeni; EditorUtility.SetDirty(r);
        }
    }

    public static string Uygula()
    {
        EditorSceneManager.SaveOpenScenes();
        // yeni görsellerin içe aktarımı
        foreach (var ad in new[] { "Tus_Ada", "Tus_Liman", "Taban_Ada", "Taban_Liman" })
        {
            var im = (TextureImporter)AssetImporter.GetAtPath("Assets/UI/Tuslar/" + ad + ".png");
            if (im == null) continue;
            im.alphaIsTransparency = true; im.mipmapEnabled = true; im.wrapMode = TextureWrapMode.Clamp; im.SaveAndReimport();
        }
        var sb = new StringBuilder();
        foreach (var yol in new[] { "Assets/Scenes/Islands.unity", "Assets/Scenes/Liman.unity" })
        {
            var sc = EditorSceneManager.OpenScene(yol);
            int n = 0;
            foreach (var g in Object.FindObjectsByType<Graphic>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (g.name == "Ok" || g.name == "OyuncuIsareti") continue;
                n += Boya(g);
            }
            // sağ üst köşe dişliye ayrıldı
            if (yol.Contains("Islands")) { Tasi("HaritaButonu", new Vector2(-128, -28)); Tasi("Saat", new Vector2(-128, -28)); }
            else { Tasi("MiniHarita", new Vector2(-124, -28)); Tasi("Saat", new Vector2(-440, -28)); Tasi("ListeButonu", new Vector2(-440, -124)); }
            // oyunun adı artık giriş videosunda
            foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (t.name == "OyunAdi" && t.parent != null && t.parent.name == "Perde") { t.gameObject.SetActive(false); EditorUtility.SetDirty(t.gameObject); }
            EditorSceneManager.MarkSceneDirty(sc); EditorSceneManager.SaveScene(sc);
            sb.Append($"{yol}: {n} renk; ");
        }
        return sb.ToString();
    }

    static void Cubuk(RectTransform c, bool sag)
    {
        Undo.RecordObject(c, "cubuk");
        c.anchorMin = c.anchorMax = c.pivot = new Vector2(sag ? 1 : 0, 1);
        c.anchoredPosition = new Vector2(sag ? -130 : 64, -46);
        var isim = c.Find("Isim").GetComponent<TMPro.TMP_Text>(); Undo.RecordObject(isim, "c"); isim.alignment = sag ? TMPro.TextAlignmentOptions.Right : TMPro.TextAlignmentOptions.Left; EditorUtility.SetDirty(isim);
        var ic = c.Find("Zemin/Ic"); Undo.RecordObject(ic, "c"); ic.localScale = new Vector3(sag ? -1 : 1, 1, 1); EditorUtility.SetDirty(ic);   // sağdaki çubuk sağ kenara doğru azalır
        EditorUtility.SetDirty(c);
    }
    public static string Duzen2()
    {
        EditorSceneManager.SaveOpenScenes(); var sb = new StringBuilder();
        foreach (var yol in new[] { "Assets/Scenes/Islands.unity", "Assets/Scenes/Liman.unity" })
        {
            var sc = EditorSceneManager.OpenScene(yol);
            foreach (var r in Object.FindObjectsByType<RectTransform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (r.name == "EveCani") { Cubuk(r, true); sb.Append("eve sag; "); }
                if (r.name == "KorsanCani") { Cubuk(r, false); sb.Append("korsan sol; "); }
                if (r.name == "EtkilesimButonu") { Undo.RecordObject(r, "e"); r.localScale = Vector3.one * 0.75f; r.anchoredPosition = new Vector2(-50, 290); EditorUtility.SetDirty(r); sb.Append("etkilesim kucuk; "); }
            }
            EditorSceneManager.MarkSceneDirty(sc); EditorSceneManager.SaveScene(sc);
        }
        EditorSceneManager.OpenScene("Assets/Scenes/Islands.unity");
        return sb.ToString();
    }
    public static string BitisAgac() { EditorSceneManager.SaveOpenScenes(); EditorSceneManager.OpenScene("Assets/Scenes/Liman.unity"); return Agac("BitisPaneli"); }
    public static string KavgaAgac() => Agac("KavgaArayuzu") + Agac2("EtkilesimButonu");
    static string Agac2(string ad) { var eski = System.IO.File.ReadAllText("D:/AkinOs/scratch/kopru/agac.txt"); Agac(ad); System.IO.File.WriteAllText("D:/AkinOs/scratch/kopru/agac.txt", eski + System.IO.File.ReadAllText("D:/AkinOs/scratch/kopru/agac.txt")); return ""; }
    public static string Agac(string ad)
    {
        var sb = new StringBuilder();
        foreach (var t in Object.FindObjectsByType<RectTransform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == ad) Dok(t, 0, sb);
        System.IO.File.WriteAllText("D:/AkinOs/scratch/kopru/agac.txt", sb.ToString()); return "yazildi";
    }
    static void Dok(RectTransform r, int d, StringBuilder sb)
    {
        var g = r.GetComponent<Graphic>(); string ek = g is TMPro.TMP_Text tx ? $" yazi='{tx.text}' hiza={tx.alignment} boy={tx.fontSize}" : g ? " renk=" + Anahtar(g.color) : "";
        sb.AppendLine(new string(' ', d * 2) + $"{r.name} act={r.gameObject.activeSelf} anc={r.anchorMin}-{r.anchorMax} piv={r.pivot} pos={r.anchoredPosition} boy={r.sizeDelta} olcek={r.localScale}{ek}");
        foreach (RectTransform c in r) Dok(c, d + 1, sb);
    }

    static string Yol(Transform t) { var s = t.name; for (int i = 0; i < 2 && t.parent; i++) { t = t.parent; s = t.name + "/" + s; } return s; }
}
