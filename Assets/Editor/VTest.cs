using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UIElements;
using TP = UnityEngine.InputSystem.TouchPhase;

[InitializeOnLoad]
static class VTest
{
    const string D = @"D:\AkinOs\scratch\kopru\"; static Touchscreen ekran; static readonly Stack<IEnumerator> yigin = new(); static int sonKare; static float bas;
    static VTest() { EditorApplication.playModeStateChanged += d => { if (d == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("vtest", false)) Basla(); }; }
    public static string Kisa() { SessionState.SetBool("vkisa", true); return Calistir(); }
    public static string Tam() { SessionState.SetBool("vkisa", false); return Calistir(); }
    public static string Calistir() { File.WriteAllText(D + "test.txt", ""); SessionState.SetBool("vtest", true); EditorApplication.isPlaying = true; return "play"; }
    static void Yaz(string s) => File.AppendAllText(D + "test.txt", $"[{Time.time - bas:F1}] {s}\n");
    static void Kontrol(string ad, bool ok, string ek = "") => Yaz((ok ? "GECTI " : "KALDI ") + ad + " " + ek);
    static void Basla()
    {
        SessionState.SetBool("vtest", false); bas = Time.time; Application.runInBackground = true; InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        ekran = InputSystem.AddDevice<Touchscreen>(); Application.logMessageReceived += Log; Application.focusChanged += Odak; InputSystem.onDeviceChange += Aygit; yigin.Clear(); yigin.Push(Senaryo()); EditorApplication.update += Tik;
    }
    static int hata; static void Log(string m, string s, LogType t) { if (m.StartsWith("RuntimeNavMesh")) return; if (t is LogType.Exception or LogType.Error && hata++ < 8) Yaz("KONSOL " + t + ": " + m + " @ " + s.Split('\n').FirstOrDefault(x => x.Contains("Assets/"))); }
    static void Tik()
    {
        if (!EditorApplication.isPlaying) { EditorApplication.update -= Tik; return; }
        if (Time.frameCount == sonKare) return; sonKare = Time.frameCount;
        try { var e = yigin.Peek(); if (!e.MoveNext()) { yigin.Pop(); if (yigin.Count == 0) Bitir(); } else if (e.Current is IEnumerator y) yigin.Push(y); }
        catch (System.Exception x) { Yaz("TEST HATASI " + x); Bitir(); }
    }
    static void Bitir() { EditorApplication.update -= Tik; Application.logMessageReceived -= Log; Application.focusChanged -= Odak; InputSystem.onDeviceChange -= Aygit; Yaz("BITTI hata=" + hata); if (ekran != null) InputSystem.RemoveDevice(ekran); InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices; InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.PointersAndKeyboardsRespectGameViewFocus; EditorApplication.isPlaying = false; }

    static float En => Camera.main.pixelWidth; static float Boy => Camera.main.pixelHeight;
    static void Odak(bool o) => Yaz("  (odak degisti: " + o + ")");
    static void Aygit(InputDevice d, InputDeviceChange c) { if (d == ekran) Yaz("  (dokunmatik aygit: " + c + ")"); }
    static GorevYoneticisi G => (GorevYoneticisi)GorevYoneticisi.Ornek; static OyuncuEtkilesim O => Object.FindAnyObjectByType<OyuncuEtkilesim>();
    static void Dok(int id, TP f, Vector2 p) => InputSystem.QueueStateEvent(ekran, new TouchState { touchId = id, phase = f, position = p, pressure = 1 });
    static IEnumerator Bekle(float s) { float t = Time.time; while (Time.time - t < s) yield return null; }
    static IEnumerator Bas(Vector2 p) { Dok(5, TP.Began, p); for (int i = 0; i < 4; i++) yield return null; Dok(5, TP.Ended, p); for (int i = 0; i < 4; i++) yield return null; }
    static Vector2 Yer(Component c) { var k = new Vector3[4]; ((RectTransform)c.transform).GetWorldCorners(k); return (k[0] + k[2]) / 2; }
    static IEnumerator Cek(string ad) { yield return null; if (ad.StartsWith("k") && G && G.sarhos) { var c = Camera.main.transform; Yaz($"  [{ad}] kam {c.position:F2} ileri {c.forward:F2} eve {O.oyuncu.position:F2} yon {O.oyuncu.eulerAngles.y:F0} sarhos {G.sarhos.transform.position:F2}"); } ScreenCapture.CaptureScreenshot(D + ad + ".png"); for (int i = 0; i < 4; i++) yield return null; }
    static (Vector2 m, float r) Oge(string ad)
    { var kok = O.joystick.rootVisualElement; float o = Boy / kok.panel.visualTree.layout.height;
      // yüzen joystick: sol alanın alt kısmına basılır; bakış: sağ alanın ortası
      if (ad == "JoystickMove" || ad == "JoystickLook") { var z = kok.Q<VisualElement>(ad == "JoystickMove" ? "MoveZone" : "LookZone").worldBound; var n = ad == "JoystickMove" ? new Vector2(z.x + z.width * .35f, z.y + z.height * .7f) : new Vector2(z.x + z.width * .5f, z.y + z.height * .45f); return (new Vector2(n.x * o, Boy - n.y * o), 150 * StarterAssets.TouchscreenInput.TusOlcegi * o); }
      var e = kok.Q<VisualElement>(ad); var b = e.worldBound; return (new Vector2(b.center.x * o, Boy - b.center.y * o), b.width * o / 2); }
    static NavMeshDataInstance nav;
    static IEnumerator Yuru(string ad, Vector3 hedef, float dur)
    {
        var p = new NavMeshPath(); NavMesh.SamplePosition(O.oyuncu.position, out var a, 3, -1); NavMesh.SamplePosition(hedef, out var b, 4, -1); NavMesh.CalculatePath(a.position, b.position, -1, p);
        float bt = Time.time, takil = Time.time, yol = 0; var son = O.oyuncu.position; var onceki = son; int i = 1; var j = Oge("JoystickMove"); var sp = Oge("ButtonSprint"); Dok(1, TP.Began, j.m); yield return null; Dok(2, TP.Began, sp.m); bool ok = false;
        while (Time.time - bt < 90)
        {
            var y = O.oyuncu.position; yol += Vector3.Distance(y, onceki); onceki = y; if (Vector3.Distance(new Vector3(y.x, 0, y.z), new Vector3(hedef.x, 0, hedef.z)) < dur) { ok = true; break; }
            while (i < p.corners.Length - 1 && Vector2.Distance(new Vector2(y.x, y.z), new Vector2(p.corners[i].x, p.corners[i].z)) < .5f) i++;
            if (Vector3.Distance(y, son) > .5f) { son = y; takil = Time.time; } if (Time.time - takil > 4) break;
            if (p.corners.Length < 2) break; var d = p.corners[i] - y; d.y = 0; d = Quaternion.Euler(0, -Camera.main.transform.eulerAngles.y, 0) * d.normalized;
            Dok(1, TP.Moved, j.m + new Vector2(d.x, d.z) * j.r * .95f); Dok(2, TP.Moved, sp.m + Vector2.right * (Time.frameCount % 2)); SesOlc(); if (Time.time - bt > .8f && !File.Exists(D + "w_yuru.png")) { ScreenCapture.CaptureScreenshot(D + "w_yuru.png"); Yaz("  kosu tusu basiliyken olcek " + O.joystick.rootVisualElement.Q<VisualElement>("ButtonSprint").resolvedStyle.scale.value.x.ToString("F2") + " sprint " + O.girdi.sprint); } yield return null;
        }
        if (!ok)
        {
            var y = O.oyuncu.position; var e = O.joystick.rootVisualElement.Q<VisualElement>("JoystickMove"); string yk = ""; for (int q = 0; q < 32; q++) if (e.HasPointerCapture(q)) yk += q + " ";
            Yaz($"  TAKILDI yer {y:F2} hedefkose {(i < p.corners.Length ? p.corners[i].ToString("F2") : "-")} move {O.girdi.move:F2} sprint {O.girdi.sprint} mesgul {G.Mesgul} Screen {UnityEngine.Screen.height} yakalama [{yk}] joyY {j.m} dokunuslar {string.Join(",", ekran.touches.Where(t => t.press.isPressed).Select(t => t.touchId.ReadValue() + "@" + t.position.ReadValue()))} cc {O.oyuncu.GetComponent<CharacterController>().velocity:F1} ts {Time.timeScale}");
            foreach (var c in Physics.OverlapCapsule(y + Vector3.up * .5f, y + Vector3.up * 1.8f, .6f).Where(c => c.transform.root != O.oyuncu)) Yaz("   engel " + c.name + " (" + c.transform.root.name + ") " + c.GetType().Name + " " + c.bounds.center.ToString("F1") + " " + c.bounds.size.ToString("F1"));
            yield return Cek("takildi_" + ad);
        }
        Dok(1, TP.Ended, j.m); Dok(2, TP.Ended, sp.m); yield return Bekle(.6f);
        Kontrol("yuruyus " + ad, ok, $"{yol:F0} m, {Time.time - bt:F1} sn, yol {p.status}, yer {O.oyuncu.position:F1} buton={(O.buton.gameObject.activeSelf ? O.butonYazisi.text : "yok")} kose {i}/{p.corners.Length}");
        if (!ok) { var h = hedef; NavMesh.SamplePosition(hedef + Vector3.right * .5f, out var q, 4, -1); var cc = O.oyuncu.GetComponent<CharacterController>(); cc.enabled = false; O.oyuncu.position = q.position + Vector3.up * .1f; cc.enabled = true; yield return Bekle(1); }
    }
    static IEnumerator Konus(string ad, string resim = null)
    {
        Kontrol(ad + " butonu", O.buton.gameObject.activeSelf && O.butonYazisi.text == "Konuş"); yield return Bas(Yer(O.buton)); Kontrol(ad + " konusma acildi", G.konusma.Acik, "joystick=" + O.joystick.rootVisualElement.style.display.value);
        sesTepe = sesKare = sesN = 0; bool caldi = false; for (float q = Time.time; Time.time - q < 1;) { SesOlc(); caldi |= G.konusma.konusmaSesi.isPlaying; yield return null; } SesYaz("konusma " + ad); Kontrol(ad + " konusma sesi", caldi, "ton " + G.konusma.konusmaSesi.pitch); var kan = G.oyuncuAnimator; var kel = kan.GetBoneTransform(HumanBodyBones.LeftHand); float kmin = 9, kmax = -9; for (float q = Time.time; Time.time - q < 4.5f;) { float kh = kel.position.y - O.oyuncu.position.y; kmin = Mathf.Min(kmin, kh); kmax = Mathf.Max(kmax, kh); if (Time.time - q > .3f && !File.Exists(D + "k_" + ad + ".png")) ScreenCapture.CaptureScreenshot(D + "k_" + ad + ".png"); yield return null; } Kontrol(ad + " konusma animasyonu", kan.GetCurrentAnimatorStateInfo(0).IsName("Konusma") && kmax - kmin > .2f, $"sol el {kmin:F2}-{kmax:F2} m, tur {kan.GetCurrentAnimatorStateInfo(0).normalizedTime:F2}"); Ruya(); var kim = ad.StartsWith("korsan") ? G.korsan : G.kaptan; var fark = kim.position - O.oyuncu.position; fark.y = 0; Yaz($"  bakis farki: Eve {Vector3.Angle(O.oyuncu.forward, fark):F0} derece, {ad} {Vector3.Angle(kim.forward, -fark):F0} derece, uzaklik {fark.magnitude:F1}");
        if (resim != null) yield return Cek(resim); int n = 0; while (G.konusma.Acik && n++ < 20) { if (G.konusma.secenekPaneli.activeSelf) { var sl = G.konusma.secenekler.Last(b => b.gameObject.activeSelf); yield return Bas(Yer(sl)); } else yield return Bas(new Vector2(En * .5f, Boy * .6f)); yield return Bekle(.15f); }
        Kontrol(ad + " konusma bitti, ses sustu", !G.konusma.Acik && !G.konusma.konusmaSesi.isPlaying, $"{n} dokunus, asama {G.asama}"); yield return Bekle(.4f); Kontrol(ad + " sonrasi normal durus", G.oyuncuAnimator.GetCurrentAnimatorStateInfo(0).IsName("Idle Walk Run Blend")); Ruya();
    }
    static IEnumerator SurahiKavgasi()
    {
        var s = G.sandalye; var yer = s.position + s.forward * 1.64f; yield return Yuru("sarhos", yer, 1.0f); yield return Cek("k01_oturuyor"); Kontrol("sarhos butonu", O.buton.gameObject.activeSelf, O.butonYazisi.text); yield return Bas(Yer(O.buton));
        var kv = G.kavga; bool kalkti = false;
        for (float q = Time.time; Time.time - q < 30 && kv.Hal == Kavga.Durum.Yok;) { if (G.konusma.panel.activeSelf) { Yaz($"  {G.konusma.isimYazisi.text}: {G.konusma.sozYazisi.text}"); yield return Bekle(.4f); if (!kalkti && G.konusma.sozYazisi.text.StartsWith("Kaptanın")) { kalkti = true; yield return Cek("k02_kalkti"); } yield return Bas(new Vector2(En * .5f, Boy * .6f)); yield return Bekle(.3f); } else yield return null; }
        Kontrol("kavga basladi", kv.Hal != Kavga.Durum.Yok && kv.arayuz.activeSelf); yield return Bekle(.3f); yield return Cek("k03_kavga");
        // 1. saldiri: savusma, darbe al
        while (kv.Hal != Kavga.Durum.Saldiriyor) yield return null; yield return Bekle(.3f); yield return Cek("k04_saldiri"); while (kv.Hal == Kavga.Durum.Saldiriyor) yield return null; yield return Bekle(.15f); yield return Cek("k05_darbe"); Kontrol("savusmayinca darbe", kv.EveCan == 2, kv.EveCan + " " + kv.ipucu.text);
        // bekleme sirasinda vur: iska
        while (kv.Hal != Kavga.Durum.Bekliyor) yield return null; yield return Bekle(.2f); yield return Bas(Yer(kv.vurButonu)); yield return Bekle(.5f); Kontrol("beklerken vurmak bosa", kv.RakipCan == 3, kv.ipucu.text);
        // iki darbe daha: yere serilir, korsan laf atar, Eve kalkar
        for (int d = 0; d < 2; d++) { while (kv.Hal != Kavga.Durum.Saldiriyor && kv.Hal != Kavga.Durum.Serildi) yield return null; while (kv.Hal == Kavga.Durum.Saldiriyor) yield return null; }
        yield return Bekle(.3f); Kontrol("yere serildi", kv.Hal == Kavga.Durum.Serildi && kv.EveCan == 0, kv.Hal + " " + kv.EveCan); var once = O.oyuncu.position; yield return Bekle(1.6f); yield return Cek("k05b_yerde");
        while (!G.konusma.panel.activeSelf && kv.Hal == Kavga.Durum.Serildi) yield return null; yield return Bekle(.8f); yield return Cek("k05c_laf");
        while (G.konusma.panel.activeSelf) { Yaz($"  {G.konusma.isimYazisi.text}: {G.konusma.sozYazisi.text}"); yield return Bekle(.4f); yield return Bas(new Vector2(En * .5f, Boy * .6f)); yield return Bekle(.3f); }
        yield return Bekle(1.2f); yield return Cek("k05d_kalkiyor"); while (kv.Hal == Kavga.Durum.Serildi) yield return null; yield return Cek("k05e_kalkti");
        Kontrol("kalkti, can yenilendi", kv.EveCan == 3 && kv.RakipCan == 3 && kv.arayuz.activeSelf, $"{kv.EveCan}/{kv.RakipCan}"); Kontrol("eve eski yerinde", Vector3.Distance(once, O.oyuncu.position) < .15f, $"{Vector3.Distance(once, O.oyuncu.position):F2} m");
        int tur = 0; bool cekti = false;
        while (kv.Hal != Kavga.Durum.Yok && tur < 12)
        {
            if (G.konusma.panel.activeSelf) { Yaz($"  {G.konusma.isimYazisi.text}: {G.konusma.sozYazisi.text}"); yield return Bekle(.4f); yield return Bas(new Vector2(En * .5f, Boy * .6f)); yield return Bekle(.3f); continue; }
            if (kv.Hal == Kavga.Durum.Saldiriyor) { yield return Bekle(.08f); yield return Bas(Yer(kv.savusButonu)); yield return Bekle(.25f); if (!cekti) yield return Cek("k06_savus"); while (kv.Hal == Kavga.Durum.Saldiriyor) yield return null; }
            if (kv.Hal == Kavga.Durum.AcikVerdi) { tur++; yield return Bas(Yer(kv.vurButonu)); yield return Bekle(.6f); if (!cekti) { cekti = true; yield return Cek("k07_vurdu"); } Yaz($"  tur {tur}: eve {kv.EveCan} rakip {kv.RakipCan} '{kv.ipucu.text}'"); while (kv.Hal == Kavga.Durum.AcikVerdi) yield return null; }
            yield return null;
        }
        Kontrol("korsan yenildi", kv.Hal == Kavga.Durum.Yok && !kv.arayuz.activeSelf, $"tur {tur}"); yield return Bekle(1.5f); yield return Cek("k08_cokuyor"); yield return Bekle(2f); yield return Cek("k09_oturdu");
        for (float q = Time.time; Time.time - q < 25 && !G.surahi;) { if (G.konusma.panel.activeSelf) { Yaz($"  {G.konusma.isimYazisi.text}: {G.konusma.sozYazisi.text}"); yield return Bekle(.4f); yield return Bas(new Vector2(En * .5f, Boy * .6f)); yield return Bekle(.3f); } else yield return null; }
        Kontrol("surahi alindi", G.surahi && G.sarhosYenildi); yield return Bekle(1); yield return Cek("k10_sonra"); Kontrol("serbest", !G.Mesgul);
    }
    static IEnumerator Korsan()
    {
        Kontrol("korsan butonu", O.buton.gameObject.activeSelf && O.butonYazisi.text == "Konuş"); yield return Bas(Yer(O.buton)); bool kol = false, elde = false;
        for (float q = Time.time; Time.time - q < 25 && !G.konusma.secenekPaneli.activeSelf;)
        {
            if (G.konusma.panel.activeSelf) { Yaz($"  {G.konusma.isimYazisi.text}: {G.konusma.sozYazisi.text}"); yield return Bas(new Vector2(En * .5f, Boy * .6f)); yield return Bekle(.5f); continue; }
            if (!kol && G.korsanKolu.agirlik > .95f) { kol = true; yield return Bekle(.25f); yield return Cek("t09_uzatti"); Kontrol("korsanin elinde pusula", G.korsanKolu.elindeki.gameObject.activeInHierarchy, (G.korsanKolu.elindeki.position - G.korsanKolu.el.position).magnitude.ToString("F2") + " m, el yuksekligi " + (G.korsanKolu.el.position.y - G.korsan.position.y).ToString("F2")); }
            if (kol && !elde && G.korsanKolu.elindeki.IsChildOf(O.oyuncu)) { elde = true; yield return Bekle(.1f); yield return Cek("t09_aldi"); }
            yield return null;
        }
        Kontrol("kol uzandi ve eve aldi", kol && elde); Kontrol("pusula alindi, gosterge acik", G.pusula && G.pusulaGostergesi.gameObject.activeInHierarchy, G.gorevYazisi.text.Replace("\n", " | "));
        for (int tur = 0; tur < 4 && G.konusma.secenekPaneli.activeSelf; tur++)
        {
            var acik = G.konusma.secenekler.Where(b => b.gameObject.activeSelf).ToArray(); Yaz("  secenekler: " + string.Join(" / ", acik.Select(b => b.GetComponentInChildren<TMPro.TMP_Text>().text))); if (tur == 0) yield return Cek("t09_sorular");
            yield return Bas(Yer(acik[0])); yield return Bekle(.3f);
            for (int n = 0; n < 12 && G.konusma.panel.activeSelf; n++) { yield return Bekle(.5f); Yaz($"  {G.konusma.isimYazisi.text}: {G.konusma.sozYazisi.text}"); yield return Bas(new Vector2(En * .5f, Boy * .6f)); yield return Bekle(.2f); }
            Kontrol($"soru turu {tur + 1}", tur < 3 ? G.konusma.secenekPaneli.activeSelf : !G.konusma.Acik, $"secenek {acik.Length}");
        }
        yield return Bekle(.5f); Kontrol("korsan konusmasi bitti", !G.konusma.Acik && !G.Mesgul); yield return Cek("t10_pusula_hud");
    }
    static IEnumerator BasiliKonus()
    {
        var j = Oge("JoystickMove"); Dok(1, TP.Began, j.m); yield return null; Dok(1, TP.Moved, j.m + Vector2.up * j.r * .3f); yield return null; yield return null; Yaz("parmak joystickte move " + O.girdi.move.ToString("F2"));
        yield return Bas(Yer(O.buton)); yield return Bekle(.3f); Kontrol("joystick basiliyken konusma acildi", G.konusma.Acik); var y = O.oyuncu.position; Dok(1, TP.Moved, j.m + Vector2.up * j.r * .9f); yield return null; yield return Bekle(.5f);
        Kontrol("konusurken yurumuyor", Vector3.Distance(y, O.oyuncu.position) < .25f, Vector3.Distance(y, O.oyuncu.position).ToString("F2")); Dok(1, TP.Ended, j.m); yield return Bekle(.2f);
        int n = 0; while (G.konusma.Acik && n++ < 20) { if (G.konusma.secenekPaneli.activeSelf) { var sl = G.konusma.secenekler.Last(b => b.gameObject.activeSelf); yield return Bas(Yer(sl)); } else yield return Bas(new Vector2(En * .5f, Boy * .6f)); yield return Bekle(.15f); }
        yield return Bekle(.5f); y = O.oyuncu.position; yield return Bekle(1); var e = O.joystick.rootVisualElement.Q<VisualElement>("JoystickMove").Q<VisualElement>("JoystickHandle"); Kontrol("konusmadan sonra kendi kendine yurumuyor", Vector3.Distance(y, O.oyuncu.position) < .05f, "move " + O.girdi.move.ToString("F2") + " topuz " + e.style.left + " " + e.style.top);
    }
    static IEnumerator Durus(string ad)
    {
        yield return Bekle(.8f); var an = G.oyuncuAnimator; var kol = an.GetBoneTransform(HumanBodyBones.RightHand); float t0 = an.GetCurrentAnimatorStateInfo(0).normalizedTime, yol = 0; var p = kol.position; float bt = Time.time;
        while (Time.time - bt < 2) { yield return null; yol += Vector3.Distance(p, kol.position); p = kol.position; }
        var st = an.GetCurrentAnimatorStateInfo(0); Kontrol("durma animasyonu " + ad, st.normalizedTime - t0 > .2f && yol > .005f, $"2 sn'de ilerleme {st.normalizedTime - t0:F2} tur, el {yol * 100:F1} cm oynadi, MotionSpeed {an.GetFloat("MotionSpeed"):F1}");
    }
    static void Parlama(string ad, bool beklenen)
    {
        foreach (var e in Object.FindObjectsByType<Etkilesim>(FindObjectsSortMode.None).Where(e => e.isaret)) { var r = e.transform.Find("Model").GetComponentInChildren<MeshRenderer>(); var c = r.material.GetColor("_EmissionColor"); Kontrol($"{ad}: {e.name} parliyor={beklenen}", e.isaret.activeInHierarchy == beklenen && (c.maxColorComponent > .01f) == beklenen, $"isima {c.maxColorComponent:F2}"); }
    }
    static IEnumerator Bak(string ad, string dosya)
    { var t = GameObject.Find(ad).transform; var kg = new GameObject("VK"); var k = kg.AddComponent<Camera>(); k.CopyFrom(Camera.main); var rt = new RenderTexture(600, 400, 24); k.targetTexture = rt; Vector3 yon = Vector3.forward; float en = -1; for (int a = 0; a < 360; a += 30) { var d = Quaternion.Euler(0, a, 0) * Vector3.forward; float u = Physics.Raycast(t.position + Vector3.up * .4f, d, out var h, 4) ? h.distance : 4; if (u > en) { en = u; yon = d; } } k.transform.position = t.position + yon * Mathf.Min(2.6f, en - .2f) + Vector3.up; k.transform.LookAt(t.position + Vector3.up * .2f); yield return null; k.Render(); RenderTexture.active = rt; var tx = new Texture2D(600, 400, TextureFormat.RGB24, false); tx.ReadPixels(new Rect(0, 0, 600, 400), 0, 0); File.WriteAllBytes(D + dosya + ".png", tx.EncodeToPNG()); RenderTexture.active = null; Object.Destroy(kg); }
    static IEnumerator Tuslar()
    {
        yield return Bekle(1); yield return Cek("w_dur"); var z = Oge("ButtonJump"); float y0 = O.oyuncu.position.y, en = 0; Dok(3, TP.Began, z.m); for (float q = Time.time; Time.time - q < .2f;) { Dok(3, TP.Moved, z.m + Vector2.right * (Time.frameCount % 2)); yield return null; } Dok(3, TP.Ended, z.m); for (float q = Time.time; Time.time - q < 1.5f;) { en = Mathf.Max(en, O.oyuncu.position.y - y0); yield return null; } Kontrol("zipla tusu", en > .5f, en.ToString("F2") + " m");
        var l = Oge("JoystickLook"); float a0 = Camera.main.transform.eulerAngles.y; Dok(3, TP.Began, l.m); yield return null; for (float q = Time.time; Time.time - q < .7f;) { Dok(3, TP.Moved, l.m + Vector2.right * (l.r * .8f + Time.frameCount % 2)); yield return null; } yield return Cek("w_bak"); Dok(3, TP.Ended, l.m + Vector2.right * l.r * .8f); yield return Bekle(.5f); float don = Mathf.DeltaAngle(a0, Camera.main.transform.eulerAngles.y); Kontrol("bakis joystick", Mathf.Abs(don) > 10, don.ToString("F0") + $" derece bas={StarterAssets.TouchscreenInput.TestBas} surukle={StarterAssets.TouchscreenInput.TestSurukle} son={StarterAssets.TouchscreenInput.TestSon} look={O.girdi.look} dokunma={l.m}"); foreach (var ad in new[] { "MoveZone", "LookZone", "JoystickMove", "ButtonJump", "ButtonSprint" }) { var b = O.joystick.rootVisualElement.Q<VisualElement>(ad).worldBound; Yaz($"  {ad} {b} / {O.joystick.rootVisualElement.worldBound.size}"); }
    }
    static void Ruya() { foreach (var t in Object.FindObjectsByType<TMPro.TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (System.Text.RegularExpressions.Regex.IsMatch(t.text, "[Rr]üya|[Uu]yan")) Kontrol("ruya yazisi gecmiyor", false, t.name + ": " + t.text); }
    static float sesTepe, sesKare; static int sesN; static readonly float[] tam = new float[1024];
    static void SesOlc() { for (int c = 0; c < 2; c++) { AudioListener.GetOutputData(tam, c); foreach (var q in tam) { sesTepe = Mathf.Max(sesTepe, Mathf.Abs(q)); sesKare += q * q; sesN++; } } }
    static void SesYaz(string ad) { Yaz($"  ses [{ad}] rms {Mathf.Sqrt(sesKare / Mathf.Max(1, sesN)):F4} tepe {sesTepe:F3}"); sesTepe = sesKare = sesN = 0; }
    static IEnumerator Esya(string ad, GameObject o, string buton, string resim, System.Func<bool> sonuc)
    {
        var y0 = o.transform.position; float h = y0.y - O.oyuncu.position.y; yield return Yuru(ad, y0, 1.6f); Kontrol(ad + " sabit duruyor", Vector3.Distance(y0, o.transform.position) < .001f, "yukseklik " + (y0.y - O.oyuncu.position.y).ToString("F2"));
        Kontrol(ad + " butonu", O.buton.gameObject.activeSelf && O.butonYazisi.text == buton, O.butonYazisi.text + Teshis(o)); yield return Cek(resim + "_0"); SesYaz("yuruyus " + ad); yield return Bas(Yer(O.buton)); float t0 = Time.time; var an = G.oyuncuAnimator; string gorulen = ""; float elde = -1, yok = -1, mesafe = -1; int kare = 1; float sonCek = 0;
        while (G.Mesgul && !G.harita.Acik && Time.time - t0 < 12)
        {
            var st = an.GetCurrentAnimatorStateInfo(0); string d = st.IsName("YerdenAl") ? "YerdenAl" : st.IsName("YuksektenAl") ? "YuksektenAl" : ""; if (d != "" && !gorulen.Contains(d)) { gorulen += d; var f = y0 - O.oyuncu.position; f.y = 0; mesafe = f.magnitude; }
            if (o && elde < 0 && o.transform.parent == an.GetBoneTransform(HumanBodyBones.RightHand)) elde = Time.time - t0; if (!o && yok < 0) yok = Time.time - t0;
            if (d != "" && kare <= 4 && Time.time - sonCek > .5f) { sonCek = Time.time; ScreenCapture.CaptureScreenshot(D + resim + "_" + kare++ + ".png"); }
            SesOlc(); yield return null;
        }
        SesYaz("alma " + ad); Kontrol("alindi " + ad, !o && sonuc(), $"durum {gorulen}, baslarken uzaklik {mesafe:F2}, eline {elde:F1} sn, kayboldu {yok:F1} sn, toplam {Time.time - t0:F1} sn"); yield return Bekle(.5f);
        Kontrol(ad + " sonrasi normal durus", an.GetCurrentAnimatorStateInfo(0).IsName("Idle Walk Run Blend") || an.IsInTransition(0));
    }
    static string Teshis(GameObject o)
    {
        var ee = o.GetComponent<Etkilesim>(); string k = ee ? G.KullanilabilirMi(ee) + " mesafe " + ee.mesafe : "etkilesim yok";
        return $" mesgul={G.Mesgul} konusma={G.konusma.Acik} harita={G.harita.Acik} gecis={G.gecis.Calisiyor} uzak={Vector3.Distance(O.oyuncu.position, o.transform.position):F2} kullanilir={k} enYakin={(O.EnYakin ? O.EnYakin.name : "-")}";
    }
    static IEnumerator Senaryo()
    {
        yield return Bekle(1); VIs.Yaricap = .4f; NavMeshData dt; var m = typeof(VIs).GetMethod("Nav", (System.Reflection.BindingFlags)60); var ar = new object[] { null }; nav = (NavMeshDataInstance)m.Invoke(null, ar); dt = (NavMeshData)ar[0];
        for (float q = Time.time; Time.time - q < 2;) { SesOlc(); yield return null; } SesYaz("baslangic"); Yaz($"ekran {En}x{Boy}"); yield return Cek("t01_basla"); Kontrol("baslangicta buton yok", !O.buton.gameObject.activeSelf);
        foreach (var t in G.harita.hedefler) Yaz("hedef " + t.name + " " + t.transform.position.ToString("F1"));
        yield return Tuslar(); yield return Durus("baslangic"); Parlama("gorevden once", false); foreach (var ad in new[] { "Rom_1", "Rom_3" }) yield return Bak(ad, "p0_" + ad);
        yield return Yuru("kaptan", G.kaptan.position, 2.2f); yield return Durus("yurudukten sonra"); yield return Cek("t02_kaptan");
        var pe = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current) { position = Yer(O.buton) }; var rl = new List<UnityEngine.EventSystems.RaycastResult>(); UnityEngine.EventSystems.EventSystem.current.RaycastAll(pe, rl);
        Yaz("isin " + pe.position + ": " + string.Join(" | ", rl.Select(x => x.gameObject.name + " modul=" + x.module.GetType().Name + " so=" + x.sortingOrder))); var im = (UnityEngine.InputSystem.UI.InputSystemUIInputModule)UnityEngine.EventSystems.EventSystem.current.currentInputModule; Yaz("modul " + im + " point=" + im.point?.action?.name + " " + im.point?.action?.enabled + " click=" + im.leftClick?.action?.enabled + " sahneler=" + string.Join(",", im.point.action.controls.Select(c => c.path)));
        if (SessionState.GetBool("vkisa", false)) yield break;
        yield return Konus("kaptan", "t03_konusma"); Kontrol("asama harita", G.asama == GorevYoneticisi.Asama.HaritayaBak);
        var mp = GameObject.Find("Map"); Kontrol("harita butonu henuz yok", !G.haritaButonu.gameObject.activeSelf); yield return Esya("masa haritasi", mp, "Haritayı Al", "a1", () => G.haritaButonu.gameObject.activeSelf); Kontrol("harita ekranda acildi", G.harita.Acik); yield return Bekle(.3f); yield return Cek("t05_harita");
        Vector2 or = new(En / 2f, Boy / 2f); Dok(6, TP.Began, or - Vector2.right * 100); yield return null; Dok(7, TP.Began, or + Vector2.right * 100); yield return null; yield return null;
        for (int i = 1; i <= 15; i++) { Dok(6, TP.Moved, or - Vector2.right * (100 + i * 12)); Dok(7, TP.Moved, or + Vector2.right * (100 + i * 12)); yield return null; yield return null; }
        Dok(6, TP.Ended, or - Vector2.right * 280); Dok(7, TP.Ended, or + Vector2.right * 280); yield return Bekle(.2f); Kontrol("iki parmak buyutme", G.harita.Olcek > 2, $"olcek {G.harita.Olcek:F2}");
        var once = G.harita.harita.anchoredPosition; Dok(6, TP.Began, or); yield return null; yield return null; for (int i = 1; i <= 15; i++) { Dok(6, TP.Moved, or + new Vector2(15, 6) * i); yield return null; } Dok(6, TP.Ended, or + new Vector2(225, 90)); yield return Bekle(.3f);
        Kontrol("tek parmak kaydirma", Vector2.Distance(once, G.harita.harita.anchoredPosition) > 50, $"{once:F0} -> {G.harita.harita.anchoredPosition:F0}"); yield return Cek("t06_harita_yakin");
        float o1 = G.harita.Olcek; yield return Bas(Yer(G.harita.uzakButonu)); Kontrol("- butonu", G.harita.Olcek < o1, $"{o1:F2}->{G.harita.Olcek:F2}"); o1 = G.harita.Olcek; yield return Bas(Yer(G.harita.yakinButonu)); Kontrol("+ butonu", G.harita.Olcek > o1);
        yield return Bas(Yer(G.harita.kapatButonu)); yield return Bekle(.3f); Kontrol("harita kapandi, asama topla", !G.harita.Acik && G.asama == GorevYoneticisi.Asama.Topla); yield return Cek("t07_topla"); Parlama("gorev gelince", true); foreach (var ad in new[] { "Rom_1", "Rom_3" }) yield return Bak(ad, "p1_" + ad);
        yield return Esya("Rom_1", GameObject.Find("Rom_1"), "Al", "a2", () => G.rom == 1); yield return Yuru("korsan", G.korsan.position, 2.2f); yield return Korsan(); yield return BasiliKonus();
        yield return Esya("Rom_2", GameObject.Find("Rom_2"), "Al", "a3", () => G.rom == 2); yield return SurahiKavgasi(); yield return Bas(Yer(G.haritaButonu)); yield return Bekle(.3f); Kontrol("ekrandaki harita butonu", G.harita.Acik); yield return Cek("t11_harita2"); yield return Bas(Yer(G.harita.kapatButonu));
        yield return Esya("Rom_3", GameObject.Find("Rom_3"), "Al", "a5", () => G.rom == 3); yield return Durus("aldiktan sonra"); Kontrol("asama kaptana don", G.asama == GorevYoneticisi.Asama.KaptanaDon);
        // suya dusme
        var cc = O.oyuncu.GetComponent<CharacterController>(); var kuru = O.oyuncu.position; yield return Bekle(1.2f); cc.enabled = false; O.oyuncu.position = new Vector3(640, -15, 600); cc.enabled = true; yield return Bekle(3); Kontrol("denizden geri dondu", Vector3.Distance(O.oyuncu.position, kuru) < 3, O.oyuncu.position.ToString("F1"));
        yield return Yuru("kaptan2", G.kaptan.position, 2.2f); yield return Konus("kaptan2", "t12_kabul"); Kontrol("asama gemiye bin", G.asama == GorevYoneticisi.Asama.GemiyeBin);
        yield return Yuru("gemi", G.gemi.position, 1.5f); yield return Cek("t13_gemi"); SesYaz("gemi yani"); Kontrol("gemi butonu", O.butonYazisi.text == "Gemiye Bin" && O.buton.gameObject.activeSelf); yield return Bas(Yer(O.buton)); for (float q = Time.time; Time.time - q < 4.2f;) { SesOlc(); yield return null; } SesYaz("duduk"); yield return Cek("t14_uyan"); for (float q = Time.time; UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Liman" && Time.time - q < 10;) yield return null; Kontrol("ada bitince liman acildi", UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Liman"); yield return Bekle(1.5f); yield return Cek("t15_liman"); yield break;
        float f0 = Time.time; int k0 = Time.frameCount; yield return Bekle(2); Yaz($"fps ~{(Time.frameCount - k0) / (Time.time - f0):F0}"); NavMesh.RemoveNavMeshData(nav);
    }
}
