# 🧭 Pusula

[![Unity Version](https://img.shields.io/badge/Unity-6000.3-black.svg?logo=unity)](#)
[![Language](https://img.shields.io/badge/Language-C%23-blue.svg)](#)
[![Platform](https://img.shields.io/badge/Platform-Android-3DDC84.svg?logo=android&logoColor=white)](#)
[![Download APK](https://img.shields.io/badge/Download-APK-2EA44F.svg?logo=github&logoColor=white)](https://github.com/akintokmak/Pusula/releases/latest/download/Pusula.apk)

![Pusula](Docs/kapak.jpg)

*Scroll down for the Turkish version. / Türkçe versiyonu için aşağı kaydırın.*

## 📖 About The Project
**Pusula** ("Compass") is a two-scene third-person mobile adventure developed as the final project of the *Virtual and Augmented Reality* course in Computer Engineering. It is built with Unity 6 (URP) and C# and played with touch controls on Android.

### 📜 Story
> *A pirate captain's night, a drunk sailor's fists, and an old compass that does not point north.*
> *Eve wakes up at dawn in a busy container port, far away from the island. Her shift has already started: three containers have to be sealed before the ship leaves.*
> *But at the bottom of the last container lies the very same compass.*
> *"It doesn't show the north. It shows the place that is waiting for you."*

## ✨ Features
* **Two connected scenes:** a moonlit pirate island (night) and a working container port (morning). Every task on the island has a counterpart in the port.
* **Task and dialogue system:** a shared task base, typed dialogue boxes, a context button (Talk / Take / Inspect) and a task panel used by both scenes.
* **Pirate fist fight:** health bars, dodge and punch timing, hit reactions and a knock-out at the end.
* **Port shift:** a paper checklist the player ticks by hand, container sealing, a docking cargo ship, a forklift and workers with their own routines.
* **Mobile UI:** virtual joystick and look area, minimap, in-game clock, compass indicator, intro video, settings menu (music, sound, graphics) and scrolling credits.

## 🎮 Controls

| Input | Action |
| :--- | :--- |
| Left joystick | Move |
| Drag on the right side | Look around |
| Run / Jump buttons | Run / Jump |
| Context button | Talk / Take / Inspect |
| `VUR` / `BLOK` | Punch / Block (fight) |
| ⚙️ | Settings |

## 📸 Screenshots

| Pirate island | Port |
| :---: | :---: |
| ![](Docs/ada.jpg) | ![](Docs/kontrol-listesi.jpg) |
| ![](Docs/kaptan.jpg) | ![](Docs/liman.jpg) |
| ![](Docs/harita.jpg) | ![](Docs/pusula.jpg) |
| ![](Docs/kavga.jpg) | ![](Docs/son.jpg) |

## 🚀 Installation & How to Play

📥 **[Download Pusula.apk](https://github.com/akintokmak/Pusula/releases/latest/download/Pusula.apk)** (Android, ~700 MB)

1. Download `Pusula.apk` from the link above or from the **[Releases](https://github.com/akintokmak/Pusula/releases)** tab.
2. Open it on your Android phone and allow installing from unknown sources if asked.
3. Start the game, put on headphones and follow the compass.

## 🛠️ Opening the Project
This repository contains the game's own code, scenes, UI and settings. Third-party assets are **not** included because their licenses do not allow redistribution in a public repository. To open the project in Unity 6000.3, add them under `Assets/`:

* **Starter Assets – Third Person** (Unity, Asset Store) → `Assets/Starter Assets`
* **Pirate character pack** (Unity Asset Store) → `Assets/Pirate`
* **Mixamo** characters and animations (Adobe) → `Assets/Animations`
* Island and port models from Sketchfab and the Unity Asset Store → `Assets/Materials/IslandModels`, `Assets/Materials/LimanModels`, `Assets/Materials/28-portbase`, `Assets/Vize`
* Sound effects from Freesound.org → `Assets/Sesler`

Without them the scripts compile, but the scenes show missing models and sounds.

## 🙏 Credits
* **Characters and animations:** Mixamo (Adobe), Pirate character pack (Unity Asset Store), Starter Assets – Third Person (Unity)
* **Port crew (Sketchfab, CC BY 4.0):** Female and Male Ramp Worker – Swissport Academy · Pete – drifter33 · Worker talk animation – Bazsi1986 · Low-poly Construction workers – jungle_jim · KSB Worker – edouard77 · Construction Worker – Mmmighty_Atom · Forklift with Rig – danorzc
* **Environment:** pirate island and port models from Sketchfab and the Unity Asset Store
* **Sounds:** Freesound.org community
* **Intro video:** generated with Google Gemini
* **Fonts:** Oswald, Inter (SIL Open Font License)

---
---

# 🧭 Pusula

## 📖 Proje Hakkında
**Pusula**, Bilgisayar Mühendisliği *Sanal ve Artırılmış Gerçeklik* dersinin final projesi olarak geliştirilmiş, iki sahneli, üçüncü şahıs kameralı bir mobil macera oyunudur. Unity 6 (URP) ve C# ile yapıldı, Android'de dokunmatik kontrollerle oynanır.

### 📜 Hikâye
> *Bir korsan kaptanın gecesi, sarhoş bir denizcinin yumrukları ve kuzeyi göstermeyen eski bir pusula.*
> *Eve şafakta, adadan çok uzakta, kalabalık bir konteyner limanında uyanır. Vardiyası çoktan başlamıştır: gemi kalkmadan üç konteyner mühürlenmelidir.*
> *Ama son konteynerin dibinde aynı pusula durmaktadır.*
> *"Kuzeyi göstermez. Seni bekleyen yeri gösterir."*

## ✨ Özellikler
* **Birbirine bağlı iki sahne:** ay ışığında bir korsan adası (gece) ve çalışan bir konteyner limanı (sabah). Adadaki her görevin limanda bir karşılığı var.
* **Görev ve konuşma sistemi:** iki sahnenin ortak kullandığı görev temeli, akan yazılı konuşma kutuları, bağlam butonu (Konuş / Al / İncele) ve görev paneli.
* **Korsanla yumruk kavgası:** can çubukları, savuşma ve vuruş zamanlaması, darbe tepkileri ve sonunda nakavt.
* **Liman vardiyası:** oyuncunun elle işaretlediği kâğıt kontrol listesi, konteyner mühürleme, rıhtıma yanaşan yük gemisi, forklift ve kendi işini yapan işçiler.
* **Mobil arayüz:** sanal joystick ve bakış alanı, mini harita, oyun saati, pusula göstergesi, giriş videosu, ayarlar menüsü (müzik, ses, grafik) ve kayan jenerik.

## 🎮 Kontroller

| Giriş | Eylem |
| :--- | :--- |
| Sol joystick | Yürü |
| Sağ tarafta sürükle | Etrafa bak |
| Koş / Zıpla butonları | Koş / Zıpla |
| Bağlam butonu | Konuş / Al / İncele |
| `VUR` / `BLOK` | Vur / Blokla (kavga) |
| ⚙️ | Ayarlar |

## 🚀 Kurulum ve Nasıl Oynanır

📥 **[Pusula.apk dosyasını indir](https://github.com/akintokmak/Pusula/releases/latest/download/Pusula.apk)** (Android, ~700 MB)

1. `Pusula.apk` dosyasını yukarıdaki linkten ya da **[Releases](https://github.com/akintokmak/Pusula/releases)** sekmesinden indirin.
2. Android telefonunuzda açın; sorulursa bilinmeyen kaynaklardan yüklemeye izin verin.
3. Oyunu başlatın, kulaklığınızı takın ve pusulayı takip edin.

## 🛠️ Projeyi Açmak
Bu depo oyunun kendi kodunu, sahnelerini, arayüzünü ve ayarlarını içerir. Üçüncü taraf içerikler lisansları herkese açık bir depoda yeniden dağıtıma izin vermediği için **eklenmedi**. Projeyi Unity 6000.3'te açmak için bunları `Assets/` altına ekleyin:

* **Starter Assets – Third Person** (Unity, Asset Store) → `Assets/Starter Assets`
* **Pirate karakter paketi** (Unity Asset Store) → `Assets/Pirate`
* **Mixamo** karakter ve animasyonları (Adobe) → `Assets/Animations`
* Sketchfab ve Unity Asset Store'dan ada ve liman modelleri → `Assets/Materials/IslandModels`, `Assets/Materials/LimanModels`, `Assets/Materials/28-portbase`, `Assets/Vize`
* Freesound.org ses efektleri → `Assets/Sesler`

Bunlar olmadan kodlar derlenir, ama sahnelerde modeller ve sesler eksik görünür.

## 🙏 Emeği Geçenler
* **Karakterler ve animasyonlar:** Mixamo (Adobe), Pirate karakter paketi (Unity Asset Store), Starter Assets – Third Person (Unity)
* **Liman kadrosu (Sketchfab, CC BY 4.0):** yukarıdaki İngilizce listeyle aynı
* **Çevre:** Sketchfab ve Unity Asset Store'dan korsan adası ve liman modelleri
* **Sesler:** Freesound.org topluluğu
* **Giriş videosu:** Google Gemini ile üretildi
* **Yazı tipleri:** Oswald, Inter (SIL Open Font License)
