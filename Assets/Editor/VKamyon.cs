using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEngine;
public static class VKamyon
{
    const string H = "Assets/Materials/LimanModels/Truck/"; const float Alt = 2.255f, Arka = 5.085f, On = 1.645f;
    static Material Mat(string ad, Color c, float puruz, float metal = 0) { var y = H + ad + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(y); if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, y); } m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", puruz); m.SetFloat("_Metallic", metal); EditorUtility.SetDirty(m); return m; }
    static int[] Azalt(Mesh m, int sinir) { int n = (int)m.GetIndexCount(0) / 3; if (n <= sinir) return m.GetTriangles(0); MeshLodUtility.GenerateMeshLods(m, -1); int sec = 0; for (int i = 0; i < m.lodCount; i++) { sec = i; if (m.GetLod(0, i).indexCount / 3 <= sinir) break; } var r = m.GetLod(0, sec); int[] hep; using (var a = MeshUtility.AcquireReadOnlyMeshData(m)) { var d = a[0]; hep = d.indexFormat == UnityEngine.Rendering.IndexFormat.UInt16 ? d.GetIndexData<ushort>().ToArray().Select(q => (int)q).ToArray() : d.GetIndexData<uint>().ToArray().Select(q => (int)q).ToArray(); } return hep.Skip((int)m.GetIndexStart(0) + (int)r.indexStart).Take((int)r.indexCount).Select(q => q + (int)m.GetBaseVertex(0)).ToArray(); }
    class Parca { public List<Vector3> v = new(), n = new(); public Dictionary<Material, List<int>> t = new(); public Vector3 mil; }
    public static TMP_FontAsset Font()
    {
        string y = "Assets/UI/Fonts/Inter SDF.asset"; var f = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(y); if (f) return f; f = TMP_FontAsset.CreateFontAsset(AssetDatabase.LoadAssetAtPath<Font>("Assets/UI/Fonts/Inter-SemiBold.ttf"), 80, 8, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic); f.name = "Inter SDF"; AssetDatabase.CreateAsset(f, y); f.atlasTexture.name = "Inter Atlas"; f.material.name = "Inter Material"; AssetDatabase.AddObjectToAsset(f.atlasTexture, f); AssetDatabase.AddObjectToAsset(f.material, f);
        f.TryAddCharacters("ABCÇDEFGĞHIİJKLMNOÖPQRSŞTUÜVWXYZabcçdefgğhıijklmnoöpqrsştuüvwxyz0123456789 .,:;!?'\"()/+-–·•…%&", out string eksik); f.atlasPopulationMode = AtlasPopulationMode.Static; EditorUtility.SetDirty(f); AssetDatabase.SaveAssets(); Debug.Log("Inter eksik: " + eksik); return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(y);
    }
    public static string Yap()
    {
        var boya = Mat("K_Boya", new Color(.80f, .76f, .69f), .35f); var branda = Mat("K_Branda", new Color(.20f, .31f, .40f), .12f); var siyah = Mat("K_Siyah", new Color(.07f, .075f, .08f), .3f); var cam = Mat("K_Cam", new Color(.03f, .045f, .06f), .92f); var jant = Mat("K_Jant", new Color(.62f, .63f, .65f), .55f, .5f); var lastik = Mat("K_Lastik", new Color(.045f, .045f, .05f), .1f); var far = Mat("K_Far", new Color(.85f, .80f, .70f), .8f);
        var esle = new Dictionary<string, Material> { ["Carrosserie"] = boya, ["Vitre"] = cam, ["Bache"] = branda, ["Jante"] = jant, ["Pneu"] = lastik, ["Phare"] = far };
        var at = new HashSet<string> { "Accessory", "Body_Interior", "Interior", "Dashboard", "Seat", "Steering_wheel", "Transmission" }; var sinir = new Dictionary<string, int> { ["Chassis"] = 6000, ["Chassis_2"] = 3000, ["Body"] = 7500, ["Rim"] = 3500, ["Other"] = 3500, ["Light"] = 1500, ["Front_left_door"] = 900, ["Front_right_door"] = 900 };
        var P = new Dictionary<string, Parca>(); Parca Al(string ad) { if (!P.TryGetValue(ad, out var p)) P[ad] = p = new Parca(); return p; } var sb = new StringBuilder(); var tr = AssetDatabase.LoadAssetAtPath<GameObject>(H + "test.fbx"); int top = 0;
        var kay = new Vector3(0, Alt, Arka);
        foreach (var r in tr.GetComponentsInChildren<MeshRenderer>())
        {
            if (at.Contains(r.name)) continue; var me = r.GetComponent<MeshFilter>().sharedMesh; var V = me.vertices; var N = me.normals; var M = r.transform.localToWorldMatrix; int once = top;
            for (int s = 0; s < me.subMeshCount; s++)
            {
                var T = me.GetTriangles(s); var ad = r.sharedMaterials[s].name; var mat = esle.TryGetValue(ad, out var mm) ? mm : siyah; var h = new Dictionary<int, int>(); var v = new List<Vector3>(); var n = new List<Vector3>(); var t = new List<int>(); foreach (var q in T) { if (!h.TryGetValue(q, out int k)) { h[q] = k = v.Count; v.Add(M.MultiplyPoint3x4(V[q]) + kay); n.Add(M.MultiplyVector(N[q]).normalized); } t.Add(k); }
                var g = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; g.SetVertices(v); g.SetNormals(n); g.SetTriangles(t, 0); var T2 = Azalt(g, sinir.TryGetValue(r.name, out int li) ? li : 100000); Object.DestroyImmediate(g); top += T2.Length / 3;
                for (int i = 0; i < T2.Length; i += 3)
                {
                    string pa = "Govde"; if (r.name is "Rim" or "Tire") pa = (v[T2[i]].z + v[T2[i + 1]].z) / 2 > 3 ? (v[T2[i]].x + v[T2[i + 1]].x < 0 ? "OnTekerSol" : "OnTekerSag") : "ArkaTeker"; else if (r.name.EndsWith("back_door")) pa = r.name; var p = Al(pa); if (r.name.EndsWith("back_door")) p.mil = r.transform.position + kay; else if (pa != "Govde") p.mil = new Vector3(pa == "OnTekerSol" ? -1.12f : pa == "OnTekerSag" ? 1.12f : 0, -1.66f + Alt, pa.StartsWith("OnTeker") ? On + Arka : 0);
                    if (!p.t.TryGetValue(mat, out var l)) p.t[mat] = l = new(); for (int j = 0; j < 3; j++) { l.Add(p.v.Count); p.v.Add(v[T2[i + j]] - p.mil); p.n.Add(n[T2[i + j]]); }
                }
            }
            sb.AppendLine($"{r.name} {me.triangles.Length / 3} -> {top - once}");
        }
        string my = H + "Kamyon_Mesh.asset"; AssetDatabase.DeleteAsset(my); var kok = new GameObject("Kamyon"); bool ilk = true; foreach (var (ad, p) in P) { var m = new Mesh { name = ad, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32, subMeshCount = p.t.Count }; m.SetVertices(p.v); m.SetNormals(p.n); int i = 0; foreach (var l in p.t.Values) m.SetTriangles(l, i++); MeshUtility.Optimize(m); m.RecalculateBounds(); MeshUtility.SetMeshCompression(m, ModelImporterMeshCompression.Medium); if (ilk) AssetDatabase.CreateAsset(m, my); else AssetDatabase.AddObjectToAsset(m, my); ilk = false; var g = new GameObject(ad); g.transform.SetParent(kok.transform, false); g.transform.localPosition = p.mil; g.AddComponent<MeshFilter>().sharedMesh = m; g.AddComponent<MeshRenderer>().sharedMaterials = p.t.Keys.ToArray(); sb.AppendLine($"parca {ad} mil {p.mil:F2} {m.bounds} kose {m.vertexCount}"); }
        branda.SetFloat("_Cull", 0); branda.doubleSidedGI = true;
        var b = kok.AddComponent<BoxCollider>(); b.center = new Vector3(0, 2.1f, 2.97f); b.size = new Vector3(2.75f, 4.2f, 11.4f); PrefabUtility.SaveAsPrefabAsset(kok, H + "Kamyon.prefab"); Object.DestroyImmediate(kok); AssetDatabase.SaveAssets(); return sb + $"toplam {top}";
    }
    public static string Bak() { var g = (GameObject)Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(H + "Kamyon.prefab")); g.transform.SetPositionAndRotation(new Vector3(12.24f, 0, 188.4f), Quaternion.Euler(0, -90, 0)); foreach (var (a, d) in new[] { ("Left_back_door", -105f), ("Right_back_door", 105f) }) { var t = g.transform.Find(a); t.Rotate(0, d, 0); } g.transform.Find("Top_back_door").Rotate(-80, 0, 0); VEv.Sayfa("truck", 2, 800, 520, (new Vector3(-6, 2.2f, 179), new Vector3(8, 1.8f, 188), 55), (new Vector3(23, 2.2f, 181), new Vector3(12, 1.7f, 188), 55), (new Vector3(22, 1.7f, 188.4f), new Vector3(12, 1.9f, 188.4f), 45), (new Vector3(8, 1.7f, 176), new Vector3(9, 1.9f, 188.4f), 60)); Object.DestroyImmediate(g); return "ok"; }
}
