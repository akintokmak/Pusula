using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEditor.Animations;
public static class VAda
{
    static string Yol(Transform t) { var s = t.name; while (t.parent) { t = t.parent; s = t.name + "/" + s; } return s; }
    public static string Bak()
    {
        var sb = new StringBuilder(); var sc = SceneManager.GetActiveScene(); sb.AppendLine($"aktif {sc.path} kirli={sc.isDirty}");
        if (!sc.path.EndsWith("Islands.unity")) return sb + "ada acik degil";
        var y = Object.FindAnyObjectByType<GorevYoneticisi>(); sb.AppendLine($"yonetici {Yol(y.transform)} oyuncu {y.oyuncu.position:F1} kaptan {y.kaptan.position:F1} korsan {Yol(y.korsan)} {y.korsan.position:F1} gemi {y.gemi.position:F1}");
        foreach (var a in Object.FindObjectsByType<Animator>(FindObjectsInactive.Include, FindObjectsSortMode.None)) { var smr = a.GetComponentInChildren<SkinnedMeshRenderer>(); sb.AppendLine($"ANIM {Yol(a.transform)} poz {a.transform.position:F1} insan={a.isHuman} avatar={a.avatar?.name} ctrl={a.runtimeAnimatorController?.name} kemik={smr?.bones.Length} kok={smr?.rootBone?.name} ucgen={(smr ? smr.sharedMesh.triangles.Length / 3 : 0)} aktif={a.gameObject.activeInHierarchy}"); }
        foreach (var a in Object.FindObjectsByType<Animation>(FindObjectsInactive.Include, FindObjectsSortMode.None)) sb.AppendLine($"ANIMATION {Yol(a.transform)} poz {a.transform.position:F1} klip={a.clip?.name} {a.clip?.length:F1}s");
        foreach (var e in Object.FindObjectsByType<Etkilesim>(FindObjectsInactive.Include, FindObjectsSortMode.None)) sb.AppendLine($"ETK {e.tur} {Yol(e.transform)} {e.transform.position:F1}");
        foreach (var s in Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None)) sb.AppendLine($"SES {Yol(s.transform)} klip={s.clip?.name} uzay={s.spatialBlend} loop={s.loop} vol={s.volume}");
        foreach (var r in sc.GetRootGameObjects()) sb.Append(r.name + "(" + r.transform.childCount + ") "); sb.AppendLine();
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(t => t.name.ToLower().Contains("ship") || t.name.ToLower().Contains("gemi")).Where(t => !t.parent || !(t.parent.name.ToLower().Contains("ship") || t.parent.name.ToLower().Contains("gemi")))) sb.AppendLine($"GEMI {Yol(t)} {t.position:F1} comp={string.Join(",", t.GetComponents<Component>().Select(c => c.GetType().Name))}");
        return sb.ToString();
    }
    public static string Kemik(string yol)
    {
        var g = AssetDatabase.LoadAssetAtPath<GameObject>(yol); var imp = (ModelImporter)AssetImporter.GetAtPath(yol); var sb = new StringBuilder($"{yol} rig={imp.animationType} "); sb.AppendLine(string.Join(" ", g.GetComponentsInChildren<Transform>().Take(70).Select(t => t.name))); return sb.ToString();
    }
    public static string Gemiler()
    {
        var sb = new StringBuilder();
        foreach (var a in Object.FindObjectsByType<Animator>(FindObjectsSortMode.None).Where(a => !a.isHuman && a.runtimeAnimatorController && a.GetComponentInChildren<SkinnedMeshRenderer>() == null))
            foreach (var c in a.runtimeAnimatorController.animationClips) { var yol = a.transform; var p0 = yol.position; var r0 = yol.rotation; var L = new System.Collections.Generic.List<Vector3>(); for (int i = 0; i <= 4; i++) { c.SampleAnimation(a.gameObject, c.length * i / 4); L.Add(yol.position); } yol.SetPositionAndRotation(p0, r0); var b = a.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((x, y) => { x.Encapsulate(y); return x; }); sb.AppendLine($"{Yol(a.transform)} klip {c.name} {c.length:F0}s loop={c.isLooping} yerler {string.Join(" ", L.Select(v => v.ToString("F0")))} boy {b.size:F0} cocuk {a.transform.childCount}"); }
        return sb.ToString();
    }
    public static string Kur()
    {
        if (EditorApplication.isPlaying) return "oynuyor"; var sb = new StringBuilder(); var y = Object.FindAnyObjectByType<GorevYoneticisi>(); var k = y.korsan; const string ML = "Assets/Materials/Liman/";
        Transform B(string son) => k.GetComponentsInChildren<Transform>().First(t => t.name.EndsWith(":" + son));
        var ku = k.GetComponent<ElUzat>(); if (!ku) ku = k.gameObject.AddComponent<ElUzat>(); ku.omuz = B("RightArm"); ku.dirsek = B("RightForeArm"); ku.el = B("RightHand"); sb.Append($"kol {ku.omuz.name} {ku.dirsek.name} {ku.el.name} olcek {ku.el.lossyScale.x:F3}; ");
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(t => t && t.name == "KorsaninPusulasi").ToArray()) Object.DestroyImmediate(t.gameObject);
        var pir = VGorev.Mat("Pusula_Pirinc", new Color(.78f, .56f, .22f), .6f, .55f, new Color(.30f, .19f, .05f)); var kad = VGorev.Mat("Pusula_Kadran", Color.white); var kir = VGorev.Mat("Muhur_Kirmizi", new Color(.8f, .07f, .05f)); var gum = VGorev.Mat("Ev_Gumus", new Color(.72f, .73f, .75f), .6f, .6f);
        var ps = VGorev.Grup("KorsaninPusulasi", y.transform, ku.el.position, Quaternion.identity); VGorev.Sekil(PrimitiveType.Cylinder, "Kasa", ps, new Vector3(0, .0125f, 0), new Vector3(.12f, .0125f, .12f), pir); VGorev.Sekil(PrimitiveType.Quad, "Kadran", ps, new Vector3(0, .0258f, 0), new Vector3(.105f, .105f, 1), kad, new Vector3(90, 0, 0)); var ib = VGorev.Grup("Ibre", ps, ps.position + Vector3.up * .029f, Quaternion.Euler(0, 30, 0)); VGorev.Sekil(PrimitiveType.Cube, "Uc", ib, new Vector3(0, 0, .019f), new Vector3(.007f, .003f, .038f), kir); VGorev.Sekil(PrimitiveType.Cube, "Kuyruk", ib, new Vector3(0, 0, -.019f), new Vector3(.007f, .003f, .038f), gum); var kp = VGorev.Grup("Kapak", ps, ps.position + Vector3.forward * .06f + Vector3.up * .02f, Quaternion.Euler(-100, 0, 0)); VGorev.Sekil(PrimitiveType.Cylinder, "Kapak", kp, new Vector3(0, .004f, -.06f), new Vector3(.12f, .004f, .12f), pir);
        ps.gameObject.SetActive(false); ku.elindeki = ps; y.korsanKolu = ku; EditorUtility.SetDirty(ku); EditorUtility.SetDirty(y);
        // gemi sesleri
        foreach (var ad in new[] { "Ship (1)", "01.c4d (1)" })
        {
            var g = GameObject.Find(ad).transform; var hedef = g.GetComponent<Renderer>() ? g : g.GetComponentsInChildren<Renderer>().OrderByDescending(r => r.bounds.size.sqrMagnitude).First().transform; if (ad == "Ship (1)") hedef = g;
            foreach (var t in g.GetComponentsInChildren<Transform>().Where(t => t.name == "GemiSesi").ToArray()) Object.DestroyImmediate(t.gameObject);
            var go = new GameObject("GemiSesi"); go.transform.SetParent(hedef, false); var a = go.AddComponent<AudioSource>(); a.playOnAwake = false; a.loop = true; a.spatialBlend = 1; a.rolloffMode = AudioRolloffMode.Logarithmic; a.minDistance = 12; a.maxDistance = 160; a.dopplerLevel = 0; a.volume = .7f; go.AddComponent<GemiSesi>(); sb.Append($"ses {Yol(go.transform)}; ");
        }
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene()); return sb.ToString();
    }
    public static string Cevre(float x, float z, float r)
    {
        var sb = new StringBuilder(); var c = new Vector3(x, 0, z);
        foreach (var g in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(q => { var b = q.bounds; var d = new Vector3(b.center.x, 0, b.center.z) - c; return d.magnitude < r && b.size.magnitude < 12; }).OrderBy(q => (new Vector3(q.bounds.center.x, 0, q.bounds.center.z) - c).magnitude).Take(40))
            sb.AppendLine($"{g.name} ({g.transform.parent?.name}) merkez {g.bounds.center:F1} boy {g.bounds.size:F1}");
        return sb.ToString();
    }
    public static string SurahiCevre() => Cevre(529.5f, 623.8f, 7);
    public static string Ustler() { VEv.Ust("ust_kasaba", new Vector3(575, 20, 595), 42, 900, 900); VEv.Ust("ust_gemi", new Vector3(612, 20, 586), 22, 700, 700); var sb = new StringBuilder(); foreach (var p in new[] { new Vector2(612, 580), new Vector2(612, 586), new Vector2(612, 592), new Vector2(609, 586), new Vector2(615, 586), new Vector2(612, 598), new Vector2(612, 575) }) { var ok = Physics.Raycast(new Vector3(p.x, 20, p.y), Vector3.down, out var h, 60); sb.Append($"{p} y={(ok ? h.point.y : 0):F2} {h.collider?.name}; "); } return sb.ToString(); }
    public static string Guverte() { var sb = new StringBuilder(); var gem = GameObject.Find("Ship").transform; for (float a = -8; a <= 8; a += 2) for (float b = -2; b <= 2; b += 2) { var p = new Vector3(612, 0, 586) + new Vector3(.62f, 0, -.78f) * a + new Vector3(.78f, 0, .62f) * b; foreach (var h in Physics.RaycastAll(p + Vector3.up * 40, Vector3.down, 80).OrderBy(h => -h.point.y).Take(2)) sb.Append($"({p.x:F1},{p.z:F1}) y={h.point.y:F2} {h.collider.name} {(h.collider.transform.IsChildOf(gem) ? "GEMI" : "")} | "); sb.AppendLine(); } return sb.ToString(); }
    public static string Resim()
    {
        VEv.Ust("ust_surahi", new Vector3(529.5f, 0, 623.8f), 9, 700, 700);
        VEv.Sayfa("surahi", 2, 800, 500, (new Vector3(535, -13.5f, 630), new Vector3(529.5f, -16f, 623.8f), 50), (new Vector3(522, -13.5f, 628), new Vector3(529.5f, -16f, 623.8f), 50), (new Vector3(590, -8, 640), new Vector3(560, -14, 590), 60), (new Vector3(611, -6, 600), new Vector3(611, -13, 585), 60));
        return "ok";
    }
    static AnimationClip Fbx(string yol, string ad = null) => AssetDatabase.LoadAllAssetsAtPath(yol).OfType<AnimationClip>().First(a => !a.name.StartsWith("__") && (ad == null || a.name == ad));
    static AnimatorState Durum(UnityEditor.Animations.AnimatorStateMachine sm, string ad, Motion m, float hiz = 1)
    {
        var st = sm.states.Select(x => x.state).FirstOrDefault(x => x.name == ad) ?? sm.AddState(ad); st.motion = m; st.speed = hiz; st.writeDefaultValues = true; return st;
    }
    public static string Korsanlar()
    {
        if (EditorApplication.isPlaying) return "oynuyor"; var sb = new StringBuilder(); var y = Object.FindAnyObjectByType<GorevYoneticisi>(); const string KD = "Assets/Materials/IslandModels/Korsanlar/";
        // denetleyiciler
        var ec = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Materials/IslandModels/EveController.controller"); var esm = ec.layers[0].stateMachine; Durum(esm, "DovusDurus", VKorsan.Kl("Fighting Idle")); Durum(esm, "Yumruk", VKorsan.Kl("Punching")); Durum(esm, "DarbeAl", VKorsan.Kl("Taking Punch")); EditorUtility.SetDirty(ec);
        var yol = KD + "KorsanAnim.controller"; var kc = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>(yol) ?? UnityEditor.Animations.AnimatorController.CreateAnimatorControllerAtPath(yol); var sm = kc.layers[0].stateMachine;
        var ilk = Durum(sm, "SarhosDurus", VKorsan.Kl("Drunk Idle")); Durum(sm, "SarhosYuru", VKorsan.Kl("Drunk Walk")); Durum(sm, "Oturma", VKorsan.Kl("Sitting Rubbing Arm")); Durum(sm, "Kalkma", VKorsan.Kl("Sit To Stand")); Durum(sm, "Oturma_Ters", VKorsan.Kl("Sit To Stand"), -1); Durum(sm, "DovusDurus", VKorsan.Kl("Fighting Idle")); Durum(sm, "Yumruk", VKorsan.Kl("Punching")); Durum(sm, "DarbeAl", VKorsan.Kl("Taking Punch"));
        Durum(sm, "Konusma", Fbx("Assets/Animations/Ch21_nonPBR@Talking.fbx")); Durum(sm, "Dinleme", Fbx("Assets/Animations/Skeletonzombie T Avelange@Breathing Idle.fbx")); Durum(sm, "Selam", Fbx("Assets/Animations/Skeletonzombie T Avelange@Standing Greeting.fbx")); sm.defaultState = ilk; EditorUtility.SetDirty(kc); AssetDatabase.SaveAssets();
        foreach (var yl in new[] { "Assets/Animations/Ch21_nonPBR@Talking.fbx", "Assets/Animations/Skeletonzombie T Avelange@Breathing Idle.fbx" }) sb.Append($"{System.IO.Path.GetFileName(yl)} dongu={Fbx(yl).isLooping}; ");
        // kok
        var eski = GameObject.Find("AdaKorsanlari"); if (eski) Object.DestroyImmediate(eski); foreach (var t in GameObject.Find("Ship").GetComponentsInChildren<Transform>(true).Where(t => t.name.StartsWith("Antrenman_")).ToArray()) if (t) Object.DestroyImmediate(t.gameObject); var kok = new GameObject("AdaKorsanlari").transform;
        Vector3 Zemin(float x, float z) { foreach (var h in Physics.RaycastAll(new Vector3(x, 10, z), Vector3.down, 60).OrderBy(h => h.distance)) if (!h.collider.isTrigger && !h.collider.GetComponentInParent<CharacterController>()) return h.point; return new Vector3(x, -17, z); }
        GameObject Koy(string ad, string rol, Vector3 yer, float yon) { var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(ad == "Koylu" ? VKorsan.TD + "Koylu/Koylu.prefab" : KD + "Korsan_" + ad + ".prefab"), kok); g.name = rol + "_" + ad; if (ad == "Koylu") g.transform.localScale = Vector3.one * .72f; g.transform.SetPositionAndRotation(yer, Quaternion.Euler(0, yon, 0)); g.GetComponent<Animator>().runtimeAnimatorController = kc; var cap = g.AddComponent<CapsuleCollider>(); cap.center = new Vector3(0, .9f, 0); cap.height = 1.8f; cap.radius = .28f; var ust = Physics.OverlapCapsule(yer + Vector3.up * .5f, yer + Vector3.up * 1.6f, .3f).Where(c => c != cap && !c.isTrigger).Select(c => c.name).ToArray(); sb.Append($"\n{g.name} {yer:F2} cakisma: {string.Join(",", ust)}"); return g; }
        KorsanDavranis Dv(GameObject g, KorsanDavranis.Mod m) { var d = g.AddComponent<KorsanDavranis>(); d.mod = m; return d; }
        // 1) sandalye ve sarhos
        float yon = 150; var ileri = Quaternion.Euler(0, yon, 0) * Vector3.forward; var taban = Zemin(528.6f, 621.9f); var sn = VGorev.Grup("Sandalye", kok, taban, Quaternion.Euler(0, yon, 0)); var ah = VGorev.Mat("Ev_Ahsap", new Color(.50f, .33f, .19f));
        VGorev.Sekil(PrimitiveType.Cube, "Oturak", sn, new Vector3(0, .415f, -.02f), new Vector3(.48f, .05f, .46f), ah); foreach (var (x, z) in new[] { (-.21f, .18f), (.21f, .18f), (-.21f, -.22f), (.21f, -.22f) }) VGorev.Sekil(PrimitiveType.Cube, "Ayak", sn, new Vector3(x, .195f, z), new Vector3(.045f, .39f, .045f), ah);
        foreach (var x in new[] { -.21f, .21f }) VGorev.Sekil(PrimitiveType.Cube, "Dikme", sn, new Vector3(x, .7f, -.23f), new Vector3(.045f, .58f, .045f), ah); foreach (var yy in new[] { .66f, .86f }) VGorev.Sekil(PrimitiveType.Cube, "Cita", sn, new Vector3(0, yy, -.23f), new Vector3(.42f, .07f, .025f), ah); var sc = sn.gameObject.AddComponent<BoxCollider>(); sc.center = new Vector3(0, .25f, -.02f); sc.size = new Vector3(.5f, .5f, .5f);
        var sh = Koy("Sarisin", "Sarhos", taban - Vector3.up * y.oturmaFarki, yon); Object.DestroyImmediate(sh.GetComponent<CapsuleCollider>()); var sd = Dv(sh, KorsanDavranis.Mod.Dur); sd.durum = "Oturma"; var se = sh.AddComponent<Etkilesim>(); se.tur = Etkilesim.Tur.Sarhos; se.butonYazisi = "Konuş"; se.mesafe = 2.4f; var sk = sh.AddComponent<CapsuleCollider>(); sk.center = new Vector3(0, .7f, .05f); sk.height = 1.4f; sk.radius = .3f;
        y.sarhos = sh.GetComponent<Animator>(); y.sandalye = sn; sb.Append($"\nsandalye {taban:F2} kavga yeri {taban + ileri * 1.64f:F2}");
        // 2) sohbet eden ikili
        var a1 = Zemin(559.6f, 618.6f); var a2 = Zemin(560.6f, 619.6f); var g1 = Koy("Biyikli", "Sohbet", a1, Quaternion.LookRotation(a2 - a1).eulerAngles.y); var g2 = Koy("Koylu", "Sohbet", a2, Quaternion.LookRotation(a1 - a2).eulerAngles.y); var d1 = Dv(g1, KorsanDavranis.Mod.Sohbet); var d2 = Dv(g2, KorsanDavranis.Mod.Sohbet); d1.esi = d2; d2.esi = d1; d1.basla = true;
        // 3) sarhos yuruyen
        var yA = Zemin(577.8f, 613.7f); var yB = Zemin(589f, 606.2f); var g3 = Koy("Yelekli", "Sarhoskaci", yA, Quaternion.LookRotation(yB - yA).eulerAngles.y); var d3 = Dv(g3, KorsanDavranis.Mod.Sarhos); d3.yolUzunlugu = Vector3.Distance(yA, yB); var rb = g3.AddComponent<Rigidbody>(); rb.isKinematic = true;
        // 4) guvertede antrenman
        var b1 = Zemin(609.4f, 589.0f); var b2 = b1 + new Vector3(.62f, 0, -.78f).normalized * 1.05f; b2 = Zemin(b2.x, b2.z); var g4 = Koy("Kirmizi", "Antrenman", b1, Quaternion.LookRotation(b2 - b1).eulerAngles.y); var g5 = Koy("Sakalli", "Antrenman", b2, Quaternion.LookRotation(b1 - b2).eulerAngles.y); var d4 = Dv(g4, KorsanDavranis.Mod.Antrenman); var d5 = Dv(g5, KorsanDavranis.Mod.Antrenman); d4.esi = d5; d5.esi = d4; d4.basla = true; g4.transform.SetParent(GameObject.Find("Ship").transform, true); g5.transform.SetParent(GameObject.Find("Ship").transform, true);
        // sesler
        var gic = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sesler/455757__kyles__door-wood-old-slow-creaks-open-close-or-ship-hull-list2.flac"); foreach (var gs in Object.FindObjectsByType<GemiSesi>(FindObjectsSortMode.None)) { var a = gs.GetComponent<AudioSource>(); a.clip = gic; a.minDistance = 6; a.maxDistance = 45; a.volume = .9f; EditorUtility.SetDirty(a); }
        var amb = y.transform.Find("Ambiyans"); if (amb) Object.DestroyImmediate(amb.gameObject); var ag = new GameObject("Ambiyans"); ag.transform.SetParent(y.transform, false); var aa = ag.AddComponent<AudioSource>(); aa.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sesler/Ambiyans_Ada.wav"); aa.loop = true; aa.playOnAwake = true; aa.spatialBlend = 0; aa.volume = .35f; ag.SetActive(false); BoksDurumlari();
        EditorUtility.SetDirty(y); UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene()); return sb.ToString();
    }
    public static string KorsanResim()
    {
        var y = Object.FindAnyObjectByType<GorevYoneticisi>(); var s = y.sandalye; var f = s.forward; var c = s.position + Vector3.up * .8f; var L = new List<(Vector3, Vector3, float)> { (c + f * 3.2f + s.right * 1.2f + Vector3.up * .5f, c, 45), (c + s.right * 2.6f + f * .6f, c, 45) };
        foreach (var n in new[] { "Sohbet_Biyikli", "Sarhoskaci_Yelekli", "Antrenman_Kirmizi" }) { var t = GameObject.Find(n).transform; L.Add((t.position + t.forward * 3.2f + t.right * 2.2f + Vector3.up * 1.8f, t.position + Vector3.up * 1, 45)); }
        foreach (var a in Object.FindObjectsByType<Animator>(FindObjectsSortMode.None).Where(a => a.runtimeAnimatorController && a.runtimeAnimatorController.name == "KorsanAnim")) { var d = a.GetComponent<KorsanDavranis>(); var ad = d.mod == KorsanDavranis.Mod.Dur ? d.durum : d.mod == KorsanDavranis.Mod.Sohbet ? (d.basla ? "Konusma" : "Dinleme") : d.mod == KorsanDavranis.Mod.Sarhos ? "SarhosYuru" : (d.basla ? "Yumruk" : "DovusDurus"); var cl = ((UnityEditor.Animations.AnimatorController)a.runtimeAnimatorController).layers[0].stateMachine.states.First(x => x.state.name == ad).state.motion as AnimationClip; var p = a.transform.position; var r = a.transform.rotation; cl.SampleAnimation(a.gameObject, cl.length * .45f); a.transform.SetPositionAndRotation(p, r); }
        VEv.Sayfa("korsan_yer", 3, 640, 480, L.ToArray()); return "ok";
    }
    public static string Sesler() { var sb = new StringBuilder(); foreach (var a in Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None)) sb.Append($"\n{a.name} <{a.transform.parent?.name}> clip={a.clip?.name} vol={a.volume} loop={a.loop} awake={a.playOnAwake} 3d={a.spatialBlend} rolloff={a.rolloffMode} {a.minDistance}-{a.maxDistance} pos={a.transform.position:F0}"); return sb.ToString(); }
    public static string SesKis()
    {
        var y = Object.FindAnyObjectByType<GorevYoneticisi>(); var gic = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sesler/455757__kyles__door-wood-old-slow-creaks-open-close-or-ship-hull-list2.flac");
        void Yakin(AudioSource a, float min, float max, float v) { a.clip = gic; a.loop = true; a.spatialBlend = 1; a.rolloffMode = AudioRolloffMode.Linear; a.minDistance = min; a.maxDistance = max; a.volume = v; a.dopplerLevel = 0; EditorUtility.SetDirty(a); }
        foreach (var gs in Object.FindObjectsByType<GemiSesi>(FindObjectsSortMode.None)) Yakin(gs.GetComponent<AudioSource>(), 4, 28, .55f);
        var gemi = GameObject.Find("Ship").transform; var t = gemi.Find("GemiSesi"); if (!t) { t = new GameObject("GemiSesi").transform; t.SetParent(gemi, false); t.gameObject.AddComponent<AudioSource>(); t.gameObject.AddComponent<GemiSesi>(); } t.position = new Vector3(612, -16, 586); Yakin(t.GetComponent<AudioSource>(), 2, 13, .4f);
        foreach (var a in y.GetComponentsInChildren<AudioSource>(true)) { if (a.name == "Ambiyans") a.volume = .14f; if (a.name == "KonusmaSesi") a.volume = .25f; EditorUtility.SetDirty(a); }
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene()); return Sesler();
    }
    public static string KaptanBak()
    {
        var y = Object.FindAnyObjectByType<GorevYoneticisi>(); var k = y.kaptan; var sb = new StringBuilder($"kaptan {k.name} {k.position:F2} rot {k.eulerAngles.y:F0} olcek {k.lossyScale:F2} prefab={PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(k.gameObject)}\n");
        foreach (var c in k.GetComponents<Component>()) sb.Append(c.GetType().Name + " "); var an = k.GetComponentInChildren<Animator>(); if (an) sb.Append($"\nanimator {an.name} ctrl={an.runtimeAnimatorController?.name} avatar={an.avatar?.name} human={an.isHuman} durumlar: " + (an.runtimeAnimatorController is UnityEditor.Animations.AnimatorController ac ? string.Join(",", ac.layers[0].stateMachine.states.Select(q => q.state.name + "=" + q.state.motion?.name)) : ""));
        sb.Append("\ncocuklar: " + string.Join(",", k.GetComponentsInChildren<Transform>().Where(t => t.parent == k).Select(t => t.name))); var rs = k.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); sb.Append($"\nboy {b.size.y:F2}");
        foreach (var e in k.GetComponentsInChildren<Etkilesim>()) sb.Append($"\netkilesim {e.name} {e.tur}");
        sb.Append("\nkaptan referanslari: "); foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)) { var so = new SerializedObject(mb); var it = so.GetIterator(); while (it.NextVisible(true)) if (it.propertyType == SerializedPropertyType.ObjectReference && it.objectReferenceValue && (it.objectReferenceValue == k || it.objectReferenceValue == k.gameObject || (it.objectReferenceValue is Component cc && cc.transform.IsChildOf(k)))) sb.Append($"{mb.GetType().Name}.{it.propertyPath}; "); }
        return sb.ToString();
    }
    public static string KaptanDegistir()
    {
        var y = Object.FindAnyObjectByType<GorevYoneticisi>(); var eski = GameObject.Find("Character_Final_01"); if (!eski) return "eski kaptan yok"; var es = eski.GetComponent<Etkilesim>(); var ec = eski.GetComponent<CapsuleCollider>();
        var var0 = GameObject.Find("Kaptan"); if (var0) Object.DestroyImmediate(var0);
        var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Materials/IslandModels/Korsanlar/Kaptan_Yeni.prefab"), eski.transform.parent); g.name = "Kaptan"; g.transform.SetPositionAndRotation(eski.transform.position, eski.transform.rotation);
        g.GetComponent<Animator>().runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Materials/IslandModels/Korsanlar/KorsanAnim.controller");
        var d = g.AddComponent<KorsanDavranis>(); d.mod = KorsanDavranis.Mod.Dur; d.durum = "Dinleme";
        var c = g.AddComponent<CapsuleCollider>(); c.center = new Vector3(0, .95f, 0); c.height = 1.9f; c.radius = .3f;
        var e = g.AddComponent<Etkilesim>(); e.tur = es.tur; e.butonYazisi = es.butonYazisi; e.mesafe = es.mesafe; e.isaret = es.isaret; if (e.isaret && e.isaret.transform.IsChildOf(eski.transform)) { var w = e.isaret.transform.position; e.isaret.transform.SetParent(g.transform, true); e.isaret.transform.position = new Vector3(w.x, g.transform.position.y + 2.35f, w.z); }
        y.kaptan = g.transform; var hp = Object.FindAnyObjectByType<HaritaPaneli>(FindObjectsInactive.Include); for (int i = 0; i < hp.hedefler.Length; i++) if (hp.hedefler[i] == es) hp.hedefler[i] = e; EditorUtility.SetDirty(hp); EditorUtility.SetDirty(y);
        eski.SetActive(false); UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        return $"kaptan degisti {g.transform.position:F2} isaret={(e.isaret ? e.isaret.name : "-")} eski kapatildi";
    }
    public static string KaptanResim() { var k = GameObject.Find("Kaptan").transform; var m = k.position + Vector3.up * 1.1f; var bs = new[] { k.GetComponent<Animator>() }; var cl = Fbx("Assets/Animations/Skeletonzombie T Avelange@Breathing Idle.fbx"); var p = k.position; var r = k.rotation; cl.SampleAnimation(k.gameObject, 1); k.SetPositionAndRotation(p, r); VEv.Sayfa("kaptan_yeni", 2, 700, 600, new[] { (m + k.forward * 3.2f + k.right * 1f + Vector3.up * .3f, m, 40f), (m + k.forward * 6f - k.right * 3f + Vector3.up * 1.5f, m, 50f) }); return "ok"; }
    public static string SesSade()
    {
        var y = Object.FindAnyObjectByType<GorevYoneticisi>(); var a = y.transform.Find("Ambiyans"); if (a) { a.GetComponent<AudioSource>().playOnAwake = false; a.GetComponent<AudioSource>().enabled = false; a.gameObject.SetActive(false); }
        foreach (var gs in Object.FindObjectsByType<GemiSesi>(FindObjectsSortMode.None)) { var s = gs.GetComponent<AudioSource>(); bool yanasik = gs.transform.parent.name == "Ship"; s.volume = yanasik ? .22f : .3f; s.minDistance = yanasik ? 1.5f : 3; s.maxDistance = yanasik ? 9 : 20; EditorUtility.SetDirty(s); }
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene()); return Sesler();
    }
    public static string BoksDurumlari()
    {
        var ec = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Materials/IslandModels/EveController.controller"); var e = ec.layers[0].stateMachine;
        Durum(e, "DovusDurus", VKorsan.Bk("Bekle")); Durum(e, "Yumruk", VKorsan.Bk("Jab")); Durum(e, "DarbeAl", VKorsan.Bk("MideDarbe")); Durum(e, "Savus", VKorsan.Bk("GeriAdim")); EditorUtility.SetDirty(ec);
        var kc = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Materials/IslandModels/Korsanlar/KorsanAnim.controller"); var k = kc.layers[0].stateMachine;
        Durum(k, "DovusDurus", VKorsan.Bk("Bekle")); Durum(k, "Yumruk", VKorsan.Bk("Jab")); Durum(k, "Krose", VKorsan.Bk("Krose"), .8f); Durum(k, "DarbeAl", VKorsan.Bk("KafaDarbe")); Durum(k, "Savus", VKorsan.Bk("GeriAdim")); Durum(k, "Yenilgi", VKorsan.Bk("Yenilgi")); EditorUtility.SetDirty(kc);
        AssetDatabase.SaveAssets(); return "eve: " + string.Join(",", e.states.Select(q => q.state.name)) + "\nkorsan: " + string.Join(",", k.states.Select(q => q.state.name + "=" + q.state.motion?.name));
    }
    public static string HizliDuzelt()
    {
        var y = Object.FindAnyObjectByType<GorevYoneticisi>(); var e = y.kaptan.GetComponent<Etkilesim>(); e.mesafe = 3.2f; EditorUtility.SetDirty(e);
        const string yol = "Assets/Animations/Korsan/Oturma_Yeni.fbx"; var i = (ModelImporter)AssetImporter.GetAtPath(yol); i.animationType = ModelImporterAnimationType.Human; i.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel; i.importCameras = i.importLights = false; i.materialImportMode = ModelImporterMaterialImportMode.None; i.SaveAndReimport();
        var c = i.defaultClipAnimations; foreach (var q in c) { q.name = "OturmaYeni"; q.loopTime = true; q.lockRootRotation = q.lockRootHeightY = q.lockRootPositionXZ = true; q.keepOriginalOrientation = q.keepOriginalPositionY = q.keepOriginalPositionXZ = true; } i.clipAnimations = c; i.SaveAndReimport();
        var cl = AssetDatabase.LoadAllAssetsAtPath(yol).OfType<AnimationClip>().First(q => !q.name.StartsWith("__"));
        var kc = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Materials/IslandModels/Korsanlar/KorsanAnim.controller"); Durum(kc.layers[0].stateMachine, "Oturma", cl); EditorUtility.SetDirty(kc); AssetDatabase.SaveAssets();
        // kalça yüksekliği: eski oturuşla farkı ölç
        var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Materials/IslandModels/Korsanlar/Korsan_Sarisin.prefab")); g.transform.position = new Vector3(0, 500, 0); var an = g.GetComponent<Animator>();
        cl.SampleAnimation(g, 1); float yeni = an.GetBoneTransform(HumanBodyBones.Hips).position.y - 500; VKorsan.Kl("Sit To Stand").SampleAnimation(g, 0); float eski = an.GetBoneTransform(HumanBodyBones.Hips).position.y - 500; Object.DestroyImmediate(g);
        y.oturmaFarki = Mathf.Max(0, yeni - eski); var sh = y.sarhos.transform; sh.position = y.sandalye.position - Vector3.up * y.oturmaFarki; EditorUtility.SetDirty(y); EditorUtility.SetDirty(sh);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        return $"klip {cl.name} {cl.length:F1}s insan={cl.isHumanMotion}; kalca yeni {yeni:F2} eski {eski:F2} fark {y.oturmaFarki:F2}";
    }
    public static string Durdur() { EditorApplication.isPlaying = false; return "durdu"; }
}
