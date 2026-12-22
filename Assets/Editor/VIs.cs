using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

static class VIs
{
    const string D = @"D:\AkinOs\scratch\kopru\";
    static float Tirman = 0.3f; public static float Yaricap = 0.35f;
    static NavMeshDataInstance Nav(out NavMeshData data)
    {
        var kay = new List<NavMeshBuildSource>(); var b = new Bounds(new Vector3(580, -8, 585), new Vector3(170, 50, 130));
        NavMeshBuilder.CollectSources(b, ~0, NavMeshCollectGeometry.PhysicsColliders, 0, new List<NavMeshBuildMarkup>(), kay);
        kay.RemoveAll(k => k.component && (k.component.transform.root.name is "PlayerArmature" or "Character_Final_01" or "Pirate_1_Idle"));
        var a = NavMesh.GetSettingsByID(0); a.agentRadius = Yaricap; a.agentHeight = 2.1f; a.agentSlope = 44; a.agentClimb = Tirman; a.overrideVoxelSize = true; a.voxelSize = 0.08f;
        data = NavMeshBuilder.BuildNavMeshData(a, kay, b, Vector3.zero, Quaternion.identity); return NavMesh.AddNavMeshData(data);
    }
    public static string Erisim()
    {
        var ins = Nav(out _); var sb = new StringBuilder();
        var bas = new Vector3(587.14f, -12.92f, 616f); NavMesh.SamplePosition(bas, out var h0, 3, -1); sb.AppendLine("baslangic " + h0.position);
        var tx = new Texture2D(150, 100, TextureFormat.RGB24, false); var p = new NavMeshPath();
        for (int x = 0; x < 150; x++) for (int z = 0; z < 100; z++)
        {
            var w = new Vector3(512.5f + x, -13.5f, 535.5f + z); Color c = Color.black;
            if (NavMesh.SamplePosition(w, out var h, 3f, -1) && new Vector2(h.position.x - w.x, h.position.z - w.z).magnitude < 0.6f)
            { NavMesh.CalculatePath(h0.position, h.position, -1, p); c = p.status == NavMeshPathStatus.PathComplete ? (h.position.y < -15 ? Color.yellow : h.position.y > -12 ? Color.cyan : Color.green) : Color.red; }
            tx.SetPixel(x, z, c);
        }
        File.WriteAllBytes(D + "erisim.png", tx.EncodeToPNG());
        foreach (var (ad, v) in new[] { ("kaptan", new Vector3(606.26f, -15.41f, 580.65f)), ("korsan", new Vector3(601, -15.4f, 551)), ("masa", new Vector3(592, -14, 585)), ("surahi", new Vector3(598.3f, -13.5f, 591.2f)), ("kuyu", new Vector3(559, -13, 562.6f)), ("kayiklar", new Vector3(526, -14, 618.8f)), ("tente", new Vector3(571.5f, -13, 570)), ("kuzey fener", new Vector3(587, -13, 633)), ("dogu kumsal", new Vector3(613, -15, 606.6f)), ("gemi kenari", new Vector3(607.5f, -15.4f, 585)) })
        {
            bool var_ = NavMesh.SamplePosition(v, out var h, 4, -1); if (var_) NavMesh.CalculatePath(h0.position, h.position, -1, p);
            float u = 0; for (int i = 1; i < p.corners.Length; i++) u += Vector3.Distance(p.corners[i - 1], p.corners[i]);
            sb.AppendLine($"{ad}: {(var_ ? h.position.ToString("F1") + " uzak " + Vector3.Distance(h.position, v).ToString("F1") + " yol " + p.status + " " + u.ToString("F0") + " m" : "ZEMIN YOK")}");
        }
        NavMesh.RemoveNavMeshData(ins); return sb.ToString();
    }

    public static string Iskele()
    {
        var sb = new StringBuilder();
        foreach (var (x, z) in new[] { (604f,578f),(600f,580f),(597f,579f),(595f,577f),(592f,575f),(589f,572f),(586f,570f),(583f,567f),(580f,564f),(583f,561f),(586f,559f),(590f,556f),(594f,553f),(598f,550f),(601f,551f) })
        {
            var h = Physics.RaycastAll(new Vector3(x, 20, z), Vector3.down, 60).OrderBy(a => a.distance).Take(4);
            sb.AppendLine($"({x},{z}): " + string.Join(" | ", h.Select(a => a.collider.name + " " + a.point.y.ToString("F2"))));
        }
        var s = EditorSceneManager.GetActiveScene();
        foreach (var r in s.GetRootGameObjects().First(a => a.name == "pirate").GetComponentsInChildren<MeshRenderer>(true).Where(a => a.name.Contains("Dock") && Mathf.Abs(a.bounds.center.x - 595) < 25 && Mathf.Abs(a.bounds.center.z - 565) < 25))
            sb.AppendLine(r.name + " " + r.bounds.min.ToString("F1") + " - " + r.bounds.max.ToString("F1") + " collider=" + (r.GetComponent<Collider>() ? r.GetComponent<Collider>().GetType().Name : "YOK") + " aktif=" + r.gameObject.activeInHierarchy);
        return sb.ToString();
    }

    public static string Korsana()
    {
        var sb = new StringBuilder(); var p = new NavMeshPath();
        foreach (var c in new[] { 0.3f, 0.36f, 0.45f, 0.6f })
        {
            Tirman = c; var ins = Nav(out _);
            NavMesh.SamplePosition(new Vector3(606.3f, -15.4f, 579f), out var a, 1.5f, -1); NavMesh.SamplePosition(new Vector3(599.5f, -15.4f, 551), out var b, 1.5f, -1);
            NavMesh.CalculatePath(a.position, b.position, -1, p);
            sb.AppendLine($"tirmanma {c}: {p.status} son {(p.corners.Length > 0 ? p.corners[^1].ToString("F1") : "-")} kose: " + string.Join(" ", p.corners.Select(k => k.ToString("F1"))));
            NavMesh.RemoveNavMeshData(ins);
        }
        Tirman = 0.3f;
        var cc = GameObject.Find("PlayerArmature").GetComponent<CharacterController>(); sb.AppendLine($"oyuncu adim {cc.stepOffset} egim {cc.slopeLimit} boy {cc.height} olcek {cc.transform.lossyScale.y}");
        return sb.ToString();
    }

    public static string HaritaCek()
    {
        var s = EditorSceneManager.GetActiveScene();
        var gizle = s.GetRootGameObjects().Where(r => r.name is "PlayerArmature" or "Character_Final_01" or "Pirate_1_Idle" or "Canvas" or "Bayrak").SelectMany(r => r.GetComponentsInChildren<Renderer>(true))
            .Concat(s.GetRootGameObjects().First(r => r.name == "pirate").transform.Find("Clouds").GetComponentsInChildren<Renderer>(true)).ToArray();
        foreach (var r in gizle) r.forceRenderingOff = true;
        var kg = new GameObject("VKam") { hideFlags = HideFlags.HideAndDontSave }; var k = kg.AddComponent<Camera>();
        var lg = new GameObject("VIsik") { hideFlags = HideFlags.HideAndDontSave }; var l = lg.AddComponent<Light>(); l.type = LightType.Directional; l.intensity = 2; l.transform.rotation = Quaternion.Euler(55, 35, 0);
        k.orthographic = true; k.orthographicSize = 50; k.aspect = 1.5f; k.farClipPlane = 600; k.transform.position = new Vector3(587, 190, 585); k.transform.rotation = Quaternion.Euler(90, 0, 0);
        var rt = new RenderTexture(2400, 1600, 24) { antiAliasing = 4 }; k.targetTexture = rt; k.Render(); RenderTexture.active = rt;
        var tx = new Texture2D(2400, 1600, TextureFormat.RGB24, false); tx.ReadPixels(new Rect(0, 0, 2400, 1600), 0, 0); tx.Apply(); File.WriteAllBytes(D + "ada.png", tx.EncodeToPNG());
        RenderTexture.active = null; Object.DestroyImmediate(kg); Object.DestroyImmediate(lg); Object.DestroyImmediate(rt);
        foreach (var r in gizle) r.forceRenderingOff = false;
        var bp = GameObject.Find("Canvas").transform.Find("BaslikPanel"); var im = bp.GetComponent<UnityEngine.UI.Image>(); var ac = bp.Find("AltinCizgi").GetComponent<UnityEngine.UI.Image>(); var ya = bp.Find("Baslik").GetComponent<TMPro.TMP_Text>();
        var cs = GameObject.Find("Canvas").GetComponent<UnityEngine.UI.CanvasScaler>();
        return $"panel {ColorUtility.ToHtmlStringRGBA(im.color)} sprite {im.sprite} cizgi {ColorUtility.ToHtmlStringRGBA(ac.color)} yazi {ColorUtility.ToHtmlStringRGBA(ya.color)} {ya.fontSize} {ya.font.name} '{ya.text}' scaler {cs.uiScaleMode} {cs.referenceResolution} {cs.matchWidthOrHeight}; su {GameObject.Find("pirate").transform.Find("WaterPlane").GetComponentInChildren<Renderer>().bounds.center.y}";
    }

    public static string Aday()
    {
        var s = EditorSceneManager.GetActiveScene(); var sb = new StringBuilder("sahne " + s.path + " kayitsiz=" + s.isDirty + " oynuyor=" + EditorApplication.isPlaying + "\n");
        foreach (var ad in new[] { "Pichet_pirates", "Prop_Bottle", "Prop_Bottle.001", "Prop_Bottle.002", "Prop_BarrelBottles", "Pirate_1_Idle", "Character_Final_01", "Map", "Map2", "old_table" })
        {
            var g = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(t => t.name == ad).ToArray();
            foreach (var t in g) { var r = t.GetComponentsInChildren<Renderer>(); var b = r.Length > 0 ? r[0].bounds : default; foreach (var q in r) b.Encapsulate(q.bounds); sb.AppendLine($"{ad} yol={(t.parent ? t.parent.name + "/" : "")} yer {t.position:F2} olcek {t.lossyScale:F2} kutu {b.size:F2} min.y {b.min.y:F2} statik={t.gameObject.isStatic} col={string.Join(",", t.GetComponentsInChildren<Collider>().Select(c => c.GetType().Name))} aktif={t.gameObject.activeInHierarchy}"); }
        }
        // yakindaki ilginc objeler: kuyu, kayik, tente, fici
        foreach (var t in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).Where(a => System.Text.RegularExpressions.Regex.IsMatch(a.name, "Well|Boat|Canoe|Barrel|Crate|Table|Tent|Stall|Chest|Bench", System.Text.RegularExpressions.RegexOptions.IgnoreCase) && a.bounds.center.x > 515 && a.bounds.center.x < 606 && a.bounds.center.z > 540 && a.bounds.center.z < 632).Take(70))
            sb.AppendLine($"{t.name} {t.bounds.center:F1} boy {t.bounds.size:F1} ust {t.bounds.max.y:F2}");
        return sb.ToString();
    }

    public static string Bak()
    {
        // aday noktalarda zemin + yuruyus yolu
        var ins = Nav(out _); var sb = new StringBuilder(); var p = new NavMeshPath(); var bas = new Vector3(587.14f, -13.73f, 616f);
        foreach (var (ad, v) in new[] { ("rom tente", new Vector3(573.8f, -13.7f, 572.5f)), ("rom tezgah", new Vector3(555.2f, -13.7f, 614f)), ("rom kuzey", new Vector3(587, -13.8f, 631)), ("surahi kayik", new Vector3(529.5f, -15.5f, 616.5f)), ("korsan", new Vector3(561.6f, -13.9f, 561.3f)), ("gemi", new Vector3(607.5f, -16.8f, 585f)), ("masa yani", new Vector3(592, -14, 587)) })
        {
            bool v_ = NavMesh.SamplePosition(v, out var h, 3, -1); if (v_) NavMesh.CalculatePath(bas, h.position, -1, p);
            Physics.Raycast(h.position + Vector3.up * 1.5f, Vector3.down, out var y, 5);
            sb.AppendLine($"{ad}: {(v_ ? h.position.ToString("F2") + " " + p.status : "YOK")} zemin {y.point.y:F2} {y.collider?.name} ustu bos={!Physics.Raycast(h.position + Vector3.up * 0.3f, Vector3.up, 2.5f)}");
        }
        NavMesh.RemoveNavMeshData(ins);
        foreach (var a in Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None)) sb.AppendLine("ses: " + a.name + " " + a.clip);
        foreach (var a in Object.FindObjectsByType<AudioListener>(FindObjectsInactive.Include, FindObjectsSortMode.None)) sb.AppendLine("dinleyici: " + a.name);
        foreach (var ad in new[] { "Character_Final_01", "Pirate_1_Idle" }) { var t = GameObject.Find(ad).transform; sb.AppendLine(ad + " euler " + t.eulerAngles + " rootMotion " + t.GetComponent<Animator>().applyRootMotion); }
        return sb.ToString();
    }

    public static string Disbukey()
    {
        var sb = new StringBuilder(); var hep = Object.FindObjectsByType<MeshCollider>(FindObjectsSortMode.None); sb.AppendLine($"MeshCollider {hep.Length}, disbukey {hep.Count(c => c.convex)}");
        foreach (var c in hep.Where(c => c.convex && c.bounds.center.x > 510 && c.bounds.center.x < 625 && c.bounds.center.z > 535 && c.bounds.center.z < 640).OrderByDescending(c => c.bounds.size.magnitude).Take(40)) sb.AppendLine($"disbukey {c.name} {c.bounds.center:F1} {c.bounds.size:F1}");
        foreach (var c in hep.Where(c => c.name.Contains("Sunshade") || c.name.Contains("Stall"))) sb.AppendLine($"{c.name} convex={c.convex} mesh={c.sharedMesh?.name} {c.bounds.center:F1} {c.bounds.size:F1}");
        // takilma noktasi: oyuncu kapsulu ile yarim metre adimlarla
        var p0 = new Vector3(567.5f, -13.79f, 573.95f);
        foreach (var r in Enumerable.Range(0, 8)) { var d = Quaternion.Euler(0, r * 45, 0) * Vector3.forward; sb.AppendLine($"yon {r * 45}: " + (Physics.CapsuleCast(p0 + Vector3.up * .75f, p0 + Vector3.up * 1.8f, .33f, d, out var h, 3) ? $"{h.collider.name} {h.distance:F2} m nokta {h.point:F2}" : "bos")); }
        return sb.ToString();
    }

    public static string Direk()
    {
        var sb = new StringBuilder();
        foreach (var ad in new[] { "SM_Bld_Cuba_Sunshade_05", "SM_Bld_Cuba_Sunshade_06", "SM_Bld_Cuba_Sunshade_07" })
        {
            var c = GameObject.Find(ad).GetComponent<MeshCollider>(); var v = c.sharedMesh.vertices.Select(a => c.transform.TransformPoint(a)).ToArray(); float alt = v.Min(a => a.y); sb.AppendLine($"{ad} okunur={c.sharedMesh.isReadable} tepe {v.Length} alt {alt:F2} ust {v.Max(a => a.y):F2} olcek {c.transform.lossyScale} donus {c.transform.eulerAngles} prefab={PrefabUtility.IsPartOfPrefabInstance(c)}");
            var gr = new List<List<Vector3>>(); foreach (var a in v.Where(a => a.y < alt + .3f)) { var q = gr.FirstOrDefault(l => Vector2.Distance(new Vector2(l[0].x, l[0].z), new Vector2(a.x, a.z)) < .7f); if (q == null) gr.Add(new List<Vector3> { a }); else q.Add(a); }
            foreach (var q in gr) { Physics.Raycast(new Vector3(q.Average(a => a.x), -10.2f, q.Average(a => a.z)), Vector3.down, out var h, 6); sb.AppendLine($"  direk ({q.Average(a => a.x):F2}, {q.Average(a => a.z):F2}) en {q.Max(a => a.x) - q.Min(a => a.x):F2}x{q.Max(a => a.z) - q.Min(a => a.z):F2} n={q.Count}"); }
            sb.AppendLine("  yatay kiris yukseklikleri: " + string.Join(" ", v.Select(a => Mathf.Round(a.y * 10) / 10).GroupBy(a => a).OrderBy(g => g.Key).Select(g => g.Key + "x" + g.Count())));
        }
        var eve = GameObject.Find("PlayerArmature"); var rs = eve.GetComponentsInChildren<SkinnedMeshRenderer>(); sb.AppendLine("Eve gorunen boy " + (rs.Max(r => r.bounds.max.y) - eve.transform.position.y).ToString("F2") + " rootMotion " + eve.GetComponent<Animator>().applyRootMotion + " kapsul " + eve.GetComponent<CharacterController>().center + " r " + eve.GetComponent<CharacterController>().radius);
        return sb.ToString();
    }

    public static string Malzeme()
    {
        var sb = new StringBuilder();
        foreach (var ad in new[] { "Rom_1", "Surahi" }) foreach (var r in GameObject.Find(ad).GetComponentsInChildren<MeshRenderer>()) foreach (var m in r.sharedMaterials)
        { sb.AppendLine($"{ad} {r.name} mat={m.name} shader={m.shader.name} yol={AssetDatabase.GetAssetPath(m)}"); foreach (var pr in m.GetTexturePropertyNames()) if (m.GetTexture(pr)) sb.AppendLine($"   {pr} = {m.GetTexture(pr).name}"); for (int i = 0; i < m.shader.GetPropertyCount(); i++) if (m.shader.GetPropertyName(i).ToLower().Contains("emiss") || m.shader.GetPropertyName(i).ToLower().Contains("color")) sb.AppendLine($"   {m.shader.GetPropertyName(i)} {m.shader.GetPropertyType(i)}"); }
        return sb.ToString();
    }

    public static string Yakin()
    {
        var kg = new GameObject("VKam") { hideFlags = HideFlags.HideAndDontSave }; var k = kg.AddComponent<Camera>(); k.fieldOfView = 40; var rt = new RenderTexture(800, 500, 24) { antiAliasing = 4 }; k.targetTexture = rt; var tx = new Texture2D(1600, 500, TextureFormat.RGB24, false); int i = 0;
        foreach (var ad in new[] { "Rom_1", "Surahi" }) { var t = GameObject.Find(ad).transform; k.transform.position = t.position + new Vector3(1.6f, .7f, 1.9f); k.transform.LookAt(t.position); k.Render(); RenderTexture.active = rt; tx.ReadPixels(new Rect(0, 0, 800, 500), 800 * i++, 0); }
        tx.Apply(); File.WriteAllBytes(D + "yakin.png", tx.EncodeToPNG()); RenderTexture.active = null; Object.DestroyImmediate(kg); Object.DestroyImmediate(rt); return "ok";
    }

    public static string Isima()
    {
        var sb = new StringBuilder(); var r = GameObject.Find("Surahi").GetComponentsInChildren<MeshRenderer>().First(a => a.name == "polySurface1"); var m = r.sharedMaterial;
        sb.AppendLine($"{m.name} kw={string.Join(",", m.shaderKeywords)} renk={m.GetColor("_EmissionColor")} harita={m.GetTexture("_EmissionMap")} blok={r.HasPropertyBlock()} statik={r.isPartOfStaticBatch} queue={m.renderQueue} pass={m.passCount}");
        var eski = m.GetTexture("_EmissionMap"); m.SetTexture("_EmissionMap", null); m.SetColor("_EmissionColor", new Color(0, 1, 0)); ShaderUtil.allowAsyncCompilation = false; Yakin(); File.Copy(D + "yakin.png", D + "yakin_yesil.png", true); m.SetTexture("_EmissionMap", eski); m.SetColor("_EmissionColor", new Color(4, 4, 4)); Yakin(); ShaderUtil.allowAsyncCompilation = true;
        return sb.ToString();
    }
}
