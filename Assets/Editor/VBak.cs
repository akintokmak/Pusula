using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
public static class VBak
{
    public static string Otur()
    {
        var y = Object.FindAnyObjectByType<GorevYoneticisi>(); var s = y.sandalye; var k = y.sarhos.transform; var sb = new StringBuilder();
        sb.Append($"sandalye {s.name} {s.position:F2} rotY {s.eulerAngles.y:F0} ileri {s.forward:F2} | sarhos {k.position:F2} rotY {k.eulerAngles.y:F0} rootMotion={y.sarhos.applyRootMotion} oturmaFarki={y.oturmaFarki}");
        var rs = s.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); sb.Append($"\nsandalye kutu {b.min:F2} {b.max:F2}");
        var ac = (UnityEditor.Animations.AnimatorController)y.sarhos.runtimeAnimatorController; var cl = ac.layers[0].stateMachine.states.First(x => x.state.name == "Oturma").state.motion as AnimationClip;
        var p = k.position; var q = k.rotation; cl.SampleAnimation(k.gameObject, 1f); k.SetPositionAndRotation(p, q);
        var an = y.sarhos; var hip = an.GetBoneTransform(HumanBodyBones.Hips); sb.Append($"\nkalca {hip.position:F2}");
        var c = s.position + Vector3.up * .6f;
        foreach (var d in Object.FindObjectsByType<KorsanDavranis>(FindObjectsSortMode.None)) sb.Append($"\n{d.name} mod={d.mod} {d.transform.position:F2} par={d.transform.parent?.name} olcek={d.transform.lossyScale.x:F2}");
        VEv.Sayfa("otur_yakin", 2, 700, 600, new[] { (c + s.right * 2.2f + Vector3.up * .2f, c, 40f), (c + s.forward * 2.2f + s.right * .8f + Vector3.up * .4f, c, 40f) });
        return sb.ToString();
    }
    public static string Gemi()
    {
        var L = new System.Collections.Generic.List<(Vector3, Vector3, float)>();
        foreach (var n in new[] { "Antrenman_Kirmizi", "Antrenman_Sakalli" }) { var t = GameObject.Find(n).transform; var an = t.GetComponent<Animator>(); var ac = (UnityEditor.Animations.AnimatorController)an.runtimeAnimatorController; var cl = ac.layers[0].stateMachine.states.First(x => x.state.name == "DovusDurus").state.motion as AnimationClip; var p = t.position; var r = t.rotation; cl.SampleAnimation(t.gameObject, .5f); t.SetPositionAndRotation(p, r); var m = t.position + Vector3.up * 1f; L.Add((m + t.forward * 2.6f + t.right * .8f + Vector3.up * .3f, m, 40f)); L.Add((m - t.forward * 2.6f + t.right * .8f + Vector3.up * .3f, m, 40f)); }
        VEv.Sayfa("gemi_korsan", 2, 600, 600, L.ToArray()); return "ok";
    }
    static UnityEditor.Animations.AnimatorState St(UnityEditor.Animations.AnimatorStateMachine sm, string ad, Motion m, float hiz = 1)
    { var st = sm.states.Select(x => x.state).FirstOrDefault(x => x.name == ad) ?? sm.AddState(ad); st.motion = m; st.speed = hiz; st.writeDefaultValues = true; return st; }
    public static string YeniKlipler()
    {
        var sb = new StringBuilder();
        foreach (var ad in new[] { "Dusme", "Kalkma", "Alay" })
        {
            var y = VKorsan.BD + "Boks_" + ad + ".fbx"; var i = (ModelImporter)AssetImporter.GetAtPath(y); i.animationType = ModelImporterAnimationType.Human; i.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel; i.importCameras = i.importLights = false; i.materialImportMode = ModelImporterMaterialImportMode.None; i.SaveAndReimport();
            var c = i.defaultClipAnimations; foreach (var q in c) { q.name = "Boks_" + ad; q.loopTime = false; q.lockRootRotation = q.lockRootHeightY = q.lockRootPositionXZ = true; q.keepOriginalOrientation = q.keepOriginalPositionY = q.keepOriginalPositionXZ = true; } i.clipAnimations = c; i.SaveAndReimport();
        }
        var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Materials/IslandModels/Korsanlar/Korsan_Sarisin.prefab")); g.transform.position = new Vector3(0, 500, 0); var an = g.GetComponent<Animator>();
        foreach (var ad in new[] { "Dusme", "Kalkma", "Alay" })
        {
            var c = VKorsan.Bk(ad); sb.Append($"\n{ad} {c.length:F2}s insan={c.isHumanMotion}: ");
            for (float t = 0; t <= c.length + .001f; t += .2f) { c.SampleAnimation(g, t); var h = g.transform.InverseTransformPoint(an.GetBoneTransform(HumanBodyBones.Head).position); sb.Append($"[{t:F1} kafa {h.y:F2}/{h.z:F2}]"); }
        }
        Object.DestroyImmediate(g);
        var ec = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Materials/IslandModels/EveController.controller"); St(ec.layers[0].stateMachine, "Dusme", VKorsan.Bk("Dusme")); St(ec.layers[0].stateMachine, "Kalkma", VKorsan.Bk("Kalkma")); EditorUtility.SetDirty(ec);
        var kc = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Materials/IslandModels/Korsanlar/KorsanAnim.controller"); St(kc.layers[0].stateMachine, "Alay", VKorsan.Bk("Alay")); EditorUtility.SetDirty(kc);
        AssetDatabase.SaveAssets(); return sb.ToString();
    }
    public static string Yerlestir()
    {
        var y = Object.FindAnyObjectByType<GorevYoneticisi>(); var sh = y.sarhos.transform; sh.position = y.sandalye.position + y.sandalye.forward * y.oturmaIleri - Vector3.up * y.oturmaFarki; EditorUtility.SetDirty(sh);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene()); UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        return $"sarhos {sh.position:F2} ileri {y.oturmaIleri}";
    }
    public static string Kalca()
    {
        var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Materials/IslandModels/Korsanlar/Korsan_Sarisin.prefab")); g.transform.position = new Vector3(0, 500, 0); var an = g.GetComponent<Animator>(); var sb = new StringBuilder();
        foreach (var (ad, t) in new[] { ("Dusme", 2.13f), ("Kalkma", 0f), ("Kalkma", 2.7f), ("Bekle", 0f) }) { VKorsan.Bk(ad).SampleAnimation(g, t); var h = g.transform.InverseTransformPoint(an.GetBoneTransform(HumanBodyBones.Hips).position); sb.Append($"\n{ad}@{t} kalca {h:F2}"); }
        Object.DestroyImmediate(g); return sb.ToString();
    }
    public static string Bagla()
    {
        var y = Object.FindAnyObjectByType<GorevYoneticisi>(); y.kavga.konusma = y.konusma; EditorUtility.SetDirty(y.kavga);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene()); UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        return "kavga.konusma=" + y.kavga.konusma.name;
    }
    public static string Konumlar()
    {
        var sb = new StringBuilder("sahne kirli=" + UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty + " oynuyor=" + EditorApplication.isPlaying);
        foreach (var d in Object.FindObjectsByType<KorsanDavranis>(FindObjectsSortMode.None)) { var p = d.transform.position; float zem = float.NaN; var hs = Physics.RaycastAll(p + Vector3.up * 1.5f, Vector3.down, 4); if (hs.Length > 0) zem = hs.Where(h => h.collider.transform != d.transform && !h.collider.isTrigger).Select(h => h.point.y).DefaultIfEmpty(float.NaN).Max(); sb.Append($"\n{d.name} {d.mod} {p:F2} rotY {d.transform.eulerAngles.y:F0} zeminUst {zem:F2} yol {d.yolUzunlugu} sonu {d.transform.position + d.transform.forward * d.yolUzunlugu:F2} carpanlar:" + string.Join(",", hs.Select(h => h.collider.name + "@" + h.point.y.ToString("F2")))); }
        return sb.ToString();
    }
    public static string Kaydet() { UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes(); return "kaydedildi"; }
    // Sarhoşun yolunu boydan boya örnekler: zemin yüksekliği ve önünde engel var mı
    public static string SarhosYolu()
    {
        var d = Object.FindObjectsByType<KorsanDavranis>(FindObjectsSortMode.None).First(x => x.mod == KorsanDavranis.Mod.Sarhos); var sb = new StringBuilder(); var a = d.transform.position; var f = d.transform.forward;
        for (float t = 0; t <= d.yolUzunlugu + .01f; t += 1)
        {
            var p = a + f * t; var hs = Physics.RaycastAll(p + Vector3.up * 1.5f, Vector3.down, 4).Where(h => !h.collider.isTrigger && h.collider.GetComponentInParent<Animator>() == null).ToArray();
            sb.Append($"\n{t:F0} m zemin {(hs.Length > 0 ? hs.Max(h => h.point.y).ToString("F2") : "YOK")} " + string.Join(",", hs.Select(h => h.collider.name)));
        }
        bool engel = Physics.Raycast(a + Vector3.up * .8f, f, out var eh, d.yolUzunlugu) && eh.collider.GetComponentInParent<Animator>() == null; sb.Append(engel ? $"\nENGEL {eh.collider.name} {eh.distance:F1} m" : "\nengel yok");
        return sb.ToString();
    }
    public static string EskiKaptan()
    {
        var sb = new StringBuilder(); var e = GameObject.Find("Character_Final_01"); if (!e) foreach (var t in Resources.FindObjectsOfTypeAll<Transform>()) if (t.name == "Character_Final_01" && t.gameObject.scene.IsValid()) e = t.gameObject;
        var an = e.GetComponentInChildren<Animator>(true); sb.Append($"eski {e.name} aktif={e.activeSelf} ctrl={an?.runtimeAnimatorController?.name}");
        if (an && an.runtimeAnimatorController is UnityEditor.Animations.AnimatorController ac) sb.Append(" varsayilan=" + ac.layers[0].stateMachine.defaultState?.name + " durumlar: " + string.Join(",", ac.layers[0].stateMachine.states.Select(q => q.state.name + "=" + q.state.motion?.name + "(" + AssetDatabase.GetAssetPath(q.state.motion) + ")")));
        var y = Object.FindAnyObjectByType<GorevYoneticisi>(); var k = y.kaptan; var d = k.GetComponent<KorsanDavranis>(); sb.Append($"\nyeni kaptan durum={d?.durum} etkilesim mesafe={k.GetComponent<Etkilesim>()?.mesafe} tur={k.GetComponent<Etkilesim>()?.tur}");
        return sb.ToString();
    }
    public static string KaptanDik()
    {
        var cl = AssetDatabase.LoadAllAssetsAtPath("Assets/Starter Assets/Runtime/ThirdPersonController/Character/Animations/Stand--Idle.anim.fbx").OfType<AnimationClip>().First(c => !c.name.StartsWith("__"));
        var kc = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Materials/IslandModels/Korsanlar/KorsanAnim.controller"); St(kc.layers[0].stateMachine, "KaptanDurus", cl); EditorUtility.SetDirty(kc); AssetDatabase.SaveAssets();
        var y = Object.FindAnyObjectByType<GorevYoneticisi>(); var d = y.kaptan.GetComponent<KorsanDavranis>(); d.durum = "KaptanDurus"; EditorUtility.SetDirty(d);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene()); UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        var k = y.kaptan; var p = k.position; var r = k.rotation; cl.SampleAnimation(k.gameObject, .5f); k.SetPositionAndRotation(p, r); var m = k.position + Vector3.up * 1.1f;
        VEv.Sayfa("kaptan_dik", 2, 600, 600, new[] { (m + k.forward * 3.2f + k.right * 1f + Vector3.up * .3f, m, 40f), (m - k.forward * 3f + k.right * 1.5f + Vector3.up * .3f, m, 40f) });
        return $"klip {cl.name} insan={cl.isHumanMotion} uzunluk {cl.length:F1}";
    }
    static Bounds Kutu(GameObject g) { var rs = g.GetComponentsInChildren<Renderer>().Where(r => r.enabled && !(r is ParticleSystemRenderer)).ToArray(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b; }
    public static string Boylar()
    {
        var sb = new StringBuilder("KARAKTERLER (boy = kemikten: bas ustu - ayak)");
        foreach (var an in Object.FindObjectsByType<Animator>(FindObjectsSortMode.None).Where(a => a.isHuman && a.gameObject.activeInHierarchy))
        {
            var bas = an.GetBoneTransform(HumanBodyBones.Head); var ay = an.GetBoneTransform(HumanBodyBones.LeftFoot); var kal = an.GetBoneTransform(HumanBodyBones.Hips);
            float boyKemik = an.humanScale; var b = Kutu(an.gameObject);
            sb.Append($"\n{an.name} olcek {an.transform.lossyScale.x:F2} kutuY {b.size.y:F2} humanScale {an.humanScale:F2} kalcaYer {kal.position.y - an.transform.position.y:F2} basYer {bas.position.y - an.transform.position.y:F2} ctrl={an.runtimeAnimatorController?.name}");
        }
        sb.Append("\nESYALAR");
        foreach (var g in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(t => t.GetComponent<MeshRenderer>() && System.Text.RegularExpressions.Regex.IsMatch(t.name, "(?i)door|table|chair|sandalye|barrel|masa|kapi|lantern|bench")).GroupBy(q => System.Text.RegularExpressions.Regex.Replace(q.name, @"[ _]?\(?\d+\)?$", "")).Take(25))
        { var e = g.First(); var b = e.GetComponent<Renderer>().bounds; sb.Append($"\n{e.name} x{g.Count()} boyut {b.size:F2}"); }
        return sb.ToString();
    }
    public static string Digerleri()
    {
        var sb = new StringBuilder();
        foreach (var an in Object.FindObjectsByType<Animator>(FindObjectsSortMode.None).Where(a => !a.isHuman && a.gameObject.activeInHierarchy && a.GetComponentInChildren<SkinnedMeshRenderer>()))
        { var b = Kutu(an.gameObject); sb.Append($"\n{an.name} olcek {an.transform.lossyScale.x:F2} kutuY {b.size.y:F2} yer {an.transform.position:F1} par={an.transform.parent?.name}"); }
        var y = Object.FindAnyObjectByType<GorevYoneticisi>(); var c = Kutu(y.sandalye.gameObject); sb.Append($"\nsandalye olcek {y.sandalye.lossyScale.x:F2} boy {c.size.y:F2}");
        foreach (var n in new[] { "Table", "Masa" }) { } 
        return sb.ToString();
    }
    public static string Sira()
    {
        var ad = new[] { "PlayerArmature", "Kaptan", "Sarhoskaci_Yelekli", "Sohbet_Biyikli", "Sohbet_Koylu", "Antrenman_Kirmizi", "Pirate_1_Idle" };
        var sil = new System.Collections.Generic.List<GameObject>(); var o = new Vector3(0, 500, 0); int i = 0; var idle = AssetDatabase.LoadAllAssetsAtPath("Assets/Starter Assets/Runtime/ThirdPersonController/Character/Animations/Stand--Idle.anim.fbx").OfType<AnimationClip>().First(c => !c.name.StartsWith("__"));
        var sb = new StringBuilder();
        foreach (var n in ad)
        {
            var src = GameObject.Find(n); var g = Object.Instantiate(src); g.transform.SetPositionAndRotation(o + Vector3.right * i * 1.1f, Quaternion.Euler(0, 180, 0)); g.transform.localScale = src.transform.lossyScale; sil.Add(g);
            foreach (var mb in g.GetComponentsInChildren<MonoBehaviour>()) mb.enabled = false;
            var an = g.GetComponent<Animator>(); if (an && an.isHuman) { idle.SampleAnimation(g, 1); g.transform.SetPositionAndRotation(o + Vector3.right * i * 1.1f, Quaternion.Euler(0, 180, 0)); }
            var b = Kutu(g); sb.Append($"\n{n} boy {b.max.y - o.y:F2}"); i++;
        }
        var kapi = Object.Instantiate(GameObject.Find("SM_Prop_Door_06")); kapi.transform.position = o + Vector3.right * i * 1.1f; sil.Add(kapi);
        var zemin = GameObject.CreatePrimitive(PrimitiveType.Plane); zemin.transform.position = o; zemin.transform.localScale = Vector3.one * 3; sil.Add(zemin); var isik = new GameObject("i").AddComponent<Light>(); isik.type = LightType.Directional; isik.intensity = 1.6f; isik.transform.rotation = Quaternion.Euler(30, 20, 0); sil.Add(isik.gameObject);
        var m = o + Vector3.right * 3.85f + Vector3.up * 1.1f; VEv.Sayfa("boy_sirasi", 1, 1400, 600, new[] { (m - Vector3.forward * 9f, m, 40f) });
        foreach (var g in sil) Object.DestroyImmediate(g); return sb.ToString();
    }
    public static string Olcekle()
    {
        var sb = new StringBuilder(); var y = Object.FindAnyObjectByType<GorevYoneticisi>();
        void O(string n, float o) { var t = GameObject.Find(n).transform; sb.Append($"\n{n} {t.localScale.x:F2}->{o:F2}"); t.localScale = Vector3.one * o / (t.parent ? t.parent.lossyScale.x : 1); EditorUtility.SetDirty(t); }
        float k = 1.10f / 0.95f;
        var a = GameObject.Find("Antrenman_Kirmizi").transform; var b = GameObject.Find("Antrenman_Sakalli").transform; var ab = b.position - a.position; ab.y = 0; b.position = a.position + ab * k; EditorUtility.SetDirty(b);
        foreach (var n in new[] { "Sohbet_Biyikli", "Antrenman_Kirmizi", "Antrenman_Sakalli", "Sarhos_Sarisin" }) O(n, 1.10f);
        O("Sohbet_Koylu", 0.92f); O("Pirate_1_Idle", 2.13f);
        y.sandalye.localScale = y.sandalye.localScale * k; EditorUtility.SetDirty(y.sandalye);
        y.oturmaIleri = 0.2f * k; y.ayaktaIleri = 0.54f * k; y.oturmaFarki *= k; EditorUtility.SetDirty(y);
        var sh = y.sarhos.transform; sh.position = y.sandalye.position + y.sandalye.forward * y.oturmaIleri - Vector3.up * y.oturmaFarki; EditorUtility.SetDirty(sh);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene()); UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        return sb.ToString() + $"\nsandalye {y.sandalye.localScale.x:F2} oturmaIleri {y.oturmaIleri:F2} ayakta {y.ayaktaIleri:F2} fark {y.oturmaFarki:F3}";
    }
    public static string Sesler()
    {
        var y = Object.FindAnyObjectByType<GorevYoneticisi>(); var kagit = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sesler/papersound.wav"); y.kagitSesi = kagit; EditorUtility.SetDirty(y);
        var tpc = Object.FindAnyObjectByType<StarterAssets.ThirdPersonController>(); tpc.JumpAudioClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sesler/Zipla.wav"); tpc.JumpAudioVolume = .45f; EditorUtility.SetDirty(tpc);
        var kc = y.konusma.konusmaSesi.clip; var sb = new StringBuilder($"konusma klibi {kc.name} {kc.length:F1}s");
        foreach (var d in Object.FindObjectsByType<KorsanDavranis>(FindObjectsSortMode.None).Where(q => q.mod == KorsanDavranis.Mod.Sohbet)) { d.konusmaKlibi = kc; d.ton = d.name.Contains("Koylu") ? .92f : .76f; EditorUtility.SetDirty(d); sb.Append($"\n{d.name} ton {d.ton}"); }
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene()); UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        // Liman sahnesi: liste kağıt sesi ve zıplama
        var ada = UnityEngine.SceneManagement.SceneManager.GetActiveScene().path; var limanYol = AssetDatabase.FindAssets("t:Scene Liman").Select(AssetDatabase.GUIDToAssetPath).FirstOrDefault(q => q.StartsWith("Assets/"));
        sb.Append($"\nliman {limanYol}"); if (limanYol == null) return sb.ToString();
        var lim = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(limanYol, UnityEditor.SceneManagement.OpenSceneMode.Additive);
        foreach (var root in lim.GetRootGameObjects()) { foreach (var l in root.GetComponentsInChildren<KontrolListesi>(true)) { l.kagitSesi = kagit; EditorUtility.SetDirty(l); sb.Append(" liste"); } foreach (var t in root.GetComponentsInChildren<StarterAssets.ThirdPersonController>(true)) { t.JumpAudioClip = tpc.JumpAudioClip; t.JumpAudioVolume = .45f; EditorUtility.SetDirty(t); sb.Append(" tpc"); } }
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(lim); UnityEditor.SceneManagement.EditorSceneManager.CloseScene(lim, true);
        return sb.ToString();
    }
    static void Al(string yol, bool dongu, bool kokXZ)
    {
        var i = (ModelImporter)AssetImporter.GetAtPath(yol); i.animationType = ModelImporterAnimationType.Human; i.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel; i.importCameras = i.importLights = false; i.materialImportMode = ModelImporterMaterialImportMode.None; i.SaveAndReimport();
        var c = i.defaultClipAnimations; var ad = System.IO.Path.GetFileNameWithoutExtension(yol); foreach (var q in c) { q.name = ad; q.loopTime = dongu; q.lockRootRotation = q.lockRootHeightY = true; q.lockRootPositionXZ = kokXZ; q.keepOriginalOrientation = q.keepOriginalPositionY = q.keepOriginalPositionXZ = true; } i.clipAnimations = c; i.SaveAndReimport();
    }
    static AnimationClip K(string yol) => AssetDatabase.LoadAllAssetsAtPath(yol).OfType<AnimationClip>().First(c => !c.name.StartsWith("__"));
    public static string Yeniler2()
    {
        var sb = new StringBuilder(); const string B = "Assets/Animations/";
        foreach (var n in new[] { "Aparkat", "Kanca", "AparkatYe", "KancaYe" }) Al(B + "Boks/Boks_" + n + ".fbx", false, true);
        Al(B + "Korsan/Kaptan_ElleriArkada.fbx", true, true);
        Al(B + "Eve/Eve_Bekle.fbx", true, true); Al(B + "Eve/Eve_Yuru.fbx", true, false); Al(B + "Eve/Eve_Kos.fbx", true, false);
        var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Materials/IslandModels/Korsanlar/Korsan_Sarisin.prefab")); g.transform.position = new Vector3(0, 500, 0); g.transform.localScale = Vector3.one; var an = g.GetComponent<Animator>(); var kok = g.transform;
        foreach (var n in new[] { "Jab", "Krose", "Aparkat", "Kanca", "KafaDarbe", "MideDarbe", "AparkatYe", "KancaYe" })
        {
            var c = VKorsan.Bk(n); float enIleri = -9, tI = 0, enGeri = 9, tG = 0, kafa0 = 0;
            for (float t = 0; t <= c.length + .001f; t += 1 / 60f)
            {
                c.SampleAnimation(g, t); kok.SetPositionAndRotation(new Vector3(0, 500, 0), Quaternion.identity);
                float el = Mathf.Max(kok.InverseTransformPoint(an.GetBoneTransform(HumanBodyBones.RightHand).position).z, kok.InverseTransformPoint(an.GetBoneTransform(HumanBodyBones.LeftHand).position).z);
                float kf = kok.InverseTransformPoint(an.GetBoneTransform(HumanBodyBones.Head).position).z; if (t == 0) kafa0 = kf;
                if (el > enIleri) { enIleri = el; tI = t; } if (kf < enGeri) { enGeri = kf; tG = t; }
            }
            sb.Append($"\n{n} {c.length:F2}s elMax {enIleri:F2}@{tI:F2} kafaGeri {enGeri - kafa0:F2}@{tG:F2}");
        }
        Object.DestroyImmediate(g);
        foreach (var n in new[] { "Eve_Bekle", "Eve_Yuru", "Eve_Kos" }) { var c = K(B + "Eve/" + n + ".fbx"); sb.Append($"\n{n} {c.length:F2}s hiz {c.averageSpeed.magnitude:F2} insan={c.isHumanMotion}"); }
        var ec = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Materials/IslandModels/EveController.controller");
        foreach (var st in ec.layers[0].stateMachine.states) if (st.state.motion is UnityEditor.Animations.BlendTree bt) { sb.Append($"\nagac {st.state.name} param {bt.blendParameter}: "); foreach (var ch in bt.children) sb.Append($"[{ch.motion?.name} esik {ch.threshold} zaman {ch.timeScale}] "); }
        var tpc = Object.FindAnyObjectByType<StarterAssets.ThirdPersonController>(); sb.Append($"\nTPC yuru {tpc.MoveSpeed} kos {tpc.SprintSpeed}");
        return sb.ToString();
    }
    public static string Kur2()
    {
        const string B = "Assets/Animations/"; var sb = new StringBuilder();
        var ec = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Materials/IslandModels/EveController.controller"); var e = ec.layers[0].stateMachine;
        St(e, "Aparkat", VKorsan.Bk("Aparkat")); St(e, "DarbeAlKafa", VKorsan.Bk("KancaYe"));
        foreach (var st in e.states) if (st.state.name == "Idle Walk Run Blend" && st.state.motion is UnityEditor.Animations.BlendTree bt)
        {
            var ch = bt.children; ch[0].motion = K(B + "Eve/Eve_Bekle.fbx"); ch[1].motion = K(B + "Eve/Eve_Yuru.fbx"); ch[1].threshold = 2; ch[1].timeScale = 1.5f; ch[2].motion = K(B + "Eve/Eve_Kos.fbx"); ch[2].threshold = 5.335f; ch[2].timeScale = 5.335f / 4.34f; bt.children = ch; EditorUtility.SetDirty(bt);
        }
        EditorUtility.SetDirty(ec);
        var kc = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Materials/IslandModels/Korsanlar/KorsanAnim.controller"); var k = kc.layers[0].stateMachine;
        St(k, "Kanca", VKorsan.Bk("Kanca"), .7f); St(k, "AparkatYe", VKorsan.Bk("AparkatYe"));
        // kaptanın kolları: yalnız kolları süren ikinci katman
        const string MY = "Assets/Materials/IslandModels/Korsanlar/Kollar.mask"; var mask = AssetDatabase.LoadAssetAtPath<AvatarMask>(MY); if (!mask) { mask = new AvatarMask(); AssetDatabase.CreateAsset(mask, MY); }
        for (var p = AvatarMaskBodyPart.Root; p < AvatarMaskBodyPart.LastBodyPart; p++) mask.SetHumanoidBodyPartActive(p, p == AvatarMaskBodyPart.LeftArm || p == AvatarMaskBodyPart.RightArm || p == AvatarMaskBodyPart.LeftFingers || p == AvatarMaskBodyPart.RightFingers);
        EditorUtility.SetDirty(mask);
        if (!kc.layers.Any(l => l.name == "Kollar")) kc.AddLayer("Kollar");
        var ls = kc.layers; int ki = System.Array.FindIndex(ls, l => l.name == "Kollar"); ls[ki].avatarMask = mask; ls[ki].defaultWeight = 0; kc.layers = ls;
        var ks = St(kc.layers[ki].stateMachine, "ElleriArkada", K(B + "Korsan/Kaptan_ElleriArkada.fbx")); kc.layers[ki].stateMachine.defaultState = ks; EditorUtility.SetDirty(kc);
        AssetDatabase.SaveAssets();
        var y = Object.FindAnyObjectByType<GorevYoneticisi>(); var d = y.kaptan.GetComponent<KorsanDavranis>(); d.elleriArkada = true; EditorUtility.SetDirty(d);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene()); UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        return "eve: " + string.Join(",", e.states.Select(q => q.state.name)) + "\nkorsan katmanlar: " + string.Join(",", kc.layers.Select(l => l.name + "/" + l.defaultWeight));
    }
    public static string KaptanOn()
    {
        var y = Object.FindAnyObjectByType<GorevYoneticisi>(); var k = y.kaptan; var an = k.GetComponent<Animator>(); var p = k.position; var r = k.rotation;
        an.Rebind(); an.SetLayerWeight(1, 1); an.Play("KaptanDurus", 0, .3f); an.Play("ElleriArkada", 1, 0); an.Update(0.02f); an.Update(0.5f); k.SetPositionAndRotation(p, r);
        var m = k.position + Vector3.up * 1.1f;
        VEv.Sayfa("kaptan_eller", 2, 600, 600, new[] { (m + k.forward * 3.2f + k.right * .8f + Vector3.up * .3f, m, 40f), (m - k.forward * 3f + k.right * 1.5f + Vector3.up * .3f, m, 40f) });
        an.Rebind(); return "ok";
    }
    public static string Oynat() { EditorApplication.isPlaying = true; return "oynuyor"; }
    public static string KaptanOyun()
    {
        var y = Object.FindAnyObjectByType<GorevYoneticisi>(); var k = y.kaptan; var an = k.GetComponent<Animator>(); var m = k.position + Vector3.up * 1.1f;
        var sb = $"katman {an.GetLayerWeight(1)} durum0 {an.GetCurrentAnimatorStateInfo(0).IsName("KaptanDurus")} durum1 {an.GetCurrentAnimatorStateInfo(1).IsName("ElleriArkada")} elleriArkada={k.GetComponent<KorsanDavranis>().elleriArkada}";
        VEv.Sayfa("kaptan_oyun", 2, 600, 600, new[] { (m + k.forward * 3.2f + k.right * .8f + Vector3.up * .3f, m, 40f), (m - k.forward * 3f + k.right * 1.5f + Vector3.up * .3f, m, 40f) });
        return sb;
    }
    // Eve: yeni yürüyüş klibi, adım olayları; koşu eski Starter Assets klibine döner
    public static string EveYuru()
    {
        const string Y = "Assets/Animations/Eve/Eve_Yuru.fbx"; Al(Y, true, false); var sb = new StringBuilder();
        var c = K(Y); var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Materials/IslandModels/Korsanlar/Korsan_Sarisin.prefab")); g.transform.localScale = Vector3.one; var an = g.GetComponent<Animator>();
        int n = 120; var sol = new float[n]; var sag = new float[n];
        for (int i = 0; i < n; i++) { c.SampleAnimation(g, c.length * i / n); g.transform.SetPositionAndRotation(new Vector3(0, 500, 0), Quaternion.identity); sol[i] = an.GetBoneTransform(HumanBodyBones.LeftFoot).position.y; sag[i] = an.GetBoneTransform(HumanBodyBones.RightFoot).position.y; }
        Object.DestroyImmediate(g);
        var olaylar = new System.Collections.Generic.List<float>();
        foreach (var dizi in new[] { sol, sag }) { int enAz = 0; for (int i = 1; i < n; i++) if (dizi[i] < dizi[enAz]) enAz = i; float min = dizi[enAz];
            // ayağın yere ilk değdiği an: en alt noktaya yaklaşan ilk kare (döngüde geriye doğru)
            int t = enAz; for (int k = 1; k < n / 2; k++) { int j = (enAz - k + n) % n; if (dizi[j] - min > 0.03f) break; t = j; } olaylar.Add((float)t / n); }
        var i2 = (ModelImporter)AssetImporter.GetAtPath(Y); var cl = i2.clipAnimations; foreach (var q in cl) q.events = olaylar.Select(x => new AnimationEvent { time = x, functionName = "OnFootstep" }).ToArray(); i2.clipAnimations = cl; i2.SaveAndReimport();
        c = K(Y); sb.Append($"yuru {c.length:F2}s hiz {c.averageSpeed.magnitude:F2} adimlar {string.Join(",", olaylar.Select(x => x.ToString("F2")))} olay sayisi {AnimationUtility.GetAnimationEvents(c).Length}");
        var kos = AssetDatabase.FindAssets("Run_N t:AnimationClip").Select(AssetDatabase.GUIDToAssetPath).ToArray(); sb.Append("\nrun adaylari " + string.Join(";", kos));
        var runClip = AssetDatabase.LoadAllAssetsAtPath(kos.First(p => p.Contains("Starter"))).OfType<AnimationClip>().First(x => x.name == "Run_N");
        var ec = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Materials/IslandModels/EveController.controller");
        foreach (var st in ec.layers[0].stateMachine.states) if (st.state.name == "Idle Walk Run Blend" && st.state.motion is UnityEditor.Animations.BlendTree bt)
        { var ch = bt.children; ch[1].motion = c; ch[1].threshold = 2; ch[1].timeScale = Mathf.Clamp(2f / c.averageSpeed.magnitude, 0.8f, 1.6f); ch[2].motion = runClip; ch[2].threshold = 6; ch[2].timeScale = 1; bt.children = ch; EditorUtility.SetDirty(bt); sb.Append($"\nyuru zaman {ch[1].timeScale:F2}, kos {runClip.name} olay {AnimationUtility.GetAnimationEvents(runClip).Length}"); }
        EditorUtility.SetDirty(ec); AssetDatabase.SaveAssets(); return sb.ToString();
    }
    public static string Ayak()
    {
        var c = K("Assets/Animations/Eve/Eve_Yuru.fbx"); var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Materials/IslandModels/Korsanlar/Korsan_Sarisin.prefab")); g.transform.localScale = Vector3.one; var an = g.GetComponent<Animator>(); var sb = new StringBuilder();
        for (int i = 0; i < 40; i++) { c.SampleAnimation(g, c.length * i / 40); g.transform.SetPositionAndRotation(new Vector3(0, 500, 0), Quaternion.identity); var l = an.GetBoneTransform(HumanBodyBones.LeftFoot); var r = an.GetBoneTransform(HumanBodyBones.RightFoot); sb.Append($"\n{i / 40f:F3} sol {l.position.y - 500:F3}/{l.position.z:F2} sag {r.position.y - 500:F3}/{r.position.z:F2}"); }
        Object.DestroyImmediate(g); return sb.ToString();
    }
    public static string EveYuru2()
    {
        const string Y = "Assets/Animations/Eve/Eve_Yuru.fbx"; var i2 = (ModelImporter)AssetImporter.GetAtPath(Y); var cl = i2.clipAnimations; foreach (var q in cl) q.events = new[] { new AnimationEvent { time = .21f, functionName = "OnFootstep" }, new AnimationEvent { time = .69f, functionName = "OnFootstep" } }; i2.clipAnimations = cl; i2.SaveAndReimport();
        var c = K(Y); const float yuru = 1.6f;
        var ec = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Materials/IslandModels/EveController.controller");
        foreach (var st in ec.layers[0].stateMachine.states) if (st.state.name == "Idle Walk Run Blend" && st.state.motion is UnityEditor.Animations.BlendTree bt) { var ch = bt.children; ch[1].motion = c; ch[1].threshold = yuru; ch[1].timeScale = yuru / c.averageSpeed.magnitude; bt.children = ch; EditorUtility.SetDirty(bt); }
        EditorUtility.SetDirty(ec); AssetDatabase.SaveAssets();
        var sb = new StringBuilder(); var tpc = Object.FindAnyObjectByType<StarterAssets.ThirdPersonController>(); sb.Append($"ada yuru {tpc.MoveSpeed}->{yuru}"); tpc.MoveSpeed = yuru; EditorUtility.SetDirty(tpc);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene()); UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        var lim = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Liman.unity", UnityEditor.SceneManagement.OpenSceneMode.Additive);
        foreach (var root in lim.GetRootGameObjects()) foreach (var t in root.GetComponentsInChildren<StarterAssets.ThirdPersonController>(true)) { sb.Append($" liman {t.MoveSpeed}->{yuru} ctrl={t.GetComponent<Animator>()?.runtimeAnimatorController?.name}"); t.MoveSpeed = yuru; EditorUtility.SetDirty(t); }
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(lim); UnityEditor.SceneManagement.EditorSceneManager.CloseScene(lim, true);
        return sb + $" | olaylar {AnimationUtility.GetAnimationEvents(c).Length} zaman {yuru / c.averageSpeed.magnitude:F2}";
    }
    public static string LimanHiz()
    {
        var lim = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Liman.unity", UnityEditor.SceneManagement.OpenSceneMode.Additive); var sb = new StringBuilder();
        foreach (var root in lim.GetRootGameObjects()) foreach (var t in root.GetComponentsInChildren<StarterAssets.ThirdPersonController>(true)) { t.MoveSpeed = 2; EditorUtility.SetDirty(t); sb.Append("liman yuru 2"); }
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(lim); UnityEditor.SceneManagement.EditorSceneManager.CloseScene(lim, true); return sb.ToString();
    }
    public static string Simgeler()
    {
        var y = Object.FindAnyObjectByType<GorevYoneticisi>(); var kv = y.kavga; var sb = new StringBuilder();
        foreach (var (b, ad, cap, boy) in new[] { (kv.vurButonu, "Simge_Vur", 250f, 40f), (kv.savusButonu, "Simge_Savus", 190f, 30f) })
        {
            var yol = "Assets/UI/Resimler/" + ad + ".png"; var im = (TextureImporter)AssetImporter.GetAtPath(yol); im.textureType = TextureImporterType.Sprite; im.alphaIsTransparency = true; im.mipmapEnabled = false; im.SaveAndReimport();
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(yol);
            var eski = b.transform.Find("Simge"); if (eski) Object.DestroyImmediate(eski.gameObject);
            var g = new GameObject("Simge", typeof(RectTransform), typeof(UnityEngine.UI.Image)); var rt = (RectTransform)g.transform; rt.SetParent(b.transform, false);
            rt.SetSiblingIndex(b.transform.Find("Yazi").GetSiblingIndex());
            rt.anchorMin = rt.anchorMax = new Vector2(.5f, .5f); rt.sizeDelta = Vector2.one * cap * .44f; rt.anchoredPosition = new Vector2(0, cap * .12f);
            var img = g.GetComponent<UnityEngine.UI.Image>(); img.sprite = sp; img.preserveAspect = true; img.raycastTarget = false;
            var yz = (RectTransform)b.transform.Find("Yazi"); yz.offsetMin = new Vector2(0, 0); yz.offsetMax = new Vector2(0, -cap * .52f); var t = yz.GetComponent<TMPro.TMP_Text>(); t.fontSize = boy; t.alignment = TMPro.TextAlignmentOptions.Center; yz.anchorMin = new Vector2(0, 0); yz.anchorMax = new Vector2(1, 1); yz.offsetMin = new Vector2(0, cap * .08f); yz.offsetMax = new Vector2(0, -cap * .62f);
            EditorUtility.SetDirty(b.gameObject); sb.Append(ad + " ");
        }
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene()); UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        return sb.ToString();
    }
    // Sarhoşa adım sesi: Eve'nin ayak sesleri
    public static string SarhosAdim()
    {
        var tpc = Object.FindAnyObjectByType<StarterAssets.ThirdPersonController>(); var d = Object.FindObjectsByType<KorsanDavranis>(FindObjectsSortMode.None).First(x => x.mod == KorsanDavranis.Mod.Sarhos);
        d.adimSesleri = tpc.FootstepAudioClips; d.adimDuzeyi = .8f; EditorUtility.SetDirty(d);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene()); UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        return $"{d.name} adim {d.adimSesleri.Length} klip, eve ses duzeyi {tpc.FootstepAudioVolume}";
    }
    public static string KemikCarpanlari()
    {
        var sb = new StringBuilder(); const string KD = "Assets/Materials/IslandModels/Korsanlar/";
        foreach (var yol in System.IO.Directory.GetFiles(KD, "*.prefab").Select(x => x.Replace('\\', '/')))
        {
            var kok = PrefabUtility.LoadPrefabContents(yol); int n = 0;
            foreach (var c in kok.GetComponentsInChildren<Collider>(true)) if (c.transform != kok.transform) { Object.DestroyImmediate(c); n++; }
            foreach (var r in kok.GetComponentsInChildren<Rigidbody>(true)) Object.DestroyImmediate(r);
            foreach (var j in kok.GetComponentsInChildren<CharacterJoint>(true)) Object.DestroyImmediate(j);
            PrefabUtility.SaveAsPrefabAsset(kok, yol); PrefabUtility.UnloadPrefabContents(kok); sb.Append($"\n{System.IO.Path.GetFileName(yol)}: {n} kemik carpanı silindi");
        }
        // sahnedeki örneklerde kalan (prefab dışı) kemik çarpıştırıcıları
        int s2 = 0; foreach (var d in Object.FindObjectsByType<KorsanDavranis>(FindObjectsSortMode.None)) foreach (var c in d.GetComponentsInChildren<Collider>(true)) if (c.transform != d.transform) { Object.DestroyImmediate(c); s2++; }
        var kv = Object.FindAnyObjectByType<GorevYoneticisi>().kavga; var vi = kv.vurButonu.transform.Find("Simge").GetComponent<UnityEngine.UI.Image>(); vi.color = new Color(.11f, .14f, .2f); EditorUtility.SetDirty(vi);
        var vr = (RectTransform)vi.transform; vr.sizeDelta = Vector2.one * 250 * .4f;
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene()); UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        return sb + $"\nsahnede ayrıca {s2}";
    }
    public static string EveYuruResim()
    {
        var e = GameObject.Find("PlayerArmature"); var g = Object.Instantiate(e); foreach (var mb in g.GetComponentsInChildren<MonoBehaviour>()) mb.enabled = false; g.transform.localScale = e.transform.lossyScale;
        var c = K("Assets/Animations/Eve/Eve_Yuru.fbx"); var L = new System.Collections.Generic.List<(Vector3, Vector3, float)>(); var o = new Vector3(0, 500, 0);
        var zemin = GameObject.CreatePrimitive(PrimitiveType.Plane); zemin.transform.position = o; var isik = new GameObject("i").AddComponent<Light>(); isik.type = LightType.Directional; isik.intensity = 1.5f; isik.transform.rotation = Quaternion.Euler(35, 30, 0);
        var kopyalar = new System.Collections.Generic.List<GameObject> { g };
        for (int i = 0; i < 4; i++) { var k = i == 0 ? g : Object.Instantiate(g); if (i > 0) kopyalar.Add(k); c.SampleAnimation(k, c.length * i / 4f); k.transform.SetPositionAndRotation(o + Vector3.right * i * 1.2f, Quaternion.Euler(0, 90, 0)); }
        var m = o + Vector3.right * 1.8f + Vector3.up * 1f; VEv.Sayfa("eve_yuru", 1, 1200, 500, new[] { (m - Vector3.forward * 5.5f, m, 40f) });
        foreach (var k in kopyalar) Object.DestroyImmediate(k); Object.DestroyImmediate(zemin); Object.DestroyImmediate(isik.gameObject); return "ok";
    }
    public static string Kapsuller()
    {
        var sb = new StringBuilder();
        foreach (var d in Object.FindObjectsByType<KorsanDavranis>(FindObjectsSortMode.None)) { if (d.GetComponent<Collider>()) { sb.Append($"\n{d.name} var"); continue; } var c = d.gameObject.AddComponent<CapsuleCollider>(); c.center = new Vector3(0, .9f, 0); c.height = 1.8f; c.radius = .28f; EditorUtility.SetDirty(d.gameObject); sb.Append($"\n{d.name} eklendi"); }
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene()); UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes(); return sb.ToString();
    }
    public static string EskiYuru()
    {
        var sb = new StringBuilder(); var walk = AssetDatabase.LoadAllAssetsAtPath("Assets/Starter Assets/Runtime/ThirdPersonController/Character/Animations/Locomotion--Walk_N.anim.fbx").OfType<AnimationClip>().First(x => x.name == "Walk_N");
        var ec = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Materials/IslandModels/EveController.controller");
        foreach (var st in ec.layers[0].stateMachine.states) if (st.state.name == "Idle Walk Run Blend" && st.state.motion is UnityEditor.Animations.BlendTree bt) { var ch = bt.children; ch[1].motion = walk; ch[1].threshold = 2; ch[1].timeScale = 1; bt.children = ch; EditorUtility.SetDirty(bt); sb.Append($"yuru {walk.name} olay {AnimationUtility.GetAnimationEvents(walk).Length}; agac: " + string.Join(",", ch.Select(c => c.motion.name))); }
        EditorUtility.SetDirty(ec); AssetDatabase.SaveAssets();
        var tpc = Object.FindAnyObjectByType<StarterAssets.ThirdPersonController>(); tpc.MoveSpeed = 2; EditorUtility.SetDirty(tpc);
        var y = Object.FindAnyObjectByType<GorevYoneticisi>(); sb.Append($"\nada gorev sesi {y.gorevDuzeyi}->0.1"); y.gorevDuzeyi = .1f; EditorUtility.SetDirty(y);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene()); UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        var lim = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Liman.unity", UnityEditor.SceneManagement.OpenSceneMode.Additive);
        foreach (var root in lim.GetRootGameObjects()) foreach (var l in root.GetComponentsInChildren<LimanYoneticisi>(true)) { sb.Append($" liman {l.gorevDuzeyi}->0.1"); l.gorevDuzeyi = .1f; EditorUtility.SetDirty(l); }
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(lim); UnityEditor.SceneManagement.EditorSceneManager.CloseScene(lim, true); return sb.ToString();
    }
    public static string AdayGoster()
    {
        var yollar = System.IO.Directory.GetFiles("Assets/Animations/Aday", "*.fbx").Select(x => x.Replace('\\', '/')).OrderBy(x => x).ToArray(); var sb = new StringBuilder();
        foreach (var y in yollar) Al(y, false, true);
        var eve = GameObject.Find("PlayerArmature"); var korsan = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Materials/IslandModels/Korsanlar/Korsan_Sarisin.prefab");
        var zemin = GameObject.CreatePrimitive(PrimitiveType.Plane); zemin.transform.position = new Vector3(0, 500, 0); zemin.transform.localScale = Vector3.one * 40; var isik = new GameObject("i").AddComponent<Light>(); isik.type = LightType.Directional; isik.intensity = 2.2f; isik.transform.rotation = Quaternion.Euler(35, 25, 0);
        var sil = new System.Collections.Generic.List<GameObject> { zemin, isik.gameObject }; var L = new System.Collections.Generic.List<(Vector3, Vector3, float)>(); int satir = 0;
        foreach (var y in yollar)
        {
            var c = K(y); bool kadin = System.IO.Path.GetFileName(y).StartsWith("A"); sb.Append($"\n{System.IO.Path.GetFileNameWithoutExtension(y)} {c.length:F2}s");
            var o = new Vector3(satir * 40, 500, 0);
            for (int i = 0; i < 6; i++)
            {
                GameObject g; if (kadin) { g = Object.Instantiate(eve); foreach (var mb in g.GetComponentsInChildren<MonoBehaviour>()) mb.enabled = false; g.transform.localScale = eve.transform.lossyScale; } else g = (GameObject)PrefabUtility.InstantiatePrefab(korsan);
                c.SampleAnimation(g, c.length * i / 5f); g.transform.SetPositionAndRotation(o + Vector3.right * i * 1.05f, Quaternion.Euler(0, 120, 0)); sil.Add(g);
            }
            var m = o + Vector3.right * 2.62f + Vector3.up * 1f; L.Add((m - Vector3.forward * 6.2f + Vector3.up * .3f, m, 30f)); var zz = GameObject.CreatePrimitive(PrimitiveType.Plane); zz.transform.position = o; zz.transform.localScale = Vector3.one * 3; sil.Add(zz); satir++;
        }
        VEv.Sayfa("aday_serit", 1, 1400, 420, L.ToArray());
        foreach (var g in sil) Object.DestroyImmediate(g); return sb.ToString();
    }
    public static string Kullanilmayan()
    {
        var sahneler = EditorBuildSettings.scenes.Where(x => x.enabled).Select(x => x.path).ToList();
        var kok = new System.Collections.Generic.List<string>(sahneler);
        foreach (var rp in new Object[] { UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline }.Concat(Enumerable.Range(0, QualitySettings.count).Select(i => (Object)QualitySettings.GetRenderPipelineAssetAt(i)))) if (rp) kok.Add(AssetDatabase.GetAssetPath(rp));
        var kullanilan = new System.Collections.Generic.HashSet<string>(AssetDatabase.GetDependencies(kok.ToArray(), true));
        bool Koru(string p) => p.Contains("/Editor/") || p.Contains("/Resources/") || p.StartsWith("Assets/TextMesh Pro") || p.StartsWith("Assets/Settings") || p.EndsWith(".cs") || p.EndsWith(".asmdef") || p.EndsWith(".inputactions") || p.StartsWith("Assets/Plugins") || p.Contains("InputSystem") || p.StartsWith("Assets/StreamingAssets") || p.StartsWith("Assets/Animations/Aday");
        var hepsi = AssetDatabase.GetAllAssetPaths().Where(p => p.StartsWith("Assets/") && !AssetDatabase.IsValidFolder(p)).ToArray();
        var bos = hepsi.Where(p => !kullanilan.Contains(p) && !Koru(p)).ToList();
        long Boy(string p) { try { return new System.IO.FileInfo(p).Length; } catch { return 0; } }
        var sb = new StringBuilder($"sahneler: {string.Join(", ", sahneler)}\ntoplam {hepsi.Length} dosya, kullanilan {kullanilan.Count}, kullanilmayan {bos.Count} ({bos.Sum(Boy) / 1048576f:F0} MB)\n");
        foreach (var g in bos.GroupBy(p => string.Join("/", p.Split('/').Take(p.StartsWith("Assets/Materials/") || p.StartsWith("Assets/Animations/") ? 4 : 3))).OrderByDescending(g => g.Sum(Boy)))
            sb.Append($"\n{g.Sum(Boy) / 1048576f,7:F1} MB  {g.Count(),4}  {g.Key}");
        System.IO.File.WriteAllLines("D:/AkinOs/scratch/kopru/kullanilmayan.txt", bos);
        return sb.ToString();
    }
    public static string Cope()
    {
        var liste = System.IO.File.ReadAllLines("D:/AkinOs/scratch/kopru/kullanilmayan.txt").Where(p => p.Length > 0 && System.IO.File.Exists(p)).ToArray();
        var kalan = new System.Collections.Generic.List<string>(); bool ok = AssetDatabase.MoveAssetsToTrash(liste, kalan);
        // boş kalan klasörler
        int bosKlasor = 0; foreach (var d in System.IO.Directory.GetDirectories("Assets", "*", System.IO.SearchOption.AllDirectories).OrderByDescending(x => x.Length)) if (!System.IO.Directory.EnumerateFileSystemEntries(d).Any(f => !f.EndsWith(".meta"))) { var yol = d.Replace('\\', '/'); if (AssetDatabase.IsValidFolder(yol) && AssetDatabase.MoveAssetToTrash(yol)) bosKlasor++; }
        AssetDatabase.Refresh(); return $"tasinan {liste.Length - kalan.Count}/{liste.Length}, basarisiz {kalan.Count}: {string.Join(";", kalan.Take(5))}; bos klasor {bosKlasor}";
    }
    public static string CamTasarim()
    {
        var sb = new StringBuilder(); Al("Assets/Animations/Boks/Boks_Blok.fbx", false, true); var blok = VKorsan.Bk("Blok");
        var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Materials/IslandModels/Korsanlar/Korsan_Sarisin.prefab")); var an = g.GetComponent<Animator>(); float enYuksek = -9, tY = 0;
        for (float t = 0; t <= blok.length; t += 1 / 30f) { blok.SampleAnimation(g, t); g.transform.SetPositionAndRotation(new Vector3(0, 500, 0), Quaternion.identity); float h = Mathf.Min(an.GetBoneTransform(HumanBodyBones.LeftHand).position.y, an.GetBoneTransform(HumanBodyBones.RightHand).position.y) - 500; if (h > enYuksek) { enYuksek = h; tY = t; } if (Mathf.Abs(t * 30 % 6) < .01f) sb.Append($"[{t:F1} {h:F2}]"); }
        Object.DestroyImmediate(g); sb.Append($"\nblok {blok.length:F2}s eller en yukarida {enYuksek:F2}@{tY:F2}");
        var ec = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Materials/IslandModels/EveController.controller"); var st = St(ec.layers[0].stateMachine, "Savus", blok); st.cycleOffset = 0; EditorUtility.SetDirty(ec);
        var kc = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Materials/IslandModels/Korsanlar/KorsanAnim.controller"); St(kc.layers[0].stateMachine, "Kanca", VKorsan.Bk("Kanca"), .55f); EditorUtility.SetDirty(kc); AssetDatabase.SaveAssets();
        var kv = Object.FindAnyObjectByType<GorevYoneticisi>().kavga;
        foreach (var (b, ad, yazi, zemin, kenar) in new[] { (kv.vurButonu, "Simge_Vur", "VUR", new Color(.96f, .65f, .14f, .26f), new Color(1, 1, 1, .8f)), (kv.savusButonu, "Simge_Blok", "BLOK", new Color(1, 1, 1, .12f), new Color(1, 1, 1, .6f)) })
        {
            var yol = "Assets/UI/Resimler/" + ad + ".png"; var im = (TextureImporter)AssetImporter.GetAtPath(yol); im.textureType = TextureImporterType.Sprite; im.alphaIsTransparency = true; im.mipmapEnabled = false; im.SaveAndReimport();
            b.transform.Find("Zemin").GetComponent<UnityEngine.UI.Image>().color = zemin; b.transform.Find("Kenar").GetComponent<UnityEngine.UI.Image>().color = kenar;
            var si = b.transform.Find("Simge").GetComponent<UnityEngine.UI.Image>(); si.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(yol); si.color = Color.white;
            var t = b.transform.Find("Yazi").GetComponent<TMPro.TMP_Text>(); t.text = yazi; t.color = Color.white;
            foreach (var c in b.GetComponentsInChildren<Component>(true)) EditorUtility.SetDirty(c);
        }
        var eski = AssetDatabase.LoadAssetAtPath<Object>("Assets/UI/Resimler/Simge_Savus.png"); if (eski) AssetDatabase.MoveAssetToTrash("Assets/UI/Resimler/Simge_Savus.png");
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene()); UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        return sb.ToString();
    }
    public static string SimgeDuzelt()
    {
        if (!System.IO.File.Exists("Assets/UI/Resimler/Simge_Yumruk.png")) { AssetDatabase.MoveAsset("Assets/UI/Resimler/Simge_Vur.png", "Assets/UI/Resimler/Simge_Yumruk.png"); }
        var kv = Object.FindAnyObjectByType<GorevYoneticisi>().kavga; var sb = new StringBuilder();
        foreach (var (b, yol, cap) in new[] { (kv.vurButonu, "Assets/UI/Resimler/Simge_Yumruk.png", 250f), (kv.savusButonu, "Assets/UI/Resimler/Simge_Blok.png", 190f) })
        {
            var im = (TextureImporter)AssetImporter.GetAtPath(yol); var ts = new TextureImporterSettings(); im.ReadTextureSettings(ts); ts.spriteMeshType = SpriteMeshType.FullRect; ts.spriteMode = (int)SpriteImportMode.Single; im.SetTextureSettings(ts); im.textureType = TextureImporterType.Sprite; im.spriteImportMode = SpriteImportMode.Single; im.SaveAndReimport();
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(yol); var si = b.transform.Find("Simge").GetComponent<UnityEngine.UI.Image>(); si.sprite = sp; ((RectTransform)si.transform).sizeDelta = Vector2.one * cap * .5f; ((RectTransform)si.transform).anchoredPosition = new Vector2(0, cap * .12f); EditorUtility.SetDirty(si);
            sb.Append($"{System.IO.Path.GetFileName(yol)} rect {sp.rect} doku {sp.texture.width}; ");
        }
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene()); UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes(); return sb.ToString();
    }
    public static string Olc2()
    {
        var sb = new StringBuilder();
        foreach (var n in new[] { "EveDurus", "KorsanDurus" }) Al(VKorsan.BD + "Boks_" + n + ".fbx", true, true);
        foreach (var n in new[] { "EveKombo", "EveKanca", "EveAparkat", "KafaAtma", "UzunKanca", "BuyukAparkatYe" }) Al(VKorsan.BD + "Boks_" + n + ".fbx", false, true);
        var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Materials/IslandModels/Korsanlar/Korsan_Sarisin.prefab")); g.transform.localScale = Vector3.one; var an = g.GetComponent<Animator>(); var kok = g.transform;
        foreach (var n in new[] { "EveKombo", "EveKanca", "EveAparkat", "KafaAtma", "UzunKanca", "BuyukAparkatYe", "EveDurus", "KorsanDurus" })
        {
            var c = VKorsan.Bk(n); float elMax = -9, tE = 0, kafaMax = -9, tK = 0, kafaMin = 9, tKm = 0, kafa0 = 0; var sat = new StringBuilder();
            for (float t = 0; t <= c.length + .001f; t += 1 / 60f)
            {
                c.SampleAnimation(g, t); kok.SetPositionAndRotation(new Vector3(0, 500, 0), Quaternion.identity);
                float el = Mathf.Max(kok.InverseTransformPoint(an.GetBoneTransform(HumanBodyBones.RightHand).position).z, kok.InverseTransformPoint(an.GetBoneTransform(HumanBodyBones.LeftHand).position).z);
                float kf = kok.InverseTransformPoint(an.GetBoneTransform(HumanBodyBones.Head).position).z; if (t == 0) kafa0 = kf;
                if (el > elMax) { elMax = el; tE = t; } if (kf > kafaMax) { kafaMax = kf; tK = t; } if (kf < kafaMin) { kafaMin = kf; tKm = t; }
                if (Mathf.Abs(t * 60 % 12) < .01f) sat.Append($"[{t:F1} el{el:F2} k{kf - kafa0:F2}]");
            }
            sb.Append($"\n{n} {c.length:F2}s elMax {elMax:F2}@{tE:F2} kafaIleri {kafaMax - kafa0:F2}@{tK:F2} kafaGeri {kafaMin - kafa0:F2}@{tKm:F2}\n   {sat}");
        }
        Object.DestroyImmediate(g); return sb.ToString();
    }
    public static string DovusBagla()
    {
        var ec = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Materials/IslandModels/EveController.controller"); var e = ec.layers[0].stateMachine;
        St(e, "DovusDurus", VKorsan.Bk("EveDurus")); St(e, "Yumruk", VKorsan.Bk("EveKombo")); St(e, "Kanca", VKorsan.Bk("EveKanca")); St(e, "Aparkat", VKorsan.Bk("EveAparkat")); EditorUtility.SetDirty(ec);
        var kc = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Materials/IslandModels/Korsanlar/KorsanAnim.controller"); var k = kc.layers[0].stateMachine;
        St(k, "DovusDurus", VKorsan.Bk("KorsanDurus")); St(k, "Kanca", VKorsan.Bk("UzunKanca")); St(k, "KafaAtma", VKorsan.Bk("KafaAtma")); St(k, "DarbeAlYan", VKorsan.Bk("KancaYe")); St(k, "BuyukAparkatYe", VKorsan.Bk("BuyukAparkatYe")); EditorUtility.SetDirty(kc);
        AssetDatabase.SaveAssets();
        return "eve: " + string.Join(",", e.states.Select(q => q.state.name + "=" + q.state.motion?.name)) + "\nkorsan: " + string.Join(",", k.states.Select(q => q.state.name + "=" + q.state.motion?.name));
    }
    public static string UyanisBak()
    {
        var lim = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Liman.unity", UnityEditor.SceneManagement.OpenSceneMode.Additive); var sb = new StringBuilder();
        foreach (var root in lim.GetRootGameObjects()) foreach (var u in root.GetComponentsInChildren<Uyanis>(true))
        { sb.Append($"uyanis {u.name} kamera {u.kamera.name}"); foreach (var d in u.duraklar) sb.Append($"\n durak {d.yer.name} {d.yer.position:F2} rot {d.yer.eulerAngles:F0} sure {d.sure} bekle {d.bekleme}"); }
        foreach (var root in lim.GetRootGameObjects()) foreach (var l in root.GetComponentsInChildren<LimanYoneticisi>(true)) sb.Append($"\nduduk {l.gemiDudugu?.name} {l.gemiDudugu?.length:F1}s duzey {l.dudukDuzeyi}");
        UnityEditor.SceneManagement.EditorSceneManager.CloseScene(lim, true); return sb.ToString();
    }
    const string Bayrak = "D:/AkinOs/scratch/kopru/kare_bayrak.txt";
    public static string LimanAc()
    {
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes(); UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Liman.unity"); System.IO.File.WriteAllText(Bayrak, "1"); EditorApplication.isPlaying = true; return "liman oynuyor";
    }
    [InitializeOnLoadMethod] static void KareKur()
    {
        EditorApplication.playModeStateChanged += d => { if (d == PlayModeStateChange.EnteredPlayMode && System.IO.File.Exists(Bayrak)) { System.IO.File.Delete(Bayrak); kBas = -1; kSira = 0; EditorApplication.update -= KareTik; EditorApplication.update += KareTik; } };
    }
    static float kBas; static int kSira, kSonKare; static readonly float[] kZaman = { 2.2f, 7f, 12f, 18f, 24f };
    public static string Kareler()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Liman"); kBas = -1; kSira = 0;
        EditorApplication.update -= KareTik; EditorApplication.update += KareTik; return "kayit basladi";
    }
    static void KareTik()
    {
        if (!EditorApplication.isPlaying) { EditorApplication.update -= KareTik; return; }
        if (kBas < 0) kBas = Time.realtimeSinceStartup - Time.timeSinceLevelLoad;
        float t = Time.timeSinceLevelLoad; if (Time.frameCount == kSonKare) return; kSonKare = Time.frameCount;
        if (kSira < kZaman.Length && t >= kZaman[kSira]) { ScreenCapture.CaptureScreenshot($"D:/AkinOs/scratch/kopru/U_{kSira:00}.png"); System.IO.File.AppendAllText("D:/AkinOs/scratch/kopru/U_log.txt", $"{kSira} {t:F2} {Object.FindAnyObjectByType<Uyanis>()?.kamera.transform.eulerAngles:F0} ana {Camera.main.transform.eulerAngles:F0}\n"); kSira++; }
        if (kSira >= kZaman.Length) EditorApplication.update -= KareTik;
    }
    public static string AdaDon() { EditorApplication.isPlaying = false; EditorApplication.delayCall += () => UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Islands.unity"); return "ada"; }
    public static string Durum() => $"oynuyor={EditorApplication.isPlaying} sahne={UnityEngine.SceneManagement.SceneManager.GetActiveScene().name} sira={kSira} bas={kBas} t={Time.timeSinceLevelLoad:F1} uyanis={(Object.FindAnyObjectByType<Uyanis>() != null)}";
    static Sprite Spr(string ad) { var yol = "Assets/UI/Resimler/" + ad + ".png"; var im = (TextureImporter)AssetImporter.GetAtPath(yol); if (im.textureType != TextureImporterType.Sprite) { im.textureType = TextureImporterType.Sprite; im.alphaIsTransparency = true; im.mipmapEnabled = false; im.SaveAndReimport(); } return AssetDatabase.LoadAssetAtPath<Sprite>(yol); }
    static RectTransform UI(string ad, Transform ust, Vector2 anc, Vector2 piv, Vector2 pos, Vector2 boy) { var g = new GameObject(ad, typeof(RectTransform)); var r = (RectTransform)g.transform; r.SetParent(ust, false); r.anchorMin = r.anchorMax = anc; r.pivot = piv; r.anchoredPosition = pos; r.sizeDelta = boy; g.layer = LayerMask.NameToLayer("UI"); return r; }
    public static string LimanKur()
    {
        var lim = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Liman.unity", UnityEditor.SceneManagement.OpenSceneMode.Additive); var sb = new StringBuilder();
        LimanYoneticisi l = null; foreach (var r0 in lim.GetRootGameObjects()) { var x = r0.GetComponentInChildren<LimanYoneticisi>(true); if (x) l = x; }
        // uyanış: esneme sesi
        var esn = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sesler/Esneme_Kisa.wav"); l.uyanis.ses = l.ses; l.uyanis.esnemeSesi = esn; EditorUtility.SetDirty(l.uyanis); sb.Append($"esneme {esn?.length:F1}s");
        // kapılar
        var metal = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sesler/MetalDoor.wav");
        foreach (var r0 in lim.GetRootGameObjects()) foreach (var k in r0.GetComponentsInChildren<Kapi>(true))
        {
            bool oda = k == l.kapi; var a = k.ses; if (!a) { a = k.gameObject.AddComponent<AudioSource>(); k.ses = a; EditorUtility.SetDirty(k); }
            a.clip = metal; a.playOnAwake = false; a.loop = false; a.spatialBlend = 1; a.rolloffMode = AudioRolloffMode.Linear; a.minDistance = 1.5f; a.maxDistance = 16; a.dopplerLevel = 0; a.pitch = oda ? .8f : 1f; a.volume = oda ? .45f : .75f; EditorUtility.SetDirty(a);
            sb.Append($"\nkapi {k.name} <{k.transform.parent?.name}> oda={oda}");
        }
        // mini harita
        var saat = Object.FindObjectsByType<OyunSaati>(FindObjectsInactive.Include, FindObjectsSortMode.None).First(o => o.gameObject.scene == lim);
        var saatRt = (RectTransform)saat.transform; var canvas = saatRt.GetComponentInParent<Canvas>().rootCanvas.transform; sb.Append($"\nsaat {saat.name} anc {saatRt.anchorMin} pos {saatRt.anchoredPosition} boy {saatRt.sizeDelta} ust {saatRt.parent.name}");
        var eski = canvas.Find("MiniHarita"); if (eski) Object.DestroyImmediate(eski.gameObject);
        const float B = 300; var kok = UI("MiniHarita", canvas, Vector2.one, Vector2.one, new Vector2(-28, -28), new Vector2(B, B)); kok.SetSiblingIndex(saatRt.GetSiblingIndex());
        var zemin = UI("Zemin", kok, new Vector2(.5f, .5f), new Vector2(.5f, .5f), Vector2.zero, new Vector2(B, B)); var zi = zemin.gameObject.AddComponent<Image>(); zi.sprite = Spr("Daire"); zi.color = new Color(.07f, .1f, .14f, .9f);
        var maske = UI("Maske", kok, new Vector2(.5f, .5f), new Vector2(.5f, .5f), Vector2.zero, new Vector2(B - 16, B - 16)); var mi = maske.gameObject.AddComponent<Image>(); mi.sprite = Spr("Daire"); maske.gameObject.AddComponent<Mask>().showMaskGraphic = false;
        var ri = UI("Goruntu", maske, new Vector2(.5f, .5f), new Vector2(.5f, .5f), Vector2.zero, new Vector2(B - 16, B - 16)).gameObject.AddComponent<RawImage>(); ri.raycastTarget = false;
        var hk = UI("HedefNoktasi", maske, new Vector2(.5f, .5f), new Vector2(.5f, .5f), Vector2.zero, new Vector2(26, 26)); var hi = hk.gameObject.AddComponent<Image>(); hi.sprite = Spr("Daire"); hi.color = new Color(.96f, .65f, .14f); var hc = UI("Ic", hk, new Vector2(.5f, .5f), new Vector2(.5f, .5f), Vector2.zero, new Vector2(12, 12)).gameObject.AddComponent<Image>(); hc.sprite = Spr("Daire"); hc.color = Color.white;
        var cer = UI("Cerceve", kok, new Vector2(.5f, .5f), new Vector2(.5f, .5f), Vector2.zero, new Vector2(B, B)).gameObject.AddComponent<Image>(); cer.sprite = Spr("Halka"); cer.color = new Color(1, 1, 1, .85f); cer.raycastTarget = false;
        var ok = UI("Ok", kok, new Vector2(.5f, .5f), new Vector2(.5f, .5f), Vector2.zero, new Vector2(40, 40)); var oi = ok.gameObject.AddComponent<Image>(); oi.sprite = Spr("MiniOk"); oi.raycastTarget = false;
        var kz = UI("Kuzey", kok, new Vector2(.5f, .5f), new Vector2(.5f, .5f), Vector2.zero, new Vector2(38, 38)); var kzi = kz.gameObject.AddComponent<Image>(); kzi.sprite = Spr("Daire"); kzi.color = new Color(.07f, .1f, .14f, .95f);
        var kt = UI("Yazi", kz, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero); kt.anchorMin = Vector2.zero; kt.anchorMax = Vector2.one; kt.offsetMin = kt.offsetMax = Vector2.zero; var tm = kt.gameObject.AddComponent<TMPro.TextMeshProUGUI>(); tm.text = "K"; tm.fontSize = 22; tm.fontStyle = TMPro.FontStyles.Bold; tm.alignment = TMPro.TextAlignmentOptions.Center; tm.color = Color.white; tm.font = saat.yazi.font; tm.raycastTarget = false;
        foreach (var g in kok.GetComponentsInChildren<Graphic>()) g.raycastTarget = false;
        var mh = kok.gameObject.AddComponent<MiniHarita>(); mh.harita = ri; mh.ok = ok; mh.hedefNoktasi = hk; mh.kuzey = kz; mh.icMekan = Object.FindObjectsByType<IcMekanKamerasi>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(o => o.gameObject.scene == lim);
        // saat haritanın altına
        saatRt.anchorMin = saatRt.anchorMax = Vector2.one; saatRt.pivot = new Vector2(.5f, 1); saatRt.anchoredPosition = new Vector2(-28 - B / 2, -28 - B - 12);
        sb.Append($" -> yeni pos {saatRt.anchoredPosition} icMekan={(mh.icMekan != null)}");
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(lim); UnityEditor.SceneManagement.EditorSceneManager.SaveScene(lim); UnityEditor.SceneManagement.EditorSceneManager.CloseScene(lim, true);
        return sb.ToString();
    }
    public static string KapiCift()
    {
        var lim = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Liman.unity", UnityEditor.SceneManagement.OpenSceneMode.Additive); var sb = new StringBuilder();
        foreach (var r0 in lim.GetRootGameObjects()) foreach (var k in r0.GetComponentsInChildren<Kapi>(true)) if (k.name == "MenteseSol" || k.name == "Left_back_door" || k.name == "Top_back_door") { if (k.ses) { Object.DestroyImmediate(k.ses); } k.ses = null; EditorUtility.SetDirty(k); sb.Append(k.transform.parent.name + "/" + k.name + " sessiz; "); }
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(lim); UnityEditor.SceneManagement.EditorSceneManager.SaveScene(lim); UnityEditor.SceneManagement.EditorSceneManager.CloseScene(lim, true); return sb.ToString();
    }
    public static string CekicBak()
    {
        var lim = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Liman.unity", UnityEditor.SceneManagement.OpenSceneMode.Additive); var sb = new StringBuilder();
        GameObject c = null; foreach (var r0 in lim.GetRootGameObjects()) foreach (var t in r0.GetComponentsInChildren<Transform>(true)) if (t.name == "Isci_Cekicci") c = t.gameObject;
        var an = c.GetComponentInChildren<Animator>(); sb.Append($"animator {an?.name} ctrl {an?.runtimeAnimatorController?.name} insan {an?.isHuman}");
        foreach (var cl in an.runtimeAnimatorController.animationClips) sb.Append($"\nklip {cl.name} {cl.length:F2}s dongu {cl.isLooping} yol {AssetDatabase.GetAssetPath(cl)}");
        var isci = c.GetComponent<Isci>(); sb.Append($"\nisDurumu {isci?.isDurumu}");
        var ac = an.runtimeAnimatorController as UnityEditor.Animations.AnimatorController; if (ac) foreach (var l in ac.layers) foreach (var st in l.stateMachine.states) sb.Append($"\n durum {l.name}/{st.state.name}={st.state.motion?.name} hiz {st.state.speed}");
        sb.Append("\nkemikler: " + string.Join(",", c.GetComponentsInChildren<Transform>().Select(t => t.name).Where(n => System.Text.RegularExpressions.Regex.IsMatch(n, "(?i)hand|hammer|cekic|tool|arm|wrist")).Take(30)));
        // vurma anı: en alçak el/çekiç noktası
        var clip = an.runtimeAnimatorController.animationClips.First(); var kemik = c.GetComponentsInChildren<Transform>().Where(t => System.Text.RegularExpressions.Regex.IsMatch(t.name, "(?i)hammer|cekic|tool")).FirstOrDefault() ?? c.GetComponentsInChildren<Transform>().First(t => System.Text.RegularExpressions.Regex.IsMatch(t.name, "(?i)hand.*r|r.*hand|right.*hand|hand_r"));
        sb.Append($"\nolculen {kemik.name} klip {clip.name}: "); var go = an.gameObject; var p0 = go.transform.position; var q0 = go.transform.rotation;
        for (float t = 0; t <= clip.length; t += clip.length / 40) { clip.SampleAnimation(go, t); sb.Append($"[{t:F2} {kemik.position.y - p0.y:F2}]"); }
        go.transform.SetPositionAndRotation(p0, q0);
        UnityEditor.SceneManagement.EditorSceneManager.CloseScene(lim, true); return sb.ToString();
    }
    public static string LimanKur2()
    {
        var pi = (AudioImporter)AssetImporter.GetAtPath("Assets/Sesler/portsound.mp3"); pi.forceToMono = true; var ps = pi.defaultSampleSettings; ps.loadType = AudioClipLoadType.Streaming; ps.compressionFormat = AudioCompressionFormat.Vorbis; ps.quality = .4f; pi.defaultSampleSettings = ps; pi.SaveAndReimport();
        var lim = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Liman.unity", UnityEditor.SceneManagement.OpenSceneMode.Additive); var sb = new StringBuilder();
        LimanYoneticisi l = null; GameObject cek = null; MiniHarita mh = null;
        foreach (var r0 in lim.GetRootGameObjects()) { var x = r0.GetComponentInChildren<LimanYoneticisi>(true); if (x) l = x; foreach (var t in r0.GetComponentsInChildren<Transform>(true)) if (t.name == "Isci_Cekicci") cek = t.gameObject; var m = r0.GetComponentInChildren<MiniHarita>(true); if (m) mh = m; }
        // çekiç
        var cs = cek.GetComponent<CekicSesi>(); if (!cs) cs = cek.AddComponent<CekicSesi>(); cs.cekic = cek.GetComponentsInChildren<Transform>().Where(t => t.name == "Hammer").OrderByDescending(t => { int d = 0; for (var p = t; p; p = p.parent) d++; return d; }).First();
        cs.vuruslar = new[] { 1, 2, 3 }.Select(i => AssetDatabase.LoadAssetAtPath<AudioClip>($"Assets/Sesler/Cekic_{i}.wav")).ToArray(); cs.duzey = .7f; EditorUtility.SetDirty(cs); sb.Append($"cekic kemigi {cs.cekic.name} <{cs.cekic.parent.name}>");
        // ambiyans
        var at = l.transform.Find("Ambiyans"); if (!at) { at = new GameObject("Ambiyans").transform; at.SetParent(l.transform, false); }
        var a = at.GetComponent<AudioSource>(); if (!a) a = at.gameObject.AddComponent<AudioSource>(); a.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sesler/portsound.mp3"); a.loop = true; a.playOnAwake = true; a.spatialBlend = 0; a.volume = .05f; a.priority = 200; EditorUtility.SetDirty(a); l.ambiyans = a; EditorUtility.SetDirty(l); sb.Append($"\nambiyans {a.clip?.length:F0}s");
        // liste
        var li = l.liste; li.tikSesi = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sesler/Tik_Tok.wav"); li.imza.raycastTarget = true; var ib = li.imza.GetComponent<Button>(); if (!ib) ib = li.imza.gameObject.AddComponent<Button>(); ib.transition = Selectable.Transition.None; li.imzaButonu = ib; EditorUtility.SetDirty(li); EditorUtility.SetDirty(li.imza);
        sb.Append($"\nimza {li.imza.name} boy {((RectTransform)li.imza.transform).rect.size}");
        // harita dokunma
        var z = mh.transform.Find("Zemin").GetComponent<Image>(); z.raycastTarget = true; var mb = mh.GetComponent<Button>(); if (!mb) mb = mh.gameObject.AddComponent<Button>(); mb.targetGraphic = z; mb.transition = Selectable.Transition.None; mh.dokunma = mb; EditorUtility.SetDirty(mh); EditorUtility.SetDirty(z);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(lim); UnityEditor.SceneManagement.EditorSceneManager.SaveScene(lim); UnityEditor.SceneManagement.EditorSceneManager.CloseScene(lim, true);
        return sb.ToString();
    }
    public static string LimanSahne() { UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes(); UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Liman.unity"); return "liman acik"; }
    public static string AdaSahne() { UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes(); UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Islands.unity"); return "ada acik"; }
    public static string TekerSim()
    {
        var sb = new StringBuilder(); var km = Object.FindObjectsByType<Kamyon>(FindObjectsInactive.Include, FindObjectsSortMode.None).First(); km.gameObject.SetActive(true); var a = km.arac; var tr = a.transform;
        var tum = a.sabitTekerler.Concat(a.direksiyonluTekerler).ToArray();
        var kayit = tum.Select(t => (t.position, t.rotation)).ToArray();
        foreach (var t in tum) { var rs = t.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); sb.Append($"\n{t.name} pivot-merkez {(t.position - b.center).magnitude:F2} m"); }
        var m = tr.position + tr.right * 0 + Vector3.up * 1.2f;
        var L = new System.Collections.Generic.List<(Vector3, Vector3, float)>();
        foreach (var aci in new[] { 0f, 137f })
        {
            for (int i = 0; i < tum.Length; i++)
            {
                var t = tum[i]; t.SetPositionAndRotation(kayit[i].position, kayit[i].rotation);
                var rs = t.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
                Vector3 c = tr.InverseTransformPoint(b.center), p0 = tr.InverseTransformPoint(t.position); Quaternion ilk = Quaternion.Inverse(tr.rotation) * t.rotation, y = Quaternion.Euler(aci, 0, 0);
                t.SetPositionAndRotation(tr.TransformPoint(c + y * (p0 - c)), tr.rotation * y * ilk);
            }
            var hedef = tr.position + tr.forward * 3 + Vector3.up * .6f; L.Add((hedef + tr.right * 6 + Vector3.up * .5f - tr.forward * 1, hedef, 50f));
            VEv.Sayfa("teker_" + aci, 1, 900, 500, L.ToArray()); L.Clear();
        }
        for (int i = 0; i < tum.Length; i++) tum[i].SetPositionAndRotation(kayit[i].position, kayit[i].rotation);
        km.gameObject.SetActive(false); return sb.ToString();
    }
    public static string HaritaSira()
    {
        var lim = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Liman.unity", UnityEditor.SceneManagement.OpenSceneMode.Additive); var sb = new StringBuilder();
        LimanYoneticisi l = null; MiniHarita mh = null; foreach (var r0 in lim.GetRootGameObjects()) { var x = r0.GetComponentInChildren<LimanYoneticisi>(true); if (x) l = x; var m = r0.GetComponentInChildren<MiniHarita>(true); if (m) mh = m; }
        mh.transform.SetSiblingIndex(0); var lb = (RectTransform)l.liste.acButonu.transform;
        sb.Append($"liste dugmesi {lb.name} ust {lb.parent.name} anc {lb.anchorMin}/{lb.anchorMax} piv {lb.pivot} pos {lb.anchoredPosition} boy {lb.sizeDelta}; liste paneli {l.liste.panel.transform.GetSiblingIndex()} harita {mh.transform.GetSiblingIndex()}");
        lb.anchorMin = lb.anchorMax = Vector2.one; lb.pivot = Vector2.one; lb.anchoredPosition = new Vector2(-28 - 300 - 18, -28); EditorUtility.SetDirty(lb);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(lim); UnityEditor.SceneManagement.EditorSceneManager.SaveScene(lim); UnityEditor.SceneManagement.EditorSceneManager.CloseScene(lim, true); return sb.ToString();
    }
    static Bounds YerelKutu(Transform kok, GameObject g) { var rs = g.GetComponentsInChildren<Renderer>(); var b = new Bounds(kok.InverseTransformPoint(rs[0].bounds.center), Vector3.zero); foreach (var r in rs) { var bb = r.bounds; for (int i = 0; i < 8; i++) b.Encapsulate(kok.InverseTransformPoint(new Vector3((i & 1) == 0 ? bb.min.x : bb.max.x, (i & 2) == 0 ? bb.min.y : bb.max.y, (i & 4) == 0 ? bb.min.z : bb.max.z))); } return b; }
    public static string Muhurler(bool uygula)
    {
        var sb = new StringBuilder(); var L = new System.Collections.Generic.List<(Vector3, Vector3, float)>();
        foreach (var k in Object.FindObjectsByType<Konteyner>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var kayit = k.kapaklar.Select(kp => (kp.kanat.position, kp.kanat.rotation)).ToArray();
            foreach (var kp in k.kapaklar) kp.kanat.RotateAround(kp.mentese.position, kp.mentese.up, -kp.aciklik);
            float on = -99; Bounds kap = default; bool ilk = true;
            foreach (var kp in k.kapaklar) { var b = YerelKutu(k.transform, kp.kanat.gameObject); on = Mathf.Max(on, b.max.z); if (ilk) { kap = b; ilk = false; } else kap.Encapsulate(b); }
            bool acik = k.muhur.activeSelf; k.muhur.SetActive(true); var mb = YerelKutu(k.transform, k.muhur); 
            sb.Append($"\n{k.name}: kapi on z {on:F3} kapi kutu {kap.min:F2}-{kap.max:F2} | muhur z {mb.min.z:F3}-{mb.max.z:F3} x {mb.center.x:F2} y {mb.center.y:F2} bosluk {mb.min.z - on:F3}");
            Physics.SyncTransforms(); var bas = k.transform.TransformPoint(new Vector3(mb.center.x, mb.center.y, 2f)); float yuzey = float.NaN; string vurulan = "-";
            foreach (var h in Physics.RaycastAll(bas, -k.transform.forward, 4f).OrderBy(h => h.distance)) { if (h.collider.transform.IsChildOf(k.muhur.transform)) continue; yuzey = k.transform.InverseTransformPoint(h.point).z; vurulan = h.collider.name; break; }
            sb.Append($" | isin yuzey z {yuzey:F3} ({vurulan})");
            if (!float.IsNaN(yuzey)) on = yuzey + 0.016f;
            if (uygula) { float d = on + 0.004f - mb.min.z; k.muhur.transform.position += k.transform.forward * d; EditorUtility.SetDirty(k.muhur.transform); sb.Append($" -> {d:F3} m kaydi"); }
            var hedef = k.transform.TransformPoint(mb.center); L.Add((hedef - k.transform.right * 1.3f + k.transform.forward * 0.35f + Vector3.up * .05f, hedef + k.transform.forward * 0.15f, 30f));
            if (!uygula) { } 
            VEv.Sayfa("muhur_" + k.name + (uygula ? "_son" : "_ilk"), 1, 500, 400, new[] { L[L.Count - 1] });
            k.muhur.SetActive(acik);
            for (int i = 0; i < k.kapaklar.Length; i++) k.kapaklar[i].kanat.SetPositionAndRotation(kayit[i].position, kayit[i].rotation);
        }
        if (uygula) { UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene()); UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes(); }
        return sb.ToString();
    }
    public static string MuhurBak() => Muhurler(false);
    public static string MuhurDuzelt() => Muhurler(true);
    public static string SonBak()
    {
        var l = Object.FindAnyObjectByType<LimanYoneticisi>(); var sb = new StringBuilder();
        sb.Append($"eskiGemi {l.eskiGemi.name} {l.eskiGemi.position:F1} ileri {l.eskiGemi.forward:F2} | sonKamera {l.sonKamera.transform.position:F1} rot {l.sonKamera.transform.eulerAngles:F0}");
        foreach (var e in Object.FindObjectsByType<Etkilesim>(FindObjectsSortMode.None).Where(e => e.tur == Etkilesim.Tur.EskiGemi)) sb.Append($"\netkilesim {e.name} {e.transform.position:F1} mesafe {e.mesafe}");
        var amirT = l.kagit.amirTutusu; sb.Append($"\namir tutusu {amirT.name} ust {amirT.parent?.name} <{amirT.parent?.parent?.name}>; amir anim {l.amirAnimator.name} insan {l.amirAnimator.isHuman}");
        var bp = l.bitisPaneli; sb.Append($"\nbitis paneli cocuklar: " + string.Join(",", bp.GetComponentsInChildren<Transform>(true).Where(t => t.parent == bp.transform).Select(t => t.name)));
        foreach (var t in bp.GetComponentsInChildren<TMPro.TMP_Text>(true)) sb.Append($"\n  yazi {t.name}: {t.text}");
        var km = Object.FindObjectsByType<Kamyon>(FindObjectsInactive.Include, FindObjectsSortMode.None).First(); sb.Append($"\nkamyon {km.transform.position:F1} uzunluk arkaUc {km.arac.arkaUc} onUc {km.arac.onUc} genislik {km.arac.yarimGenislik}");
        var fo = Object.FindAnyObjectByType<Forklift>(); foreach (var li in fo.GetComponentsInChildren<Light>(true)) sb.Append($"\nforklift isik {li.name} {li.type} renk {li.color} siddet {li.intensity} menzil {li.range} yerel {fo.transform.InverseTransformPoint(li.transform.position):F2}");
        return sb.ToString();
    }
    public static string LimanKur3()
    {
        var sb = new StringBuilder(); var l = Object.FindAnyObjectByType<LimanYoneticisi>();
        AudioClip A(string n) => AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sesler/" + n + ".wav");
        l.muhurSesi = A("Muhur_Metal"); l.liste.tikSesi = A("Kalem_Tik"); l.liste.kalemSesi = A("Kalem_Imza"); l.ambiyansDisari = .24f; l.ambiyansIceri = .08f; EditorUtility.SetDirty(l.liste);
        // amir kolu
        var an = l.amirAnimator; var eu = an.GetComponent<ElUzat>(); if (!eu) eu = an.gameObject.AddComponent<ElUzat>();
        eu.omuz = an.GetBoneTransform(HumanBodyBones.LeftUpperArm); eu.dirsek = an.GetBoneTransform(HumanBodyBones.LeftLowerArm); eu.el = an.GetBoneTransform(HumanBodyBones.LeftHand); eu.agirlik = 0; EditorUtility.SetDirty(eu); l.amirKolu = eu;
        // kamyon stop lambaları
        var km = Object.FindObjectsByType<Kamyon>(FindObjectsInactive.Include, FindObjectsSortMode.None).First(); var kt = km.arac.transform;
        foreach (var x in new[] { -1, 1 }) { var ad = x < 0 ? "StopSol" : "StopSag"; var o = kt.Find(ad); if (!o) { o = new GameObject(ad).transform; o.SetParent(kt, false); } o.localPosition = new Vector3(x * (km.arac.yarimGenislik - 0.3f), 1.05f, km.arac.arkaUc - 0.15f); var li = o.GetComponent<Light>(); if (!li) li = o.gameObject.AddComponent<Light>(); li.type = LightType.Point; li.color = new Color(.96f, 0, 0); li.intensity = 2.3f; li.range = 8; li.shadows = LightShadows.None; EditorUtility.SetDirty(o.gameObject); }
        // yaşlı denizci
        var eski = GameObject.Find("SonKaptan"); if (eski) Object.DestroyImmediate(eski);
        var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Materials/IslandModels/Korsanlar/Kaptan_Yeni.prefab"), l.eskiGemi.parent); g.name = "SonKaptan";
        Vector3 yer = l.eskiGemi.position + l.eskiGemi.forward * 2.4f; float zy = yer.y; foreach (var h in Physics.RaycastAll(yer + Vector3.up * 5, Vector3.down, 12).OrderBy(h => h.distance)) { zy = h.point.y; sb.Append($"zemin {h.collider.name} {zy:F2}; "); break; }
        g.transform.SetPositionAndRotation(new Vector3(yer.x, zy, yer.z), Quaternion.LookRotation(-l.eskiGemi.forward)); g.transform.localScale = Vector3.one * 1.1f / (g.transform.parent ? g.transform.parent.lossyScale.x : 1);
        var ga = g.GetComponent<Animator>(); ga.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Materials/IslandModels/Korsanlar/KorsanAnim.controller");
        var d = g.AddComponent<KorsanDavranis>(); d.mod = KorsanDavranis.Mod.Dur; d.durum = "KaptanDurus"; d.elleriArkada = true; var c = g.AddComponent<CapsuleCollider>(); c.center = new Vector3(0, .9f, 0); c.height = 1.8f; c.radius = .3f;
        l.sonKaptan = g.transform; EditorUtility.SetDirty(l); sb.Append($"\ndenizci {g.transform.position:F2}");
        // sağ taraftaki arayüz
        var canvas = l.gorevPaneli.GetComponentInParent<Canvas>().rootCanvas.transform;
        foreach (RectTransform r in canvas) if (r.anchorMin.x > .9f) sb.Append($"\nsag: {r.name} aktif={r.gameObject.activeSelf} anc {r.anchorMin}/{r.anchorMax} piv {r.pivot} pos {r.anchoredPosition} boy {r.sizeDelta}");
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(l.gameObject.scene); UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        return sb.ToString();
    }
    public static string SagDuzen()
    {
        var l = Object.FindAnyObjectByType<LimanYoneticisi>(); var canvas = l.gorevPaneli.GetComponentInParent<Canvas>().rootCanvas.transform;
        var saat = (RectTransform)canvas.Find("Saat"); var lb = (RectTransform)canvas.Find("ListeButonu");
        float x = -28 - 300 - 16;
        saat.anchorMin = saat.anchorMax = Vector2.one; saat.pivot = Vector2.one; saat.anchoredPosition = new Vector2(x, -28);
        lb.anchorMin = lb.anchorMax = Vector2.one; lb.pivot = Vector2.one; lb.anchoredPosition = new Vector2(x, -28 - saat.sizeDelta.y - 12); lb.sizeDelta = new Vector2(saat.sizeDelta.x, lb.sizeDelta.y);
        EditorUtility.SetDirty(saat); EditorUtility.SetDirty(lb); UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(l.gameObject.scene); UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        return $"saat {saat.anchoredPosition} liste {lb.anchoredPosition} {lb.sizeDelta}";
    }
    public static string GemiCevre()
    {
        var lim = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Liman.unity", UnityEditor.SceneManagement.OpenSceneMode.Additive); var sb = new StringBuilder();
        LimanYoneticisi l = null; foreach (var r0 in lim.GetRootGameObjects()) { var x = r0.GetComponentInChildren<LimanYoneticisi>(true); if (x) l = x; }
        var e = l.eskiGemi.position; var son = l.konteynerler.Last().transform.position; sb.Append($"eskiGemi {e:F1} son konteyner {son:F1} sonKaptan {l.sonKaptan.position:F1}");
        // büyük objeler
        foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(r => r.gameObject.scene == lim && r.bounds.size.magnitude > 15 && Vector3.Distance(new Vector3(r.bounds.center.x, 0, r.bounds.center.z), e) < 70).OrderBy(r => Vector3.Distance(r.bounds.center, e)).Take(14))
            sb.Append($"\n{r.name} <{r.transform.parent?.name}> merkez {r.bounds.center:F0} boyut {r.bounds.size:F0}");
        VEv.Sayfa("gemi_ust", 2, 800, 800, new[] { (e + Vector3.up * 90 + Vector3.forward * 0.01f, e, 60f), ((e + son) / 2 + Vector3.up * 120 + Vector3.forward * .01f, (e + son) / 2, 60f) });
        UnityEditor.SceneManagement.EditorSceneManager.CloseScene(lim, true); return sb.ToString();
    }
    public static string KopruOlc()
    {
        var lim = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Liman.unity", UnityEditor.SceneManagement.OpenSceneMode.Additive); var sb = new StringBuilder(); Physics.SyncTransforms();
        foreach (var z in new[] { 201f, 203f, 205f }) { sb.Append($"\nz={z}: "); for (float x = -118; x >= -172; x -= 3) { var hs = Physics.RaycastAll(new Vector3(x, 30, z), Vector3.down, 60).Where(h => !h.collider.isTrigger).OrderBy(h => h.distance).ToArray(); sb.Append(hs.Length > 0 ? $"[{x:F0} {hs[0].point.y:F1} {hs[0].collider.name.Substring(0, System.Math.Min(14, hs[0].collider.name.Length))}]" : $"[{x:F0} YOK]"); } }
        UnityEditor.SceneManagement.EditorSceneManager.CloseScene(lim, true); return sb.ToString();
    }
    public static string KaptanSakla()
    {
        var lim = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Liman.unity", UnityEditor.SceneManagement.OpenSceneMode.Additive);
        LimanYoneticisi l = null; foreach (var r0 in lim.GetRootGameObjects()) { var x = r0.GetComponentInChildren<LimanYoneticisi>(true); if (x) l = x; }
        var kYer = new Vector3(-169f, 0, 220f); var cikis = new Vector3(-166f, 0, 206f); var ileri = (kYer - cikis); ileri.y = 0; ileri.Normalize();
        l.eskiGemi.SetPositionAndRotation(kYer - ileri * 2.4f, Quaternion.LookRotation(ileri)); EditorUtility.SetDirty(l.eskiGemi);
        var k = l.sonKaptan; var yer = kYer; k.SetPositionAndRotation(yer, Quaternion.LookRotation(-ileri)); EditorUtility.SetDirty(k);
        // doğu yolundan görünüyor mu? birkaç noktadan göz hizasında ışın
        Physics.SyncTransforms(); var sb = new StringBuilder($"eskiGemi {l.eskiGemi.position:F1} kaptan {k.position:F1}");
        foreach (var g in new[] { new Vector3(-107, 1.6f, 222), new Vector3(-110, 1.6f, 210), new Vector3(-104, 1.6f, 205), new Vector3(-118, 1.6f, 203.4f), new Vector3(-124, 1.6f, 203) })
        { var hedef = k.position + Vector3.up * 1.6f; bool engel = Physics.Linecast(g, hedef, out var h) && !h.collider.transform.IsChildOf(k); sb.Append($"\n{g} -> {(engel ? "GIZLI (" + h.collider.name + ")" : "GORUNUYOR")}"); }
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(lim); UnityEditor.SceneManagement.EditorSceneManager.SaveScene(lim); UnityEditor.SceneManagement.EditorSceneManager.CloseScene(lim, true); return sb.ToString();
    }
    public static string KaptanGor()
    {
        var lim = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Liman.unity", UnityEditor.SceneManagement.OpenSceneMode.Additive);
        LimanYoneticisi l = null; foreach (var r0 in lim.GetRootGameObjects()) { var x = r0.GetComponentInChildren<LimanYoneticisi>(true); if (x) l = x; }
        var h = l.sonKaptan.position + Vector3.up * 1.2f;
        VEv.Sayfa("kaptan_gor", 2, 700, 420, new[] { (new Vector3(-110, 1.8f, 210), h, 50f), (new Vector3(-104, 1.8f, 205), h, 50f), (new Vector3(-118, 1.8f, 203.4f), h, 50f), (new Vector3(-150, 1.8f, 203), h, 50f) });
        UnityEditor.SceneManagement.EditorSceneManager.CloseScene(lim, true); return "ok";
    }
}
