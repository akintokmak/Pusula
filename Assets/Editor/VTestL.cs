using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UIElements;
using TP = UnityEngine.InputSystem.TouchPhase;

[InitializeOnLoad]
static class VTestL
{
    static bool tekerCekildi;
    const string D = @"D:\AkinOs\scratch\kopru\"; static Touchscreen ekran; static readonly Stack<IEnumerator> yigin = new(); static int sonKare; static float bas;
    static VTestL() { EditorApplication.playModeStateChanged += d => { if (d == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("vtestL", false)) Basla(); }; }
    public static string Kisa() { SessionState.SetBool("vkisaL", true); return Calistir(); }
    public static string Tam() { SessionState.SetBool("vkisaL", false); return Calistir(); }
    public static string Calistir() { File.WriteAllText(D + "test.txt", ""); SessionState.SetBool("vtestL", true); EditorApplication.isPlaying = true; return "play"; }
    static void Yaz(string s) => File.AppendAllText(D + "test.txt", $"[{Time.time - bas:F1}] {s}\n");
    static void Kontrol(string ad, bool ok, string ek = "") => Yaz((ok ? "GECTI " : "KALDI ") + ad + " " + ek);
    static void Basla()
    {
        SessionState.SetBool("vtestL", false); bas = Time.time; Application.runInBackground = true; InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        if (Keyboard.current != null) InputSystem.DisableDevice(Keyboard.current); ekran = InputSystem.AddDevice<Touchscreen>(); Application.logMessageReceived += Log; Application.focusChanged += Odak; InputSystem.onDeviceChange += Aygit; yigin.Clear(); yigin.Push(Senaryo()); EditorApplication.update += Tik;
    }
    static int hata; static void Log(string m, string s, LogType t) { if (m.StartsWith("RuntimeNavMesh")) return; if (t is LogType.Exception or LogType.Error && hata++ < 8) Yaz("KONSOL " + t + ": " + m + " @ " + s.Split('\n').FirstOrDefault(x => x.Contains("Assets/"))); }
    static void Tik()
    {
        if (!EditorApplication.isPlaying) { EditorApplication.update -= Tik; return; }
        if (Time.frameCount == sonKare) return; sonKare = Time.frameCount;
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Liman") Izle();
        try { var e = yigin.Peek(); if (!e.MoveNext()) { yigin.Pop(); if (yigin.Count == 0) Bitir(); } else if (e.Current is IEnumerator y) yigin.Push(y); }
        catch (System.Exception x) { Yaz("TEST HATASI " + x); Bitir(); }
    }
    static void Bitir() { EditorApplication.update -= Tik; Application.logMessageReceived -= Log; Application.focusChanged -= Odak; InputSystem.onDeviceChange -= Aygit; Yaz("BITTI hata=" + hata); if (Keyboard.current != null) InputSystem.EnableDevice(Keyboard.current); if (ekran != null) InputSystem.RemoveDevice(ekran); InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices; InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.PointersAndKeyboardsRespectGameViewFocus; EditorApplication.isPlaying = false; }

    static float En => Camera.main.pixelWidth; static float Boy => Camera.main.pixelHeight;
    static void Odak(bool o) => Yaz("  (odak degisti: " + o + ")");
    static void Aygit(InputDevice d, InputDeviceChange c) { if (d == ekran) Yaz("  (dokunmatik aygit: " + c + ")"); }
    static LimanYoneticisi G => (LimanYoneticisi)GorevTemeli.Ornek; static OyuncuEtkilesim O => Object.FindAnyObjectByType<OyuncuEtkilesim>();
    static void Dok(int id, TP f, Vector2 p) => InputSystem.QueueStateEvent(ekran, new TouchState { touchId = id, phase = f, position = p, pressure = 1 });
    static IEnumerator Bekle(float s) { float t = Time.time; while (Time.time - t < s) yield return null; }
    static IEnumerator Bas(Vector2 p) { Dok(5, TP.Began, p); for (int i = 0; i < 4; i++) yield return null; Dok(5, TP.Ended, p); for (int i = 0; i < 4; i++) yield return null; }
    static Vector2 Yer(Component c) { var k = new Vector3[4]; ((RectTransform)c.transform).GetWorldCorners(k); return (k[0] + k[2]) / 2; }
    static IEnumerator Cek(string ad) { yield return null; ScreenCapture.CaptureScreenshot(D + ad + ".png"); for (int i = 0; i < 4; i++) yield return null; }
    static (Vector2 m, float r) Oge(string ad)
    { var kok = O.joystick.rootVisualElement; float o = Boy / kok.panel.visualTree.layout.height;
      // yüzen joystick: sol alanın alt kısmına basılır; bakış: sağ alanın ortası
      if (ad == "JoystickMove" || ad == "JoystickLook") { var z = kok.Q<VisualElement>(ad == "JoystickMove" ? "MoveZone" : "LookZone").worldBound; var n = ad == "JoystickMove" ? new Vector2(z.x + z.width * .35f, z.y + z.height * .7f) : new Vector2(z.x + z.width * .5f, z.y + z.height * .45f); return (new Vector2(n.x * o, Boy - n.y * o), 150 * StarterAssets.TouchscreenInput.TusOlcegi * o); }
      var e = kok.Q<VisualElement>(ad); var b = e.worldBound; return (new Vector2(b.center.x * o, Boy - b.center.y * o), b.width * o / 2); }
    static float sesTepe, sesKare; static int sesN; static readonly float[] tam = new float[1024];
    static void SesOlc() { for (int c = 0; c < 2; c++) { AudioListener.GetOutputData(tam, c); foreach (var q in tam) { sesTepe = Mathf.Max(sesTepe, Mathf.Abs(q)); sesKare += q * q; sesN++; } } }
    static void SesYaz(string ad) { Yaz($"  ses [{ad}] rms {Mathf.Sqrt(sesKare / Mathf.Max(1, sesN)):F4} tepe {sesTepe:F3}"); sesTepe = sesKare = sesN = 0; }
    static IcMekanKamerasi Km => G.kameralar; static Vector3 Yer0 => O.oyuncu.position; static bool Gizli => Km.govde[0].shadowCastingMode == UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly; static string Buton => O.buton.gameObject.activeSelf ? O.butonYazisi.text : "yok";
    static bool kos;
    static IEnumerator Yuru(string ad, float dur, bool bekle, params Vector3[] yol)
    {
        float bt = Time.time, tk = bt, mesafe = 0; var son = Yer0; var once = son; int i = 0; var j = Oge("JoystickMove"); Dok(1, TP.Began, j.m); yield return null; var sp = Oge("ButtonSprint"); if (kos) { Dok(2, TP.Began, sp.m); yield return null; }
        while (i < yol.Length && Time.time - bt < 90)
        {
            var y = Yer0; mesafe += Vector3.Distance(y, once); once = y; var d = yol[i] - y; d.y = 0; if (d.magnitude < (i == yol.Length - 1 ? dur : .6f)) { i++; continue; } if (Vector3.Distance(y, son) > .3f) { son = y; tk = Time.time; } if (Time.time - tk > 2.5f) break;
            d = Quaternion.Euler(0, -Camera.main.transform.eulerAngles.y, 0) * d.normalized; Dok(1, TP.Moved, j.m + new Vector2(d.x, d.z) * j.r * .95f + Vector2.right * (Time.frameCount % 2)); yield return null;
        }
        if (kos) Dok(2, TP.Ended, sp.m); Dok(1, TP.Ended, j.m); yield return Bekle(.5f); bool ok = i == yol.Length; Kontrol(ad, ok == bekle, $"{mesafe:F1} m, {Time.time - bt:F1} sn, yer {Yer0:F2}, icerde={Km.Iceride} buton={Buton} kam uzaklik {Vector3.Distance(Camera.main.transform.position, Yer0 + Vector3.up * 1.58f):F2}");
    }
    // Sağ alanda parmak kaydırarak kamerayı istenen yöne çevirir (kaydırma bakışı)
    static IEnumerator Cevir(float yon, float egim = 0)
    {
        var l = Oge("JoystickLook"); float o = l.r / (150 * StarterAssets.TouchscreenInput.TusOlcegi); var p = l.m; Dok(3, TP.Began, p); yield return null;
        for (float q = Time.time; Time.time - q < 6;)
        {
            float f = Mathf.DeltaAngle(Camera.main.transform.eulerAngles.y, yon), g = Mathf.DeltaAngle(Camera.main.transform.eulerAngles.x, egim); if (Mathf.Abs(f) < 3 && Mathf.Abs(g) < 3) break;
            p += new Vector2(Mathf.Clamp(f, -6, 6), -Mathf.Clamp(g, -6, 6)) / 0.22f * o;
            if (Mathf.Abs(p.x - l.m.x) > l.r * 2.2f || Mathf.Abs(p.y - l.m.y) > l.r * 1.6f) { Dok(3, TP.Ended, p); yield return null; p = l.m; Dok(3, TP.Began, p); yield return null; continue; }
            Dok(3, TP.Moved, p); yield return null;
        }
        Dok(3, TP.Ended, p); yield return Bekle(.4f);
    }
    static IEnumerator Gec(string resim) { int n = 0; while (G.konusma.Acik && n < 20) { yield return Bekle(.35f); if (n % 2 == 0) Yaz($"  {G.konusma.isimYazisi.text}: {G.konusma.sozYazisi.text}"); yield return Bas(new Vector2(En * .5f, Boy * .6f)); if (n % 2 == 0) yield return Cek(resim + n / 2); yield return Bas(new Vector2(En * .5f, Boy * .6f)); n += 2; } }
    static bool Dur(string d) => G.oyuncuAnimator.GetCurrentAnimatorStateInfo(0).IsName(d) || G.oyuncuAnimator.GetNextAnimatorStateInfo(0).IsName(d);
    static float izle; static int izN; static Transform ky, fy; static int yuk = -1;
    static void Izle()
    {
        var ka = G.kamyon; if (!ka || !ka.gameObject.activeSelf) return;
        if (ka.Yanasti && !tekerCekildi) { tekerCekildi = true; var tr = ka.transform; var on = tr.position + tr.forward * 6.7f + Vector3.up * .6f; var arka = tr.position + Vector3.up * .6f; VEv.Sayfa("L_teker", 2, 700, 450, new[] { (on - tr.right * 4.5f + Vector3.up * .6f + tr.forward * 1.5f, on, 45f), (on + tr.right * 4.5f + Vector3.up * .6f + tr.forward * 1.5f, on, 45f), (arka - tr.right * 4.5f + Vector3.up * .6f, arka, 45f), (tr.position + tr.forward * 14 + Vector3.up * 2.5f, on, 45f) }); Yaz("  (kamyon yanasti, teker resmi)"); } var fo = Object.FindAnyObjectByType<Forklift>(); if (fo.Yuklenen != yuk) { yuk = fo.Yuklenen; Yaz($"  (forklift yuklenen {yuk}, forklift {fo.transform.position:F1}, kamyon {ka.transform.position:F1} hiz {ka.arac.Hiz:F1})"); }
        if (Time.time - izle < 3 || izN > 110) return; izle = Time.time; var a = ka.Yanasti ? new Vector3(25, 4.2f, 181) : new Vector3(58, 9, 196); var h = ka.Yanasti ? fo.transform.position + new Vector3(-2, .8f, 0) : ka.transform.position + Vector3.up; VEv.Sayfa($"iz/K_{izN++:D3}", 1, 480, 300, (a, h, ka.Yanasti ? 62 : 50));
    }
    static IEnumerator Muhurle(int no, string resim)
    {
        Kontrol($"muhur {no} butonu", Buton == "Mühürle", Buton); yield return Bas(Yer(O.buton)); yield return Bekle(1.4f); yield return Cek(resim + "a"); yield return Bekle(1.2f); yield return Cek(resim + "b"); for (float q = Time.time; G.Mesgul && Time.time - q < 9;) yield return null; Kontrol($"konteyner {no} muhurlendi, isaret bekliyor", G.muhurlenen == no && G.liste.Isaretlenen == no - 1 && Buton != "Mühürle" && G.liste.uyariNoktasi.activeSelf, $"'{G.gorevYazisi.text.Replace("\n", " | ")}' kapaklar acik={G.konteynerler[no - 1].kapaklar.Any(k => k.Acik)}"); yield return Bekle(.4f); yield return Cek(resim + "c");
        Kontrol("liste butonu", G.liste.acButonu.gameObject.activeSelf); yield return Bas(Yer(G.liste.acButonu)); yield return Bekle(.4f); yield return Bas(Yer(G.liste.kutular[no - 1])); yield return Bekle(no == 3 ? 1.8f : .6f); Kontrol($"satir {no} isaretlendi", G.liste.Isaretlenen == no && !G.liste.uyariNoktasi.activeSelf, G.liste.ipucuYazisi.text); yield return Cek(resim + "d");
        if (no == 3) { Kontrol("imza bekliyor, kendiliginden atilmadi", !G.liste.Imzali && !G.liste.Tamam, G.liste.ipucuYazisi.text); yield return Bekle(.5f); yield return Cek(resim + "i0"); yield return Bas(Yer(G.liste.imzaButonu)); yield return Bekle(1.2f); Kontrol("imzalandi", G.liste.Imzali && G.liste.Tamam, G.liste.ipucuYazisi.text); yield return Cek(resim + "i1"); } yield return Bas(Yer(G.liste.kapatButonu)); yield return Bekle(.5f); Kontrol("liste kapandi", !G.liste.Acik, G.gorevYazisi.text.Replace("\n", " | "));
    }
    static IEnumerator Senaryo()
    {
        Directory.CreateDirectory(D + "iz"); foreach (var f in Directory.GetFiles(D, "L_*.png").Concat(Directory.GetFiles(D + "iz", "K_*.png"))) File.Delete(f); izN = 0; izle = 0; yuk = -1; kos = false; var hull = G.gemi.parcalar.First(p => p.name.StartsWith("SM_Veh_ContainerShip_01_Scene")); int kayitN = 0; Yaz($"ekran {En}x{Boy}");
        while (!G.konusma.Acik && Time.time - bas < 25) yield return null; yield return Gec("L_1konus"); for (float q = Time.time; G.Mesgul && Time.time - q < 8;) yield return null; yield return Bekle(1); Kontrol("FPS basladi", Km.Iceride && Gizli, $"{G.asama} saat {Object.FindAnyObjectByType<OyunSaati>().yazi.text}"); yield return Cek("L_2fps");
        yield return Yuru("kapiya yurudu", .3f, true, new Vector3(58.6f, 0, 175.6f), new Vector3(59.4f, 0, 176.1f)); yield return Cevir(0); Kontrol("kapi butonu", Buton == "Kapıyı aç", Buton); yield return Cek("L_2kapi"); yield return Bas(Yer(O.buton)); yield return Bekle(1.4f); yield return Yuru("disari cikti", .2f, true, new Vector3(59.4f, 0, 179.6f)); yield return Bekle(1); Kontrol("TPS, asama amir", !Km.Iceride && G.asama == LimanYoneticisi.Asama.AmirleKonus); yield return Cek("L_3tps");
        Kontrol("kamyon henuz yok", !G.kamyon.gameObject.activeSelf); yield return Yuru("amire gitti", 2, true, G.amir.position); yield return Bas(Yer(O.buton)); yield return Bekle(.8f); yield return Gec("L_4amir"); yield return Bekle(1); yield return Cek("L_4uzat"); yield return Bekle(.5f); yield return Cek("L_4uzat2"); for (float q = Time.time; !G.liste.Acik && Time.time - q < 8;) yield return null; Kontrol("liste elde ve acildi", G.liste.Acik && G.kagit.EveElinde); yield return Bekle(.3f); yield return Cek("L_4liste"); yield return Bas(Yer(G.liste.kutular[0])); yield return Bekle(.4f); Kontrol("muhursuz isaretlenmiyor", G.liste.Isaretlenen == 0, G.liste.ipucuYazisi.text); yield return Bas(Yer(G.liste.kapatButonu)); yield return Bekle(.5f); Kontrol("onay animasyonu", Dur("Onay"), G.asama.ToString()); yield return Cek("L_4onay"); for (float q = Time.time; G.Mesgul && Time.time - q < 6;) yield return null; Kontrol("muhurleme basladi, kamyon yolda", G.asama == LimanYoneticisi.Asama.Muhurle && G.kamyon.gameObject.activeSelf, G.gorevYazisi.text); yield return Cevir(170, 8); yield return Cek("L_4yol");
        kos = true; yield return Yuru("soforun yanina", .4f, true, new Vector3(50, 0, 184.5f), new Vector3(31.8f, 0, 182.2f)); yield return Cevir(265, 8); Kontrol("selam butonu", Buton == "Selam ver", Buton); yield return Bas(Yer(O.buton)); yield return Bekle(1.6f); var sof = GameObject.Find("Sofor").GetComponentInChildren<Animator>(); Kontrol("ikisi de selamlasti", Dur("Selam") && sof.GetCurrentAnimatorStateInfo(1).IsName("Selam"), G.bildirimYazisi.text); yield return Cek("L_5selam"); for (float q = Time.time; G.Mesgul && Time.time - q < 6;) yield return null; Kontrol("selam bitti, sofor ise dondu", !G.Mesgul && Dur("Idle Walk Run Blend") && (sof.GetCurrentAnimatorStateInfo(1).IsName("Bos") || sof.GetNextAnimatorStateInfo(1).IsName("Bos")));
        yield return Yuru("konteyner 1", .3f, true, new Vector3(38, 0, 187), new Vector3(38.6f, 0, 193.6f)); yield return Cevir(270, 8); yield return Cek("L_6kont1"); yield return Muhurle(1, "L_6m1");
        yield return Yuru("olcucuye", .4f, true, new Vector3(45.6f, 0, 193.2f)); yield return Cevir(90, 8); yield return Bas(Yer(O.buton)); yield return Bekle(1.5f); Kontrol("olcucu cevap verdi", G.bildirimYazisi.text.Contains("Ölçücü"), G.bildirimYazisi.text); yield return Cek("L_6olcucu"); for (float q = Time.time; G.Mesgul && Time.time - q < 6;) yield return null;
        yield return Yuru("konteyner 2", .3f, true, new Vector3(39, 0, 197), new Vector3(20, 0, 197), new Vector3(-9, 0, 197), new Vector3(-11.6f, 0, 193.4f)); yield return Cevir(270, 8); yield return Cek("L_7kont2"); yield return Muhurle(2, "L_7m2");
        yield return Yuru("konteyner 3", .4f, true, new Vector3(-11, 0, 190.5f), new Vector3(-60, 0, 190.5f), new Vector3(-95, 0, 192), new Vector3(-106, 0, 206), new Vector3(-111, 0, 213), new Vector3(-111, 0, 229), new Vector3(-107.5f, 0, 229.6f)); yield return Cevir(173, 8); Kontrol("pusula alinmadan muhurlenemez", Buton == "yok", $"{Buton} '{G.bildirimYazisi.text}'"); yield return Cek("L_8kont3");
        kos = false; yield return Yuru("icine girdi", .3f, true, new Vector3(-107.1f, 0, 226), new Vector3(-106.85f, 0, 223)); yield return Cek("L_8icinde"); Kontrol("pusula butonu", Buton == "Pusulayı al", Buton); yield return Bas(Yer(O.buton)); yield return Bekle(1.8f); yield return Cek("L_8alirken"); for (float q = Time.time; !G.konusma.Acik && Time.time - q < 9;) yield return null; Kontrol("pusula bulundu", G.pusulaBulundu && G.pusulaGostergesi.gameObject.activeSelf); yield return Gec("L_8pusula");
        yield return Bekle(.5f); yield return Yuru("disari", .3f, true, new Vector3(-107.1f, 0, 226), new Vector3(-107.5f, 0, 229)); yield return Cevir(173, 8); yield return Muhurle(3, "L_9m3"); Kontrol("asama teslim", G.asama == LimanYoneticisi.Asama.TeslimEt);
        kos = true; yield return Yuru("yuk sorumlusuna", .4f, true, new Vector3(-111, 0, 227), new Vector3(-111, 0, 213), new Vector3(-102, 0, 206), new Vector3(-94, 0, 204.4f)); yield return Cevir(100, 6); Kontrol("konus butonu", Buton == "Konuş", Buton); yield return Cek("L_A0"); yield return Bas(Yer(O.buton)); yield return Bekle(.6f); yield return Gec("L_A1teslim"); yield return Bekle(1.2f); yield return Cek("L_A1verirken"); for (float q = Time.time; !G.konusma.Acik && Time.time - q < 6;) yield return null; yield return Gec("L_A2teslim"); Kontrol("liste yuk sorumlusunda", G.kagit.transform.IsChildOf(G.yukSorumlusu)); Kontrol("asama pusulayi izle", G.asama == LimanYoneticisi.Asama.PusulayiIzle, G.gorevYazisi.text); yield return Cevir(250, 6); yield return Bekle(1.5f);
        { var pg = G.pusulaGostergesi; var f = G.eskiGemi.position - Yer0; float bek = Mathf.DeltaAngle(Camera.main.transform.eulerAngles.y, Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg); Kontrol("ibre eski gemiyi gosteriyor", Mathf.Abs(Mathf.DeltaAngle(-pg.ibre.localEulerAngles.z, bek)) < 6, $"ibre {-pg.ibre.localEulerAngles.z:F0} beklenen {bek:F0}"); } yield return Cek("L_B1pusula");
        { var fo = Object.FindAnyObjectByType<Forklift>(); for (float q = Time.time; (fo.Yuklenen < 3 || fo.arac.Hiz > 0 || Vector3.Distance(fo.transform.position, new Vector3(29.2f, 0, 181.6f)) > .5f) && Time.time - q < 260;) yield return null; yield return Bekle(3); Kontrol("forklift isi bitti, yerine dondu", fo.Yuklenen == 3 && Vector3.Distance(fo.transform.position, new Vector3(29.2f, 0, 181.6f)) < .5f && G.kamyon.kapaklar.All(k => !k.Acik), $"{Time.time - bas:F0}. sn, {fo.transform.position:F1}"); }
        yield return Yuru("eski gemiye", .5f, true, new Vector3(-104, 0, 205), new Vector3(-116.5f, 0, 203.4f), new Vector3(-140, 0, 203.2f), new Vector3(-163.5f, 0, 203.5f), G.eskiGemi.position + (G.eskiGemi.position - G.sonKaptan.position).normalized * 0.4f); Kontrol("son buton", Buton == "Pusulaya bak", Buton); float f0 = Time.realtimeSinceStartup; int k0 = Time.frameCount; yield return Bekle(2); Yaz($"fps ~{(Time.frameCount - k0) / (Time.realtimeSinceStartup - f0):F0}, ucgen {UnityStats.triangles} cizim {UnityStats.batches} setpass {UnityStats.setPassCalls}"); yield return Bas(Yer(O.buton)); yield return Bekle(2.4f); yield return Cek("L_C1son"); for (float q = Time.time; !G.konusma.Acik && Time.time - q < 5;) yield return null; yield return Gec("L_C2son"); for (float q = Time.time; !(G.jenerik && G.jenerik.panel.activeSelf) && Time.time - q < 14;) yield return null; Kontrol("jenerik basladi", G.jenerik && G.jenerik.panel.activeSelf); yield return Bekle(3f); yield return Cek("L_D_jenerik1"); yield return Bekle(5f); yield return Cek("L_D_jenerik2"); yield return Bas(new Vector2(En * .5f, Boy * .5f));
        for (float q = Time.time; !G.bitisPaneli.activeSelf && Time.time - q < 40;) yield return null; yield return Bekle(.4f); Kontrol("bitis ekrani", G.bitisPaneli.activeSelf); yield return Cek("L_D_bitis");
        yield return Bas(Yer(G.tekrarButonu)); yield return Bekle(1.5f); Kontrol("bastan oyna giris ekranini acti", UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Giris"); yield return Cek("L_E_ad"); yield return Bekle(4); yield return Cek("L_E_ada");
    }
}
