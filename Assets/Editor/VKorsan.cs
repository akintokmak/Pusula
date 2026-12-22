using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
public static class VKorsan
{
    const string KD = "Assets/Materials/IslandModels/Korsanlar/", AD = "Assets/Animations/Korsan/";
    [System.Serializable] class KJ { public string ad; public float[] v, n, u, bw, yer; public int[] t, bi, ata; public string[] kemik; }
    static readonly Dictionary<string, HumanBodyBones> Esle = new() { { "Hips", HumanBodyBones.Hips }, { "Spine", HumanBodyBones.Spine }, { "Spine1", HumanBodyBones.Chest }, { "Spine2", HumanBodyBones.UpperChest }, { "Neck", HumanBodyBones.Neck }, { "Head", HumanBodyBones.Head },
        { "LeftShoulder", HumanBodyBones.LeftShoulder }, { "LeftArm", HumanBodyBones.LeftUpperArm }, { "LeftForeArm", HumanBodyBones.LeftLowerArm }, { "LeftHand", HumanBodyBones.LeftHand }, { "LeftUpLeg", HumanBodyBones.LeftUpperLeg }, { "LeftLeg", HumanBodyBones.LeftLowerLeg }, { "LeftFoot", HumanBodyBones.LeftFoot }, { "LeftToeBase", HumanBodyBones.LeftToes },
        { "RightShoulder", HumanBodyBones.RightShoulder }, { "RightArm", HumanBodyBones.RightUpperArm }, { "RightForeArm", HumanBodyBones.RightLowerArm }, { "RightHand", HumanBodyBones.RightHand }, { "RightUpLeg", HumanBodyBones.RightUpperLeg }, { "RightLeg", HumanBodyBones.RightLowerLeg }, { "RightFoot", HumanBodyBones.RightFoot }, { "RightToeBase", HumanBodyBones.RightToes } };
    public static string Klipler()
    {
        var sb = new StringBuilder();
        foreach (var y in Directory.GetFiles(AD, "*.fbx").Select(p => p.Replace('\\', '/')))
        {
            var mi = (ModelImporter)AssetImporter.GetAtPath(y); mi.animationType = ModelImporterAnimationType.Human; mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel; mi.importAnimation = true;
            var c = mi.defaultClipAnimations; string ad = Path.GetFileNameWithoutExtension(y).Split('@')[1]; bool dongu = ad.Contains("Idle") || ad.Contains("Walk") || ad.Contains("Rubbing");
            foreach (var k in c) { k.name = ad; k.loopTime = dongu; k.lockRootRotation = k.lockRootHeightY = true; k.lockRootPositionXZ = !ad.Contains("Walk"); k.keepOriginalOrientation = k.keepOriginalPositionY = k.keepOriginalPositionXZ = true; }
            mi.clipAnimations = c; mi.SaveAndReimport(); var cl = AssetDatabase.LoadAllAssetsAtPath(y).OfType<AnimationClip>().First(a => !a.name.StartsWith("__")); sb.Append($"{ad} {cl.length:F2}s insan={cl.isHumanMotion}; ");
        }
        return sb.ToString();
    }
    public static AnimationClip Kl(string ad) => AssetDatabase.LoadAllAssetsAtPath(Directory.GetFiles(AD, "*@" + ad + ".fbx")[0].Replace('\\', '/')).OfType<AnimationClip>().First(a => !a.name.StartsWith("__"));
    public static string Kur()
    {
        var sb = new StringBuilder(); var renk = AssetDatabase.LoadAssetAtPath<Texture2D>(KD + "Korsanlar_Renk.png"); var ni = (TextureImporter)AssetImporter.GetAtPath(KD + "Korsanlar_Normal.png"); if (ni.textureType != TextureImporterType.NormalMap) { ni.textureType = TextureImporterType.NormalMap; ni.maxTextureSize = 1024; ni.SaveAndReimport(); } var ri = (TextureImporter)AssetImporter.GetAtPath(KD + "Korsanlar_Renk.png"); if (ri.maxTextureSize != 1024) { ri.maxTextureSize = 1024; ri.SaveAndReimport(); }
        var mat = AssetDatabase.LoadAssetAtPath<Material>(KD + "Korsanlar.mat"); if (!mat) { mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(mat, KD + "Korsanlar.mat"); } mat.SetTexture("_BaseMap", renk); mat.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(KD + "Korsanlar_Normal.png")); mat.EnableKeyword("_NORMALMAP"); mat.SetFloat("_Smoothness", .25f); mat.SetFloat("_Cull", 0); EditorUtility.SetDirty(mat);
        foreach (var dos in Directory.GetFiles("D:/AkinOs/scratch/korsan", "k_*.json"))
        {
            var j = JsonUtility.FromJson<KJ>(File.ReadAllText(dos)); int nv = j.v.Length / 3, nb = j.kemik.Length;
            var kok = new GameObject("Korsan_" + j.ad); var ark = new GameObject("Armature").transform; ark.SetParent(kok.transform, false); var B = new Transform[nb]; Vector3 Y(int i) => new Vector3(j.yer[i * 3], j.yer[i * 3 + 1], j.yer[i * 3 + 2]);
            for (int i = 0; i < nb; i++) { B[i] = new GameObject("mixamorig:" + j.kemik[i]).transform; }
            for (int i = 0; i < nb; i++) { B[i].SetParent(j.ata[i] < 0 ? ark : B[j.ata[i]], false); B[i].position = Y(i); B[i].rotation = Quaternion.identity; }
            var m = new Mesh { name = "Korsan_" + j.ad }; var V = new Vector3[nv]; var N = new Vector3[nv]; var U = new Vector2[nv]; var W = new BoneWeight[nv];
            for (int i = 0; i < nv; i++) { V[i] = new Vector3(j.v[i * 3], j.v[i * 3 + 1], j.v[i * 3 + 2]); N[i] = new Vector3(j.n[i * 3], j.n[i * 3 + 1], j.n[i * 3 + 2]); U[i] = new Vector2(j.u[i * 2], 1 - j.u[i * 2 + 1]); W[i] = new BoneWeight { boneIndex0 = j.bi[i * 4], boneIndex1 = j.bi[i * 4 + 1], boneIndex2 = j.bi[i * 4 + 2], boneIndex3 = j.bi[i * 4 + 3], weight0 = j.bw[i * 4], weight1 = j.bw[i * 4 + 1], weight2 = j.bw[i * 4 + 2], weight3 = j.bw[i * 4 + 3] }; }
            m.vertices = V; m.normals = N; m.uv = U; m.triangles = j.t; m.boneWeights = W; m.bindposes = B.Select(b => b.worldToLocalMatrix * kok.transform.localToWorldMatrix).ToArray(); m.RecalculateTangents(); m.RecalculateBounds();
            AssetDatabase.DeleteAsset(KD + m.name + ".asset"); AssetDatabase.CreateAsset(m, KD + m.name + ".asset");
            var gv = new GameObject("Govde"); gv.transform.SetParent(kok.transform, false); var smr = gv.AddComponent<SkinnedMeshRenderer>(); smr.sharedMesh = m; smr.bones = B; smr.rootBone = B[0]; smr.sharedMaterial = mat; smr.updateWhenOffscreen = false; smr.localBounds = new Bounds(new Vector3(0, 0, 0), new Vector3(2, 2.2f, 2));
            // T poz: kollari yataya cevir
            var iskelet = new List<SkeletonBone>(); var tpoz = new Dictionary<Transform, Quaternion>();
            for (int s = 0; s < 2; s++) { string nm = s == 0 ? "Left" : "Right"; float sd = s == 0 ? -1 : 1; var kol = B[System.Array.IndexOf(j.kemik, nm + "Arm")]; var on = B[System.Array.IndexOf(j.kemik, nm + "ForeArm")]; var el = B[System.Array.IndexOf(j.kemik, nm + "Hand")]; var R = Quaternion.FromToRotation(on.position - kol.position, new Vector3(sd, 0, 0)); tpoz[kol] = R; tpoz[on] = Quaternion.FromToRotation(el.position - on.position, Quaternion.Inverse(R) * new Vector3(sd, 0, 0)); }
            foreach (var t in kok.GetComponentsInChildren<Transform>()) iskelet.Add(new SkeletonBone { name = t.name, position = t.localPosition, rotation = tpoz.TryGetValue(t, out var q) ? q : t.localRotation, scale = t.localScale });
            var hd = new HumanDescription { human = Esle.Select(e => new HumanBone { boneName = "mixamorig:" + e.Key, humanName = HumanTrait.BoneName[(int)e.Value], limit = new HumanLimit { useDefaultValues = true } }).ToArray(), skeleton = iskelet.ToArray(), upperArmTwist = .5f, lowerArmTwist = .5f, upperLegTwist = .5f, lowerLegTwist = .5f, armStretch = .05f, legStretch = .05f, feetSpacing = 0, hasTranslationDoF = false };
            var av = AvatarBuilder.BuildHumanAvatar(kok, hd); av.name = "Korsan_" + j.ad + "Avatar"; AssetDatabase.DeleteAsset(KD + av.name + ".asset"); AssetDatabase.CreateAsset(av, KD + av.name + ".asset");
            var an = kok.AddComponent<Animator>(); an.avatar = av; an.applyRootMotion = false; an.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
            PrefabUtility.SaveAsPrefabAsset(kok, KD + kok.name + ".prefab"); Object.DestroyImmediate(kok); sb.Append($"{j.ad}: {nv} kose, avatar gecerli={av.isValid} insan={av.isHuman}; ");
        }
        AssetDatabase.SaveAssets(); return sb.ToString();
    }
    // pozlu onizleme: her korsan farkli klipte
    public static string Bak()
    {
        var sil = new List<GameObject>(); var o = new Vector3(0, 500, 0); var L = new List<(Vector3, Vector3, float)>(); var kl = new[] { "Fighting Idle", "Punching", "Elbow Punching", "Taking Punch", "Sit To Stand", "Drunk Walk" }; int i = 0;
        foreach (var p in Directory.GetFiles(KD, "Korsan_*.prefab"))
        {
            var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(p.Replace('\\', '/'))); g.transform.position = o + Vector3.right * i * 3; var c = Kl(kl[i]); c.SampleAnimation(g, c.length * (i == 4 ? .05f : .45f)); sil.Add(g);
            var m = g.transform.position + Vector3.up * .95f; L.Add((m + new Vector3(1.6f, .4f, 2.6f), m, 40)); i++;
        }
        var zemin = GameObject.CreatePrimitive(PrimitiveType.Plane); zemin.transform.position = o + Vector3.right * 7; zemin.transform.localScale = Vector3.one * 5; sil.Add(zemin); var isik = new GameObject("i").AddComponent<Light>(); isik.type = LightType.Directional; isik.intensity = 1.5f; isik.transform.rotation = Quaternion.Euler(40, 150, 0); sil.Add(isik.gameObject);
        VEv.Sayfa("korsanlar", 3, 520, 600, L.ToArray()); foreach (var g in sil) Object.DestroyImmediate(g); return "ok";
    }
    public static string Olc()
    {
        var sb = new StringBuilder(); var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(KD + "Korsan_Kirmizi.prefab")); g.transform.position = new Vector3(0, 500, 0); var an = g.GetComponent<Animator>();
        Transform Bn(HumanBodyBones b) => an.GetBoneTransform(b); var kok = g.transform;
        foreach (var ad in new[] { "Punching", "Elbow Punching", "Taking Punch", "Sit To Stand", "Sitting Rubbing Arm", "Drunk Run Backward", "Drunk Walk", "Fighting Idle", "Drunk Idle" })
        {
            var c = Kl(ad); sb.Append($"\n{ad} {c.length:F2}s: "); float enIleri = -9, tIleri = 0, enKafa = 9, tKafa = 0; Vector3 h0 = default;
            for (float t = 0; t <= c.length + .001f; t += 1 / 30f)
            {
                c.SampleAnimation(g, t); var h = kok.InverseTransformPoint(Bn(HumanBodyBones.Hips).position); if (t == 0) h0 = h;
                float ileri = Mathf.Max(kok.InverseTransformPoint(Bn(HumanBodyBones.RightHand).position).z, kok.InverseTransformPoint(Bn(HumanBodyBones.LeftHand).position).z); if (ileri > enIleri) { enIleri = ileri; tIleri = t; }
                float kafa = kok.InverseTransformPoint(Bn(HumanBodyBones.Head).position).z; if (kafa < enKafa) { enKafa = kafa; tKafa = t; }
                if (Mathf.Abs(t * 30 % 10) < .01f || t + 1 / 30f > c.length) sb.Append($"[{t:F1} kalca {h:F2} el {ileri:F2}] ");
            }
            sb.Append($" ELMAX {enIleri:F2}@{tIleri:F2} KAFAGERI {enKafa:F2}@{tKafa:F2}");
        }
        Object.DestroyImmediate(g); return sb.ToString();
    }
    public const string TD = "Assets/Materials/IslandModels/Tayfa/";
    public static readonly string[] Tayfa = { "Brute", "Koylu" };
    public static string TayfaAl()
    {
        var sb = new StringBuilder();
        foreach (var ad in Tayfa)
        {
            var y = $"{TD}{ad}/{ad}.fbx"; var i = (ModelImporter)AssetImporter.GetAtPath(y); if (i == null) { sb.Append(ad + " YOK; "); continue; }
            i.importCameras = i.importLights = false; i.animationType = ModelImporterAnimationType.Human; i.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel; i.materialImportMode = ModelImporterMaterialImportMode.ImportStandard; i.materialLocation = ModelImporterMaterialLocation.InPrefab; i.importAnimation = false; i.meshCompression = ModelImporterMeshCompression.Low; i.SaveAndReimport();
            System.IO.Directory.CreateDirectory($"{TD}{ad}/Doku"); i.ExtractTextures($"{TD}{ad}/Doku"); AssetDatabase.Refresh();
            foreach (var g in AssetDatabase.FindAssets("t:Texture2D", new[] { $"{TD}{ad}/Doku" })) { var ty = AssetDatabase.GUIDToAssetPath(g); var ti = (TextureImporter)AssetImporter.GetAtPath(ty); bool nor = ty.ToLower().Contains("normal"); ti.textureType = nor ? TextureImporterType.NormalMap : TextureImporterType.Default; ti.maxTextureSize = 1024; ti.SaveAndReimport(); }
            i.SaveAndReimport();
            var mats = AssetDatabase.LoadAllAssetsAtPath(y).OfType<Material>().ToArray();
            foreach (var m in mats)
            {
                var yeni = new Material(Shader.Find("Universal Render Pipeline/Lit")); var tex = m.HasProperty("_MainTex") ? m.GetTexture("_MainTex") : null; var nor = m.HasProperty("_BumpMap") ? m.GetTexture("_BumpMap") : null;
                if (tex) yeni.SetTexture("_BaseMap", tex); yeni.SetColor("_BaseColor", m.HasProperty("_Color") ? new Color(m.color.r, m.color.g, m.color.b, 1) : Color.white); if (nor) { yeni.SetTexture("_BumpMap", nor); yeni.EnableKeyword("_NORMALMAP"); } yeni.SetFloat("_Smoothness", .22f);
                bool saydam = m.name.ToLower().Contains("hair") || m.name.ToLower().Contains("lash") || (m.HasProperty("_Mode") && m.GetFloat("_Mode") > 0);
                if (saydam && tex) { yeni.SetFloat("_AlphaClip", 1); yeni.SetFloat("_Cutoff", .4f); yeni.EnableKeyword("_ALPHATEST_ON"); yeni.SetFloat("_Cull", 0); }
                var my = $"{TD}{ad}/{ad}_{m.name.Replace(':', '_')}.mat"; AssetDatabase.DeleteAsset(my); AssetDatabase.CreateAsset(yeni, my); i.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), m.name), yeni);
                sb.Append($"\n{ad}/{m.name}: ana={(tex ? tex.name : "-")} normal={(nor ? nor.name : "-")} renk={m.color} saydam={saydam}");
            }
            i.SaveAndReimport();
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(y); var av = AssetDatabase.LoadAllAssetsAtPath(y).OfType<Avatar>().FirstOrDefault(); var rs = go.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(go); var an = inst.GetComponent<Animator>(); an.applyRootMotion = false; an.cullingMode = AnimatorCullingMode.CullUpdateTransforms; foreach (var s2 in inst.GetComponentsInChildren<SkinnedMeshRenderer>()) s2.quality = SkinQuality.Bone2;
            PrefabUtility.SaveAsPrefabAsset(inst, $"{TD}{ad}/{ad}.prefab"); Object.DestroyImmediate(inst);
            sb.Append($"\n== {ad}: avatar {(av ? av.isValid + "/" + av.isHuman : "yok")} boy {b.size.y:F2} renderer {rs.Length} ucgen {rs.OfType<SkinnedMeshRenderer>().Sum(r => r.sharedMesh.triangles.Length / 3)}");
        }
        AssetDatabase.SaveAssets(); return sb.ToString();
    }
    public static string TayfaBak()
    {
        var L = new List<(GameObject, AnimationClip, float)>(); foreach (var ad in Tayfa) { var p = AssetDatabase.LoadAssetAtPath<GameObject>($"{TD}{ad}/{ad}.prefab"); L.Add((p, Kl("Fighting Idle"), 1f)); L.Add((p, Kl("Drunk Walk"), 1.2f)); }
        return "ok";
    }
    static Texture T(string y) => AssetDatabase.LoadAssetAtPath<Texture>(y);
    public static string PirateHazirla()
    {
        var sb = new StringBuilder(); const string P = "Assets/Pirate/";
        foreach (var g in AssetDatabase.FindAssets("t:Texture2D", new[] { P + "Textures" })) { var y = AssetDatabase.GUIDToAssetPath(g); var ti = (TextureImporter)AssetImporter.GetAtPath(y); ti.maxTextureSize = 1024; ti.textureCompression = TextureImporterCompression.Compressed; if (y.Contains("Normals")) ti.textureType = TextureImporterType.NormalMap; ti.SaveAndReimport(); }
        var lit = Shader.Find("Universal Render Pipeline/Lit");
        foreach (var g in AssetDatabase.FindAssets("t:Material", new[] { P + "Materials" }))
        {
            var y = AssetDatabase.GUIDToAssetPath(g); var m = AssetDatabase.LoadAssetAtPath<Material>(y); if (m.shader == lit) continue;
            Texture ana = m.GetTexture("_MainTex"), nor = m.GetTexture("_BumpMap"), met = m.HasProperty("_MetallicGlossMap") ? m.GetTexture("_MetallicGlossMap") : null, ao = m.HasProperty("_OcclusionMap") ? m.GetTexture("_OcclusionMap") : null; var renk = m.color; bool kes = m.IsKeywordEnabled("_ALPHATEST_ON"); float cut = m.HasProperty("_Cutoff") ? m.GetFloat("_Cutoff") : .5f; float gl = m.HasProperty("_GlossMapScale") ? m.GetFloat("_GlossMapScale") : .5f;
            m.shader = lit; m.SetTexture("_BaseMap", ana); m.SetColor("_BaseColor", renk); if (nor) { m.SetTexture("_BumpMap", nor); m.EnableKeyword("_NORMALMAP"); } if (met) { m.SetTexture("_MetallicGlossMap", met); m.EnableKeyword("_METALLICSPECGLOSSMAP"); m.SetFloat("_Smoothness", gl); } if (ao) { m.SetTexture("_OcclusionMap", ao); m.EnableKeyword("_OCCLUSIONMAP"); }
            if (kes) { m.SetFloat("_AlphaClip", 1); m.SetFloat("_Cutoff", cut); m.EnableKeyword("_ALPHATEST_ON"); m.SetFloat("_Cull", 0); m.renderQueue = 2450; }
            EditorUtility.SetDirty(m); sb.Append($"{m.name} ana={(ana ? ana.name : "-")} kes={kes}; ");
        }
        var mi = (ModelImporter)AssetImporter.GetAtPath(P + "Mesh/Pirate.FBX"); mi.animationType = ModelImporterAnimationType.Human; mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel; mi.SaveAndReimport();
        var av = AssetDatabase.LoadAllAssetsAtPath(P + "Mesh/Pirate.FBX").OfType<Avatar>().FirstOrDefault(); sb.Append($"\nPirate avatar {(av ? av.isValid + "/" + av.isHuman : "yok")}");
        var go = AssetDatabase.LoadAssetAtPath<GameObject>(P + "Mesh/Pirate.FBX"); sb.Append(" kemikler: " + string.Join(",", go.GetComponentsInChildren<Transform>().Take(12).Select(t => t.name)));
        foreach (var pf in new[] { "Pirate_01", "Pirate_02", "Pirate_03", "Pirate_04", "Pirate_Full" }) { var p = AssetDatabase.LoadAssetAtPath<GameObject>(P + "Prefabs/" + pf + ".prefab"); var r = p.GetComponentsInChildren<Renderer>(true); sb.Append($"\n{pf}: aktif {string.Join(",", r.Where(x => x.gameObject.activeSelf).Select(x => x.name + "[" + string.Join("/", x.sharedMaterials.Select(q => q ? q.name : "-")) + "]"))} | kapali {r.Count(x => !x.gameObject.activeSelf)} anim={p.GetComponentInChildren<Animator>()?.avatar?.name}"); }
        AssetDatabase.SaveAssets(); return sb.ToString();
    }
    public static string TayfaDoku()
    {
        var sb = new StringBuilder();
        foreach (var ad in Tayfa)
        {
            var dk = AssetDatabase.FindAssets("t:Texture2D", new[] { $"{TD}{ad}/Doku" }).Select(AssetDatabase.GUIDToAssetPath).ToList();
            foreach (var my in Directory.GetFiles($"{TD}{ad}", "*.mat").Select(x => x.Replace('\\', '/')))
            {
                var m = AssetDatabase.LoadAssetAtPath<Material>(my); var kok = System.Text.RegularExpressions.Regex.Replace(Path.GetFileNameWithoutExtension(my).Substring(ad.Length + 1), @"\d+$", "").Replace("_MAT", "").Replace("_Mat", "").Replace("_material", "").ToLower();
                string Bul(string tur) { var c = dk.Where(x => Path.GetFileName(x).ToLower().Contains(tur)).ToList(); return c.FirstOrDefault(x => Path.GetFileName(x).ToLower().Contains(kok)) ?? (c.Count == 1 ? c[0] : null); }
                var d = Bul("diffuse") ?? Bul("albedo") ?? Bul("dif"); var n = Bul("normal");
                if (kok.Contains("eyespec") || kok.Contains("phong") || kok.Contains("blinn")) d = null;
                if (d != null) { m.SetTexture("_BaseMap", T(d)); m.SetColor("_BaseColor", Color.white); }
                if (n != null) { m.SetTexture("_BumpMap", T(n)); m.EnableKeyword("_NORMALMAP"); }
                if (kok.Contains("eyespec")) { m.SetColor("_BaseColor", new Color(1, 1, 1, 0)); m.SetFloat("_Surface", 1); m.SetFloat("_Blend", 0); m.SetFloat("_ZWrite", 0); m.SetOverrideTag("RenderType", "Transparent"); m.renderQueue = 3000; m.SetFloat("_SrcBlend", 5); m.SetFloat("_DstBlend", 10); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); }
                EditorUtility.SetDirty(m); sb.Append($"\n{ad}/{kok}: {(d == null ? "-" : Path.GetFileName(d))} | {(n == null ? "-" : Path.GetFileName(n))}");
            }
        }
        AssetDatabase.SaveAssets(); return sb.ToString();
    }
    public static string Karsilastir()
    {
        var sil = new List<GameObject>(); var o = new Vector3(0, 500, 0); var L = new List<(Vector3, Vector3, float)>(); int i = 0;
        var liste = new[] { "Assets/Pirate/Prefabs/Pirate_01.prefab", "Assets/Pirate/Prefabs/Pirate_02.prefab", "Assets/Pirate/Prefabs/Pirate_03.prefab", "Assets/Pirate/Prefabs/Pirate_Full.prefab" }.Concat(Tayfa.Select(a => $"{TD}{a}/{a}.prefab")).ToArray();
        var av = AssetDatabase.LoadAllAssetsAtPath("Assets/Pirate/Mesh/Pirate.FBX").OfType<Avatar>().First();
        foreach (var p in liste)
        {
            var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(p)); g.transform.position = o + Vector3.right * i * 3; var an = g.GetComponentInChildren<Animator>(); if (!an) an = g.AddComponent<Animator>(); if (!an.avatar) an.avatar = av; var c = Kl(i % 2 == 0 ? "Fighting Idle" : "Drunk Idle"); c.SampleAnimation(an.gameObject, 1f); sil.Add(g);
            var rs = g.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); var m = g.transform.position + Vector3.up * .95f; L.Add((m + new Vector3(1.3f, .3f, 2.9f), m, 42)); sb2.Append($"{Path.GetFileNameWithoutExtension(p)} boy {b.size.y:F2}; "); i++;
        }
        var zemin = GameObject.CreatePrimitive(PrimitiveType.Plane); zemin.transform.position = o + Vector3.right * 12; zemin.transform.localScale = Vector3.one * 8; sil.Add(zemin); var isik = new GameObject("i").AddComponent<Light>(); isik.type = LightType.Directional; isik.intensity = 1.5f; isik.transform.rotation = Quaternion.Euler(40, 150, 0); sil.Add(isik.gameObject);
        VEv.Sayfa("tayfa", 5, 400, 560, L.ToArray()); foreach (var g in sil) Object.DestroyImmediate(g); var s = sb2.ToString(); sb2.Clear(); return s;
    }
    static readonly StringBuilder sb2 = new StringBuilder();
    // Pirate paketinden tayfa: eski Korsan_* adlarının üzerine yazar, böylece VAda.Korsanlar aynen çalışır
    public static string TayfaKur()
    {
        const string P = "Assets/Pirate/"; var sb = new StringBuilder(); var av = AssetDatabase.LoadAllAssetsAtPath(P + "Mesh/Pirate.FBX").OfType<Avatar>().First();
        Material M(string ad) => AssetDatabase.LoadAssetAtPath<Material>(P + "Materials/" + ad + ".mat");
        var V = new (string ad, string taban, string[] ac, string[] kapa, string ten, string sac)[]
        {
            ("Korsan_Sarisin", "Pirate_03", new string[0], new string[0], "Pirate_Body_01", "Pirate_Hair_02"),
            ("Korsan_Biyikli", "Pirate_02", new string[0], new[] { "Pirate_Pistol_In_Belt_02" }, "Pirate_Body_02", "Pirate_Hair_01"),
            ("Korsan_Kahverengi", "Pirate_02", new[] { "Pirate_Hat", "Pirate_Body_Cloth_Detail" }, new string[0], "Pirate_Body_01", "Pirate_Hair_03"),
            ("Korsan_Yelekli", "Pirate_02", new string[0], new[] { "Pirate_Sword_In_Belt" }, "Pirate_Body_01", "Pirate_Hair_02"),
            ("Korsan_Kirmizi", "Pirate_03", new string[0], new string[0], "Pirate_Body_02", "Pirate_Hair_03"),
            ("Korsan_Sakalli", "Pirate_02", new string[0], new string[0], "Pirate_Body_02", "Pirate_Hair_03"),
            ("Kaptan_Yeni", "Pirate_01", new string[0], new string[0], "Pirate_Body_01", "Pirate_Hair_01"),
        };
        var tenAdlari = new[] { "Pirate_Eyes", "Pirate_Head", "Pirate_Jaw", "Pirate_Torso", "Pirate_Legs", "Pirate_Body" }; var sacAdlari = new[] { "Pirate_Beard", "Pirate_Mustache" };
        foreach (var v in V)
        {
            var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(P + "Prefabs/" + v.taban + ".prefab")); PrefabUtility.UnpackPrefabInstance(g, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction); g.name = v.ad;
            foreach (var t in g.GetComponentsInChildren<Transform>(true)) { if (v.ac.Contains(t.name)) t.gameObject.SetActive(true); if (v.kapa.Contains(t.name)) t.gameObject.SetActive(false); }
            foreach (var r in g.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (!r.gameObject.activeSelf) { Object.DestroyImmediate(r.gameObject); continue; }
                if (tenAdlari.Contains(r.name)) r.sharedMaterials = r.sharedMaterials.Select(m => m && m.name.StartsWith("Pirate_Body") ? M(v.ten) : m).ToArray();
                if (sacAdlari.Contains(r.name)) r.sharedMaterials = r.sharedMaterials.Select(m => M(v.sac)).ToArray();
                r.quality = SkinQuality.Bone2; r.updateWhenOffscreen = false;
            }
            foreach (var an0 in g.GetComponentsInChildren<Animator>(true)) if (an0.gameObject != g) Object.DestroyImmediate(an0);
            var an = g.GetComponent<Animator>() ?? g.AddComponent<Animator>(); an.avatar = av; an.applyRootMotion = false; an.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
            g.transform.localScale = Vector3.one * .95f;
            var yol = KD + v.ad + ".prefab"; PrefabUtility.SaveAsPrefabAsset(g, yol); var rs = g.GetComponentsInChildren<Renderer>(); sb.Append($"\n{v.ad}: parca {rs.Length} ucgen {rs.OfType<SkinnedMeshRenderer>().Sum(r => r.sharedMesh.triangles.Length / 3)}"); Object.DestroyImmediate(g);
        }
        AssetDatabase.SaveAssets(); return sb.ToString();
    }
    public static string TayfaResim()
    {
        var sil = new List<GameObject>(); var o = new Vector3(0, 500, 0); var L = new List<(Vector3, Vector3, float)>(); int i = 0;
        foreach (var ad in new[] { "Kaptan_Yeni", "Korsan_Sarisin", "Korsan_Biyikli", "Korsan_Kahverengi", "Korsan_Yelekli", "Korsan_Kirmizi", "Korsan_Sakalli" })
        {
            var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(KD + ad + ".prefab")); g.transform.position = o + Vector3.right * i * 3; var c = Kl(new[] { "Drunk Idle", "Sit To Stand", "Fighting Idle", "Drunk Walk", "Punching", "Taking Punch", "Sitting Rubbing Arm" }[i]); c.SampleAnimation(g, i == 1 ? .1f : c.length * .4f); sil.Add(g);
            var m = g.transform.position + Vector3.up * .9f; L.Add((m + new Vector3(1.2f, .35f, 2.8f), m, 42)); i++;
        }
        var zemin = GameObject.CreatePrimitive(PrimitiveType.Plane); zemin.transform.position = o + Vector3.right * 10; zemin.transform.localScale = Vector3.one * 8; sil.Add(zemin); var isik = new GameObject("i").AddComponent<Light>(); isik.type = LightType.Directional; isik.intensity = 1.5f; isik.transform.rotation = Quaternion.Euler(40, 150, 0); sil.Add(isik.gameObject);
        VEv.Sayfa("tayfa2", 4, 420, 560, L.ToArray()); foreach (var g in sil) Object.DestroyImmediate(g); return "ok";
    }
    public const string BD = "Assets/Animations/Boks/";
    public static AnimationClip Bk(string ad) => AssetDatabase.LoadAllAssetsAtPath(BD + "Boks_" + ad + ".fbx").OfType<AnimationClip>().First(c => !c.name.StartsWith("__"));
    public static string BoksAl()
    {
        var sb = new StringBuilder();
        foreach (var y in Directory.GetFiles(BD, "*.fbx").Select(x => x.Replace('\\', '/')))
        {
            var i = (ModelImporter)AssetImporter.GetAtPath(y); i.animationType = ModelImporterAnimationType.Human; i.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel; i.importCameras = i.importLights = false; i.SaveAndReimport();
            var ad = Path.GetFileNameWithoutExtension(y).Substring(5); var c = i.defaultClipAnimations; foreach (var q in c) { q.name = "Boks_" + ad; q.loopTime = ad == "Bekle"; q.lockRootRotation = q.lockRootHeightY = true; q.lockRootPositionXZ = ad != "GeriAdim"; q.keepOriginalOrientation = q.keepOriginalPositionY = q.keepOriginalPositionXZ = true; }
            i.clipAnimations = c; i.SaveAndReimport();
        }
        var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(KD + "Korsan_Sarisin.prefab")); g.transform.position = new Vector3(0, 500, 0); var an = g.GetComponent<Animator>(); var kok = g.transform;
        foreach (var ad in new[] { "Bekle", "Jab", "Krose", "KafaDarbe", "MideDarbe", "GeriAdim", "Yenilgi" })
        {
            var c = Bk(ad); sb.Append($"\n{ad} {c.length:F2}s insan={c.isHumanMotion} dongu={c.isLooping}: "); float enIleri = -9, tI = 0, enGeri = 9, tG = 0;
            for (float t = 0; t <= c.length + .001f; t += 1 / 30f)
            {
                c.SampleAnimation(g, t); var h = kok.InverseTransformPoint(an.GetBoneTransform(HumanBodyBones.Hips).position); float el = Mathf.Max(kok.InverseTransformPoint(an.GetBoneTransform(HumanBodyBones.RightHand).position).z, kok.InverseTransformPoint(an.GetBoneTransform(HumanBodyBones.LeftHand).position).z); float kf = kok.InverseTransformPoint(an.GetBoneTransform(HumanBodyBones.Head).position).z;
                if (el > enIleri) { enIleri = el; tI = t; } if (kf < enGeri) { enGeri = kf; tG = t; }
                if (Mathf.Abs(t * 30 % 6) < .01f) sb.Append($"[{t:F1} k{h.y:F2}/{h.z:F2} el{el:F2} kafa{kf:F2}]");
            }
            sb.Append($" ELMAX {enIleri:F2}@{tI:F2} KAFAGERI {enGeri:F2}@{tG:F2}");
        }
        Object.DestroyImmediate(g); return sb.ToString();
    }
}
