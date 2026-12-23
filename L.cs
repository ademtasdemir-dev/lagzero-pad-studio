using System;
using System.Collections.Generic;
using System.Linq;

namespace PadStudio
{
    /// <summary>Texte: Schlüssel | Deutsch | Türkisch | Englisch</summary>
    public static class L
    {
        public static readonly string[] Codes = { "de", "tr", "en" };
        public static readonly string[] Names = { "Deutsch", "Türkçe", "English" };
        public static string Cur = "de";
        public static string T(string k)
        {
            string[] v; if (!D.TryGetValue(k, out v)) return "[" + k + "]";
            return v[Math.Max(0, Array.IndexOf(Codes, Cur))];
        }
        public static readonly Dictionary<string, string[]> D = Raw.Split('\n').Select(x => x.Trim()).Where(x => x.Contains("|"))
            .Select(x => x.Split('|')).ToDictionary(x => x[0].Trim(), x => x.Skip(1).Select(y => y.Trim().Replace("\\n", "\n")).ToArray());

        const string Raw = """
nav_map | Belegung | Atamalar | Mapping
nav_pad | Pad | Pad | Pad
nav_disp | Display | Ekran | Display
nav_led | LEDs | LED’ler | LEDs
nav_set | Einstellungen | Ayarlar | Settings
save_btn | Speichern | Kaydet | Save
save_all | Alles gespeichert, auch auf dem Pad. | Her şey kaydedildi, pad’de de. | Everything is saved, on the pad too.
save_wait | Wird auf das Pad übertragen … | Pad’e aktarılıyor … | Sending to the pad …
save_ok | Gespeichert und auf dem Pad geprüft. Das Pad zeigt jetzt dieses Profil. | Kaydedildi ve pad’de kontrol edildi. Pad şimdi bu profili gösteriyor. | Saved and checked on the pad. The pad now shows this profile.
save_bad | Speichern hat nicht geklappt | Kaydedilemedi | Saving did not work
save_off | Pad nicht verbunden. Nur auf dem PC gespeichert, das Pad bekommt es beim Anstecken. | Pad bağlı değil. Sadece bilgisayara kaydedildi, pad takılınca aktarılır. | Pad not connected. Saved on the PC only, the pad gets it when you plug it in.
save_pad | Gespeichert | Kaydedildi | Saved
vs_chip | Drehschritt: ± {0} % | Ses adımı: ± %{0} | Volume step: ± {0} %
vs_title | Lautstärke pro Dreh-Schritt | Her çevirme adımında ses | Volume per knob step
vs_d | Gilt überall, wo Tasten oder Knopf die Lautstärke ändern. 1, 5 und 10 % brauchen Pad Studio im Hintergrund. Ohne das Programm geht es in 2-%-Schritten von Windows, bei 5 und 10 % entsprechend mehrere. | Tuş veya düğmenin sesi değiştirdiği her yerde geçerli. %1, %5 ve %10 için arka planda Pad Studio gerekir. Program yoksa Windows’un %2’lik adımları kullanılır, %5 ve %10’da birkaç adım birden. | Applies wherever keys or knob change the volume. 1, 5 and 10 % need Pad Studio in the background. Without it, Windows’ own 2 % steps are used, several at once for 5 and 10 %.
nav_dev | Geräte | Cihazlar | Devices
d_clock | Uhr & Sensoren | Saat ve sensörler | Clock & sensors
v_title | Stil der Musik-Anzeige | Müzik göstergesi stili | Music display style
v_d | Gilt für alle Profile mit Audio-Visualisierung. Die Farbe kommt vom Profil. | Ses görselleştirmeli tüm profiller için geçerli. Renk profilden gelir. | Applies to all profiles with the audio visualiser. The colour comes from the profile.
v_0 | Welle | Dalga | Wave
v_1 | Feine Linien | İnce çizgiler | Fine lines
v_2 | Balken | Çubuklar | Bars
c_title | Uhr und Sensoren | Saat ve sensörler | Clock and sensors
c_d | Wechselt zwischen den angehakten Anzeigen. Pad Studio muss laufen, sonst zeigt das Pad seine einfache Uhr. | İşaretli ekranlar arasında geçiş yapar. Pad Studio açık olmalı, yoksa pad kendi sade saatini gösterir. | Switches between the ticked displays. Pad Studio must be running, otherwise the pad shows its plain clock.
c_s0 | Klappuhr | Kapaklı saat | Flip clock
c_s1 | Aurora | Aurora | Aurora
c_s2 | Neon | Neon | Neon
c_p1 | Uhr | Saat | Clock
c_p2 | CPU | CPU | CPU
c_p4 | Grafikkarte | Ekran kartı | Graphics card
c_p8 | RAM | RAM | RAM
c_p16 | Spiel: FPS und 1 % Low | Oyun: FPS ve %1 Low | Game: FPS and 1 % low
c_sec | Wechsel alle | Değişim aralığı | Switch every
c_seconds | Sekunden als Balken zeigen | Saniyeleri çubukla göster | Show seconds as a bar
hw_used | belegt | kullanımda | in use
hw_load | Last | Yük | Load
hw_frame | Bildzeit | Kare süresi | Frame time
hw_ok | HWiNFO ist verbunden: alle Werte verfügbar. FPS erscheint, sobald HWiNFO sie misst. | HWiNFO bağlı: tüm değerler hazır. HWiNFO ölçünce FPS görünür. | HWiNFO is connected: all values available. FPS appears as soon as HWiNFO measures it.
hw_no | Für CPU-Temperatur und FPS fehlt HWiNFO. Dort unter „Settings“ den Haken bei „Shared Memory Support“ setzen. In der kostenlosen Version schaltet er sich nach 12 Stunden wieder ab. Grafikkarte, Takt, Last und RAM gehen auch ohne. | CPU sıcaklığı ve FPS için HWiNFO gerekli. Orada „Settings“ altında „Shared Memory Support“ kutusunu işaretle. Ücretsiz sürümde 12 saat sonra kapanır. Ekran kartı, frekans, yük ve RAM onsuz da çalışır. | CPU temperature and FPS need HWiNFO. Tick “Shared Memory Support” under “Settings” there. In the free version it switches off again after 12 hours. Graphics card, clock, load and RAM work without it.
gif_title | GIF zuschneiden | GIF’i kırp | Crop GIF
gif_d | Links ziehen und zoomen. Rechts siehst du, wie es auf dem Pad aussieht. | Solda sürükle ve yakınlaştır. Sağda pad’deki görünümü var. | Drag and zoom on the left. The right side shows how it looks on the pad.
gif_prev | So sieht es auf dem Pad aus | Pad’de böyle görünür | How it looks on the pad
gif_start | Anfang | Başlangıç | Start
gif_len | Länge | Uzunluk | Length
gif_fps | Tempo | Akıcılık | Smoothness
gif_pps | Bilder/s | kare/sn | frames/s
gif_soft | Weichere Farbverläufe (braucht mehr Platz) | Daha yumuşak renk geçişleri (daha çok yer) | Smoother colour gradients (needs more space)
gif_auto | Automatisch passend | Otomatik sığdır | Fit automatically
gif_calc | Wird berechnet … | Hesaplanıyor … | Calculating …
gif_fits | Passt: braucht {0} von {1} freien Plätzen. | Sığıyor: {1} boş yerden {0} tanesi gerekli. | Fits: needs {0} of {1} free slots.
gif_big | Zu groß: braucht {0} Plätze, frei sind {1}. Kürzer machen oder andere Bilder löschen. | Çok büyük: {0} yer gerekli, {1} boş. Kısalt veya başka resimleri sil. | Too big: needs {0} slots, {1} are free. Make it shorter or delete other pictures.
gif_part | gehört zu\nGIF auf Platz {0} | {0}. yerdeki\nGIF’e ait | part of the\nGIF in slot {0}
gif_fw | Dafür braucht das Pad die Firmware 1.5. Bitte unter „Pad“ aktualisieren. | Bunun için pad’de yazılım 1.5 gerekli. „Pad“ sayfasından güncelle. | The pad needs firmware 1.5 for this. Please update it under “Pad”.
mk_btn | Animation erstellen … | Animasyon oluştur … | Create animation …
mk_title | Animation erstellen | Animasyon oluştur | Create animation
mk_d | Pad Studio zeichnet eine Animation, die in Dauerschleife läuft. | Pad Studio sürekli dönen bir animasyon çizer. | Pad Studio draws an animation that loops forever.
mk_logo | Symbol und Schriftzug | Simge ve yazı | Icon and lettering
mk_film | Filmklappe | Film klaketi | Clapperboard
mk_icon | Symbol von einem Programm auf diesem PC | Bu bilgisayardaki bir programın simgesi | Icon of a program on this PC
mk_none | Auf diesem PC nicht installiert | Bu bilgisayarda kurulu değil | Not installed on this PC
mk_file | Anderes Programm oder Bild … | Başka program veya resim … | Other program or picture …
mk_noicon | Ohne Symbol | Simgesiz | No icon
mk_t1 | Text | Yazı | Text
mk_t2 | Zweite Zeile (freiwillig) | İkinci satır (isteğe bağlı) | Second line (optional)
dv_title | Welche Geräte kann Pad Studio? | Pad Studio hangi cihazları destekler? | Which devices does Pad Studio support?
dv_d | Pad Studio soll mit der Zeit mehr Geräte können. Hier siehst du, was heute läuft und was als Nächstes möglich ist. | Pad Studio zamanla daha çok cihaz destekleyecek. Bugün çalışanlar ve sırada olabilecekler burada. | Pad Studio is meant to learn more devices over time. Here you see what works today and what is possible next.
dv_ok | Läuft | Çalışıyor | Works
dv_part | Teilweise | Kısmen | Partly
dv_plan | Geplant | Planlandı | Planned
dv_here | angeschlossen | bağlı | connected
dv_n1 | 3 Tasten, Knopf, Display, LEDs. Mit eigener LAGZERO-Firmware, alle Funktionen. | 3 tuş, düğme, ekran, LED. Kendi LAGZERO yazılımıyla tüm işlevler. | 3 keys, knob, display, LEDs. With its own LAGZERO firmware, all features.
dv_n2 | Günstige Pads mit 3 bis 16 Tasten und Knöpfen aus derselben Chip-Familie. Heute geht nur das Modell 1189:8890, die anderen brauchen eine Anpassung und ein Testgerät. | Aynı çip ailesinden 3–16 tuşlu ucuz padler. Bugün sadece 1189:8890 çalışır, diğerleri uyarlama ve test cihazı ister. | Cheap pads with 3 to 16 keys and knobs from the same chip family. Today only model 1189:8890 works, the others need adapting and a test device.
dv_n3 | Tasten mit Display. Das USB-Protokoll ist bekannt, die Firmware bleibt original. | Ekranlı tuşlar. USB protokolü biliniyor, yazılımı orijinal kalır. | Keys with displays. The USB protocol is known, the firmware stays original.
dv_n4 | 15 Display-Tasten. Es gibt offene Beschreibungen des Protokolls. | 15 ekranlı tuş. Protokolün açık anlatımları var. | 15 display keys. Open descriptions of the protocol exist.
dv_n5 | 6 Display-Tasten und 3 Knöpfe. Gleiche Familie wie oben. | 6 ekranlı tuş ve 3 düğme. Yukarıdakiyle aynı aile. | 6 display keys and 3 knobs. Same family as above.
dv_n6 | Offene Tastatur-Firmware für viele Selbstbau-Pads. | Birçok el yapımı pad için açık klavye yazılımı. | Open keyboard firmware for many self-built pads.
dv_more | Dein Gerät fehlt? | Cihazın yok mu? | Is your device missing?
dv_more_d | Schreib auf GitHub Name, Foto und USB-Nummer (VID und PID aus dem Geräte-Manager). | GitHub’a adını, fotoğrafını ve USB numarasını yaz (Aygıt Yöneticisi’nden VID ve PID). | Post the name, a photo and the USB number (VID and PID from Device Manager) on GitHub.
dv_ask | Gerät auf GitHub vorschlagen | GitHub’da cihaz öner | Suggest a device on GitHub
nav_keys | Kürzel | Kısayollar | Shortcuts
kb_menu | Doppelklick auf den Knopf öffnet das Profilmenü | Düğmeye çift basınca profil menüsü açılsın | Double press on the knob opens the profile menu
kb_menu_d | Im Menü: Taste 1 = zurück, Taste 3 = weiter, Taste 2 = OK. Schalte das hier aus, wenn du den Doppelklick lieber selbst belegen willst. Das gilt für alle Profile. | Menüde: tuş 1 = geri, tuş 3 = ileri, tuş 2 = tamam. Çift basışı kendin atamak istersen burayı kapat. Tüm profiller için geçerli. | In the menu: key 1 = back, key 3 = next, key 2 = OK. Switch this off if you would rather assign the double press yourself. Applies to all profiles.
kb_audio | Knopf halten macht die Tasten zu Audio-Tasten | Düğme basılıyken tuşlar müzik tuşu olsun | Holding the knob turns the keys into audio keys
kb_audio_d | Solange du hältst: Taste 1 = zurück, Taste 2 = Play/Pause, Taste 3 = weiter, Drehen = Lautstärke. Schalte das hier aus, wenn du das Halten lieber selbst belegen willst. Das gilt für alle Profile. | Basılı tuttuğun sürece: tuş 1 = önceki, tuş 2 = oynat/duraklat, tuş 3 = sonraki, çevirme = ses. Basılı tutmayı kendin atamak istersen burayı kapat. Tüm profiller için geçerli. | While you hold it: key 1 = previous, key 2 = play/pause, key 3 = next, turning = volume. Switch this off if you would rather assign holding yourself. Applies to all profiles.
sc_tasten | Tasten und Knopf | Tuşlar ve düğme | Keys and knob
sc_tasten_d | • Taste 1, 2, 3: machen, was du im Profil belegt hast.\n• Tasten doppelt drücken oder halten: eigene Belegung möglich.\n• Knopf einmal drücken: frei belegbar.\n• Knopf drehen: frei belegbar, meist leiser und lauter. | • Tuş 1, 2, 3: profilde ne atadıysan onu yapar.\n• Tuşlara çift basma veya basılı tutma: ayrıca atanabilir.\n• Düğmeye bir kez basma: serbestçe atanabilir.\n• Düğmeyi çevirme: serbestçe atanabilir, genelde ses. | • Key 1, 2, 3: do what you assigned in the profile.\n• Double press or hold a key: can have its own action.\n• Press the knob once: freely assignable.\n• Turn the knob: freely assignable, usually the volume.
sc_profilmenue | Profil wechseln: Doppelklick auf den Knopf | Profil değiştirme: düğmeye çift bas | Change profile: double press the knob
sc_profilmenue_d | • Taste 1: ein Profil zurück.\n• Taste 3: ein Profil weiter. Drehen geht auch.\n• Taste 2 oder Knopf: OK, das Profil ist aktiv.\n• Machst du 5 Sekunden nichts, wird das angezeigte Profil genommen. | • Tuş 1: önceki profil.\n• Tuş 3: sonraki profil. Çevirmek de olur.\n• Tuş 2 veya düğme: tamam, profil etkin.\n• 5 saniye bir şey yapmazsan gösterilen profil seçilir. | • Key 1: one profile back.\n• Key 3: one profile on. Turning works too.\n• Key 2 or the knob: OK, the profile is active.\n• Do nothing for 5 seconds and the profile shown is taken.
sc_audio | Musik steuern: Knopf gedrückt halten | Müzik: düğmeyi basılı tut | Control music: hold the knob
sc_audio_d | • Taste 1: voriger Titel.\n• Taste 2: Play / Pause.\n• Taste 3: nächster Titel.\n• Drehen: leiser und lauter.\n• Loslassen: Du bist wieder in deinem Profil. | • Tuş 1: önceki parça.\n• Tuş 2: oynat / duraklat.\n• Tuş 3: sonraki parça.\n• Çevir: ses kısık / açık.\n• Bırak: yine kendi profilindesin. | • Key 1: previous track.\n• Key 2: play / pause.\n• Key 3: next track.\n• Turn: volume down and up.\n• Let go: you are back in your profile.
sc_rettung | Rettung, falls nichts mehr geht | Hiçbir şey çalışmazsa: kurtarma | Rescue, if nothing works any more
sc_rettung_d | 1. USB-Kabel abziehen.\n2. Taste 1 und Taste 3 gedrückt halten.\n3. Kabel einstecken, noch 2 Sekunden halten.\n4. Oben auf „Pad“ gehen und die Firmware neu aufspielen. | 1. USB kablosunu çıkar.\n2. Tuş 1 ve tuş 3’ü basılı tut.\n3. Kabloyu tak, 2 saniye daha tut.\n4. Üstte „Pad“ sayfasına gir ve yazılımı yeniden yükle. | 1. Unplug the USB cable.\n2. Hold key 1 and key 3.\n3. Plug the cable in and keep holding for 2 seconds.\n4. Open “Pad” at the top and install the firmware again.
sc_all | Deine Tasten auf einen Blick | Tüm tuşların bir bakışta | All your keys at a glance
sc_all_d | So sind deine Profile gerade belegt. Ändern kannst du das unter „Belegung“. | Profillerin şu anda böyle ayarlı. „Atamalar“ sayfasından değiştirebilirsin. | This is how your profiles are set right now. Change it under “Mapping”.
nav_help | Hilfe | Yardım | Help
st_ready | Pad verbunden | Pad bağlı | Pad connected
st_setup | Pad verbunden – noch einrichten | Pad bağlı – kurulum gerekli | Pad connected – setup needed
st_missing | Kein Pad gefunden | Pad bulunamadı | No pad found
st_wrong | Anderes Pad-Modell | Farklı pad modeli | Different pad model
st_pause | Pausiert | Duraklatıldı | Paused
st_game | Pausiert: Spiel läuft | Duraklatıldı: oyun açık | Paused: game running
btn_pause | Pausieren | Duraklat | Pause
btn_resume | Fortsetzen | Devam et | Resume
profile | Profil | Profil | Profile
p_new | Neu | Yeni | New
p_copy | Kopieren | Kopyala | Duplicate
p_ren | Umbenennen | Yeniden adlandır | Rename
p_del | Löschen | Sil | Delete
p_name | Name des Profils | Profil adı | Profile name
p_del_q | Profil „{0}“ wirklich löschen? | „{0}“ profili silinsin mi? | Delete profile “{0}”?
p_last | Mindestens ein Profil muss bleiben. | En az bir profil kalmalı. | At least one profile must remain.
copy_suffix | Kopie | kopya | copy
apps | Automatisch aktiv bei diesen Programmen | Bu programlarda otomatik etkin | Automatically active in these programs
apps_add | Programm wählen | Program seç | Choose program
apps_hint | Leer lassen = nur von Hand auswählen | Boş = sadece elle seçilir | Empty = manual selection only
k1 | Taste 1 | Tuş 1 | Key 1
k2 | Taste 2 | Tuş 2 | Key 2
k3 | Taste 3 | Tuş 3 | Key 3
kl | Knopf nach links | Düğme sola | Knob left
kp | Knopf drücken | Düğmeye bas | Knob press
kr | Knopf nach rechts | Düğme sağa | Knob right
g_short | Kurz drücken | Kısa bas | Short press
g_double | Doppelt drücken | Çift bas | Double press
g_hold | Halten | Basılı tut | Hold
g_turn | Drehen | Çevir | Turn
pick | Klick links auf eine Taste oder den Knopf. | Solda bir tuşa veya düğmeye tıkla. | Click a key or the knob on the left.
what | Was soll passieren? | Ne olsun? | What should happen?
t_none | Nichts | Hiçbir şey | Nothing
t_keys | Tastenkombination / Makro | Tuş kombinasyonu / makro | Shortcut / macro
t_fkey | F-Taste (F1 bis F24) | F tuşu (F1–F24) | F key (F1 to F24)
fk_pick | Welche F-Taste? | Hangi F tuşu? | Which F key?
fk_secret | (geheim) | (gizli) | (hidden)
fk_mods | Zusätzlich gedrückt halten (freiwillig) | Birlikte basılı tut (isteğe bağlı) | Hold together with it (optional)
fk_hint | F13 bis F24 gibt es auf fast keiner Tastatur, darum kommen sie nichts in die Quere. So nutzt du sie: Im gewünschten Programm (z. B. OBS oder Discord) das Feld für das Tastenkürzel anklicken und dann diese Taste am Pad drücken. | F13–F24 neredeyse hiçbir klavyede yoktur, bu yüzden başka bir şeyle çakışmaz. Kullanımı: İstediğin programda (örn. OBS veya Discord) kısayol alanına tıkla, sonra pad’de bu tuşa bas. | Almost no keyboard has F13 to F24, so they never get in the way. How to use them: in the program you want (e.g. OBS or Discord), click the shortcut field, then press this key on the pad.
fk_hint12 | F1 bis F12 sind die normalen F-Tasten. Viele Programme benutzen sie schon selbst, zum Beispiel F5 zum Neuladen. | F1–F12 normal F tuşlarıdır. Birçok program bunları zaten kullanır, örneğin yenilemek için F5. | F1 to F12 are the normal F keys. Many programs already use them, for example F5 to reload.
t_text | Text einfügen | Metin yaz | Insert text
t_open | Programm, Ordner oder Webseite öffnen | Program, klasör veya web sitesi aç | Open program, folder or website
t_media | Medien & Lautstärke | Medya ve ses | Media & volume
t_appvol | Lautstärke eines Programms | Bir programın sesi | Volume of one program
t_mouse | Maus | Fare | Mouse
t_system | Windows & Pad Studio | Windows ve Pad Studio | Windows & Pad Studio
rec | Aufnehmen | Tuş kaydet | Record
rec_stop | Fertig | Bitti | Done
rec_on | Drück jetzt die Tasten … | Şimdi tuşlara bas … | Press the keys now …
add_wait | + Pause | + Bekleme | + Pause
clear | Leeren | Temizle | Clear
pause | Pause | Bekleme | Pause
presets | Fertige Kombinationen | Hazır kombinasyonlar | Ready-made shortcuts
pr_pick | Auswählen … | Seç … | Choose …
wait_q | Pause in Millisekunden (1000 = 1 Sekunde) | Bekleme, milisaniye (1000 = 1 saniye) | Pause in milliseconds (1000 = 1 second)
text_hint | Keine Passwörter eintragen – der Text wird unverschlüsselt gespeichert. | Şifre yazma – metin şifrelenmeden kaydedilir. | Do not enter passwords – the text is stored unencrypted.
open_hint | Pfad oder Adresse, z. B. youtube.com | Yol veya adres, örn. youtube.com | Path or address, e.g. youtube.com
file | Datei … | Dosya … | File …
folder | Ordner … | Klasör … | Folder …
appvol_hint | Programm (leer = das gerade benutzte) | Program (boş = şu an kullanılan) | Program (empty = the one in use)
test | Testen | Dene | Test
test_in | Test startet in 2 Sekunden … | Test 2 saniye içinde başlıyor … | Test starts in 2 seconds …
nohold | Hinweis: Mit „Doppelt“ reagiert „Kurz“ minimal später. | Not: „Çift“ açıkken „Kısa“ biraz geç tepki verir. | Note: with “Double” set, “Short” reacts slightly later.
play | Wiedergabe / Pause | Oynat / duraklat | Play / pause
next | Nächster Titel | Sonraki parça | Next track
prev | Vorheriger Titel | Önceki parça | Previous track
stop | Stopp | Durdur | Stop
volup | Lauter | Sesi aç | Volume up
voldown | Leiser | Sesi kıs | Volume down
mute | Ton aus / an | Sesi kapat / aç | Mute / unmute
av_up | Lauter | Sesi aç | Louder
av_down | Leiser | Sesi kıs | Quieter
av_mute | Stumm / laut | Sessiz / sesli | Mute / unmute
left | Linksklick | Sol tık | Left click
right | Rechtsklick | Sağ tık | Right click
middle | Mittelklick | Orta tık | Middle click
up | Nach oben scrollen | Yukarı kaydır | Scroll up
down | Nach unten scrollen | Aşağı kaydır | Scroll down
zoomin | Vergrößern (Zoom +) | Yakınlaştır (Zoom +) | Zoom in
zoomout | Verkleinern (Zoom −) | Uzaklaştır (Zoom −) | Zoom out
screenshot | Bildschirmausschnitt | Ekran alıntısı | Screen snip
lock | PC sperren | Bilgisayarı kilitle | Lock PC
dictate | Windows-Diktat | Windows dikte | Windows dictation
desktop | Desktop zeigen | Masaüstünü göster | Show desktop
taskview | Fensterübersicht | Görev görünümü | Task view
taskmgr | Task-Manager | Görev Yöneticisi | Task Manager
emoji | Emojis | Emojiler | Emojis
nextprofile | Nächstes Profil | Sonraki profil | Next profile
prevprofile | Vorheriges Profil | Önceki profil | Previous profile
pr_selall | Alles markieren | Tümünü seç | Select all
pr_copy | Kopieren | Kopyala | Copy
pr_cut | Ausschneiden | Kes | Cut
pr_paste | Einfügen | Yapıştır | Paste
pr_undo | Rückgängig | Geri al | Undo
pr_redo | Wiederholen | Yinele | Redo
pr_save | Speichern | Kaydet | Save
pr_find | Suchen | Bul | Find
pr_allcopy | Alles markieren + kopieren | Tümünü seç + kopyala | Select all + copy
pr_clip | Zwischenablage-Verlauf | Pano geçmişi | Clipboard history
pr_alttab | Fenster wechseln | Pencere değiştir | Switch window
pr_close | Fenster schließen | Pencereyi kapat | Close window
pr_newtab | Neuer Tab | Yeni sekme | New tab
pr_closetab | Tab schließen | Sekmeyi kapat | Close tab
pad_title | Dein Pad | Pad’in | Your pad
pad_setup | Pad einrichten | Pad’i kur | Set up pad
pad_setup_d | Einmal nötig. Danach steuert Pad Studio alle Tasten, mit Kurz, Doppelt, Halten und Profilen. Überschreibt nur Ebene 1 im Pad. | Bir kez gerekli. Sonra Pad Studio tüm tuşları yönetir: kısa, çift, basılı tutma ve profiller. Pad’de sadece 1. katman değişir. | Needed once. Pad Studio then controls all keys with short, double, hold and profiles. Only layer 1 on the pad is overwritten.
pad_direct | Direkt im Pad speichern | Doğrudan pad’e kaydet | Save directly to pad
pad_direct_d | Speichert „Kurz drücken“ des aktuellen Profils im Pad. Läuft dann an jedem PC ohne Programm, aber ohne Doppelt, Halten und Profile. | Geçerli profilin „Kısa bas“ atamalarını pad’e kaydeder. Her bilgisayarda programsız çalışır; çift, basılı tutma ve profiller olmaz. | Saves “Short press” of the current profile to the pad. Works on any PC without this program, but without double, hold and profiles.
pad_factory | Standard wiederherstellen | Standarda dön | Restore defaults
pad_factory_d | Alles markieren, Kopieren, Einfügen; Knopf scrollt. | Tümünü seç, kopyala, yapıştır; düğme kaydırır. | Select all, copy, paste; knob scrolls.
pad_info | Display, Ente und LEDs | Ekran, ördek ve LED’ler | Display, duck and LEDs
pad_info_d | Mit der Original-Firmware ist dafür kein Befehl bekannt. Mit der LAGZERO-Firmware oben stellst du alles frei ein. | Orijinal yazılımda bunun için bilinen bir komut yok. Yukarıdaki LAGZERO yazılımıyla hepsini ayarlarsın. | The original firmware has no known command for these. With the LAGZERO firmware above you can set everything.
direct_bad | Diese Belegungen gehen nur mit laufendem Programm: | Bu atamalar sadece program açıkken çalışır: | These assignments only work while the program runs:
direct_go | Die übrigen trotzdem speichern? Die genannten bleiben im Pad leer. | Diğerleri yine de kaydedilsin mi? Belirtilenler pad’de boş kalır. | Save the others anyway? The ones listed stay empty on the pad.
direct_ok | Gespeichert. Das Pad arbeitet jetzt ohne Pad Studio. | Kaydedildi. Pad artık Pad Studio olmadan çalışıyor. | Saved. The pad now works without Pad Studio.
factory_ok | Gesendet. Taste 1 = Alles markieren, Taste 2 = Kopieren, Taste 3 = Einfügen. | Gönderildi. Tuş 1 = Tümünü seç, Tuş 2 = Kopyala, Tuş 3 = Yapıştır. | Sent. Key 1 = select all, key 2 = copy, key 3 = paste.
wiz_1 | Drück jetzt nacheinander alles einmal: | Şimdi hepsine sırayla bir kez bas: | Now use each one once:
wiz_hold | Taste 1 eine Sekunde halten | Tuş 1’i bir saniye basılı tut | Hold key 1 for one second
wiz_ok | Alles erkannt – dein Pad ist fertig eingerichtet! | Hepsi algılandı – pad’in hazır! | Everything detected – your pad is ready!
wiz_none | Es kommt nichts an? Dann steht das Pad auf Szene 2 oder 3. Alle drei Tasten 3 Sekunden halten, mit dem Knopf Szene 1 wählen, Pad neu anstecken. | Hiçbir şey gelmiyor mu? Pad 2. veya 3. sahnede olabilir. Üç tuşu 3 saniye basılı tut, düğmeyle 1. sahneyi seç, pad’i yeniden tak. | Nothing arrives? The pad may be on scene 2 or 3. Hold all three keys for 3 seconds, choose scene 1 with the knob, then replug the pad.
wiz_later | Übernehmen | Uygula | Apply
err_missing | Kein Pad gefunden. Bitte per USB anstecken. | Pad bulunamadı. Lütfen USB ile bağla. | No pad found. Please connect it via USB.
err_wrong | Dieses Pad ist ein anderes Modell. Zur Sicherheit wird nichts geschrieben. | Bu farklı bir pad modeli. Güvenlik için hiçbir şey yazılmadı. | This pad is a different model. Nothing was written, to be safe.
err_open | Das Pad ist belegt. Bitte andere Pad-Programme schließen. | Pad başka programda açık. Lütfen diğer pad programlarını kapat. | The pad is in use. Please close other pad programs.
err_write | Das Pad hat den Befehl nicht angenommen. | Pad komutu kabul etmedi. | The pad did not accept the command.
s_lang | Sprache | Dil | Language
s_auto | Mit Windows starten | Windows ile başlat | Start with Windows
s_osd | Aktion kurz auf dem Bildschirm zeigen | İşlemi kısaca ekranda göster | Briefly show the action on screen
s_switch | Profil automatisch nach Programm wechseln | Profili programa göre otomatik değiştir | Switch profile automatically by program
s_game | In diesen Spielen automatisch pausieren | Bu oyunlarda otomatik duraklat | Pause automatically in these games
s_game_d | Makros können in Online-Spielen als Cheating gelten. Am sichersten: Pad Studio vor dem Spielen ganz beenden. | Makrolar online oyunlarda hile sayılabilir. En güvenlisi: oyundan önce Pad Studio’yu tamamen kapat. | Macros can count as cheating in online games. Safest: quit Pad Studio completely before playing.
s_double | Zeit für Doppelt | Çift basma süresi | Double press time
s_hold | Zeit für Halten | Basılı tutma süresi | Hold time
s_swap | Drehrichtung umkehren | Dönüş yönünü ters çevir | Reverse knob direction
s_backup | Sicherung | Yedek | Backup
s_export | Sicherung speichern | Yedeği kaydet | Save backup
s_import | Sicherung laden | Yedeği yükle | Load backup
s_reset | Alles zurücksetzen | Her şeyi sıfırla | Reset everything
s_reset_q | Alle Profile und Einstellungen auf Anfang setzen? | Tüm profiller ve ayarlar sıfırlansın mı? | Reset all profiles and settings?
imp_ok | Sicherung geladen. | Yedek yüklendi. | Backup loaded.
imp_bad | Diese Datei ist keine gültige Sicherung. | Bu dosya geçerli bir yedek değil. | This file is not a valid backup.
exp_ok | Sicherung gespeichert. | Yedek kaydedildi. | Backup saved.
help_h1 | So geht’s | Nasıl çalışır | How it works
help_1 | 1. Unter „Belegung“ links eine Taste oder den Knopf anklicken.\n2. Rechts wählen: Kurz, Doppelt oder Halten – und was passieren soll.\n3. Unter „Display“ und „LEDs“ stellst du Bilder, Namen, Farben und Effekte ein.\n4. Unten auf „Speichern“ klicken. Das Pad zeigt dann sofort das Profil, das du gerade bearbeitest.\n5. Profil wechseln, Audio-Tasten und alles andere am Pad: siehe „Kürzel“. | 1. „Atamalar“ bölümünde solda bir tuşa veya düğmeye tıkla.\n2. Sağda seç: kısa, çift veya basılı tut – ve ne olacağını.\n3. „Ekran“ ve „LED’ler“ bölümünde resim, ad, renk ve efektleri ayarla.\n4. Altta „Kaydet“e tıkla. Pad hemen düzenlediğin profili gösterir.\n5. Profil değiştirme, müzik tuşları ve pad’deki diğer her şey: „Kısayollar“ sayfasına bak. | 1. Under “Mapping”, click a key or the knob on the left.\n2. On the right choose short, double or hold – and what should happen.\n3. Under “Display” and “LEDs” you set pictures, names, colours and effects.\n4. Click “Save” at the bottom. The pad then shows the profile you are editing right away.\n5. Changing profiles, audio keys and everything else on the pad: see “Shortcuts”.
help_h2 | Gut zu wissen | Bilmekte fayda var | Good to know
help_2 | • Tasten, Medien, Maus, Profile, Bilder und LED-Effekte laufen im Pad selbst, an jedem PC.\n• Pad Studio muss laufen für: Text einfügen, Programme öffnen, Ton einzelner Programme, Makros mit mehreren Schritten, Musik-Modus und Visualisierung. Die Uhr stellt es einmal, danach läuft sie im Pad weiter, bis das Kabel gezogen wird.\n• Schließt du das Fenster, läuft Pad Studio unten rechts neben der Uhr weiter. | • Tuşlar, medya, fare, profiller, resimler ve LED efektleri pad’in kendisinde, her bilgisayarda çalışır.\n• Şunlar için Pad Studio açık olmalı: metin yazma, program açma, tek program sesi, çok adımlı makrolar, müzik modu ve saat.\n• Pencereyi kapatınca Pad Studio sağ altta, saatin yanında çalışmaya devam eder. | • Keys, media, mouse, profiles, pictures and LED effects run on the pad itself, on any PC.\n• Pad Studio must be running for: inserting text, opening programs, volume of single programs, multi-step macros, music mode and the clock.\n• When you close the window, Pad Studio keeps running next to the clock.
tray_open | Öffnen | Aç | Open
tray_exit | Beenden | Çıkış | Quit
tray_hint | Pad Studio läuft hier weiter. | Pad Studio burada çalışmaya devam ediyor. | Pad Studio keeps running here.
exit_q | Soll das Pad ohne Pad Studio wieder Alles markieren, Kopieren und Einfügen können? | Pad, Pad Studio olmadan yine tümünü seç, kopyala ve yapıştır yapsın mı? | Should the pad do select all, copy and paste again without Pad Studio?
exit_yes | Ja, zurückspielen | Evet, geri yükle | Yes, restore
exit_no | Nein, nur beenden | Hayır, sadece kapat | No, just quit
yes | Ja | Evet | Yes
no | Nein | Hayır | No
ok | OK | Tamam | OK
cancel | Abbrechen | İptal | Cancel
k_ctrl | Strg | Ctrl | Ctrl
k_shift | Umschalt | Shift | Shift
no_audio | spielt gerade keinen Ton | şu an ses çalmıyor | is not playing audio
muted | stumm | sessiz | muted
unmuted | Ton an | ses açık | unmuted
muted_all | Ton aus | Ses kapalı | Muted
volume | Lautstärke | Ses | Volume
runs_pad | ✔ Im Pad gespeichert. Funktioniert auch ohne Pad Studio und an jedem PC. | ✔ Pad’e kaydedildi. Pad Studio olmadan ve her bilgisayarda çalışır. | ✔ Stored on the pad. Works without Pad Studio and on any PC.
runs_pc | Braucht Pad Studio im Hintergrund. | Arka planda Pad Studio gerekir. | Needs Pad Studio in the background.
runs_part | Mit Pad Studio im Hintergrund. Ohne Programm macht die Taste nur die normale Medienfunktion. | Arka planda Pad Studio ile. Program yoksa tuş sadece normal medya işlevini yapar. | With Pad Studio in the background. Without it the key only does the normal media function.
only_here | Diese Belegung gilt nur in diesem Profil. | Bu atama sadece bu profilde geçerli. | This assignment applies to this profile only.
to_all | In alle Profile übernehmen | Tüm profillere uygula | Apply to all profiles
to_all_q | „{0}“ in allen Profilen auf „{1}“ setzen? | „{0}“ tüm profillerde „{1}“ olsun mu? | Set “{0}” to “{1}” in all profiles?
t_led | LEDs am Pad | Pad LED’leri | Pad LEDs
ledmode | Nächster LED-Modus | Sonraki LED modu | Next LED mode
ledonoff | LEDs aus / an | LED kapat / aç | LEDs off / on
ledup | LEDs heller | LED daha parlak | LEDs brighter
leddown | LEDs dunkler | LED daha kısık | LEDs dimmer
p_max | Mehr als 8 Profile passen nicht ins Pad. | Pad’e en fazla 8 profil sığar. | The pad holds up to 8 profiles.
disp_label | Text auf dem Pad-Display | Pad ekranındaki yazı | Text on the pad display
disp_label_d | Leer = automatisch. Höchstens 14 Zeichen. | Boş = otomatik. En fazla 14 karakter. | Empty = automatic. Up to 14 characters.
need_fw | Dafür braucht dein Pad die LAGZERO-Firmware. | Bunun için pad’inde LAGZERO yazılımı olmalı. | Your pad needs the LAGZERO firmware for this.
need_pad | Bitte das Pad per USB anstecken. | Lütfen pad’i USB ile bağla. | Please connect the pad via USB.
to_pad | Zur Installation | Kuruluma git | Go to installation
d_idle | Was zeigt das Display in der Pause? | Beklemede ekranda ne görünsün? | What does the display show when idle?
d_i0 | Tastenbelegung | Tuş atamaları | Key mapping
d_i1 | Ein Bild | Bir resim | One picture
d_i2 | Diashow | Slayt gösterisi | Slideshow
d_i3 | Schwarz (Licht aus) | Siyah (ışık kapalı) | Black (light off)
d_i4 | Uhr | Saat | Clock
d_i5 | Audio-Visualisierung (live) | Ses görselleştirme (canlı) | Audio visualiser (live)
vis_d | Die Anzeige bewegt sich zum Ton deines PCs. Ohne Ton erscheint das Pausenbild. Pad Studio muss laufen. | Çubuklar bilgisayarın sesine göre hareket eder. Ses yokken bekleme resmi görünür. Pad Studio açık olmalı. | Bars move to your PC’s sound. Without sound the idle picture appears. Pad Studio must be running.
spotify | Spotify: öffnen, Play / Pause | Spotify: aç, oynat / duraklat | Spotify: open, play / pause
spot_d | Ist Spotify zu, wird es geöffnet und spielt los. Läuft es schon, wird nur Play oder Pause gedrückt, ohne dass das Fenster aufgeht. | Spotify kapalıysa açılır ve çalmaya başlar. Açıksa sadece oynat / duraklat yapılır, pencere öne gelmez. | If Spotify is closed, it opens and starts playing. If it is already running, only play or pause is pressed, without bringing up the window.
spot_no | Spotify nicht gefunden | Spotify bulunamadı | Spotify not found
s_spotify | Spotify | Spotify | Spotify
l_c0 | Feste Farben | Sabit renkler | Fixed colours
l_c1 | Farbwechsel, alle gleich | Renk geçişi, hepsi aynı | Cycling, all the same
l_c2 | Farbwechsel, versetzt | Renk geçişi, kademeli | Cycling, staggered
l_cyc_d | Jede Farbe bleibt kurz stehen und fließt dann weich in die nächste. Im Musik-Effekt tanzt die Helligkeit weiter zum Takt. | Her renk kısa süre kalır, sonra yumuşakça diğerine geçer. Müzik efektinde parlaklık ritme göre oynamaya devam eder. | Each colour stays for a moment, then flows softly into the next. In the music effect the brightness keeps moving to the beat.
l_hold | Farbe bleibt stehen | Renk bekleme süresi | Colour stays for
d_after | Pause beginnt nach | Bekleme süresi | Idle starts after
d_slide | Bild wechselt alle | Resim değişim süresi | Change picture every
sec | Sek. | sn | sec
min | Min. | dk | min
d_bright | Helligkeit | Parlaklık | Brightness
d_vol | Lautstärke beim Ändern groß anzeigen | Ses değişince büyük göster | Show the volume large when it changes
d_imgs | Bilder im Pad | Pad’deki resimler | Pictures on the pad
d_imgs_d | 13 Plätze. Platz anklicken, dann unten wählen, was passieren soll. Die Bilder bleiben auch ohne PC gespeichert. | 13 yer var. Bir yere tıkla, sonra aşağıdan işlemi seç. Resimler bilgisayar olmadan da kalır. | 13 slots. Click a slot, then choose below. The pictures stay stored without a PC.
d_empty | leer | boş | empty
img_pick | Bild vom PC … | Bilgisayardan resim … | Picture from PC …
img_show | Auf dem Pad zeigen | Pad’de göster | Show on pad
img_idle | In der Pause zeigen | Beklemede göster | Show when idle
img_boot | Beim Einschalten zeigen | Açılışta göster | Show at start
img_del | Löschen | Sil | Delete
img_isidle | Pause | Bekleme | Idle
img_isboot | Start | Açılış | Start
img_over | Dieses Bild ersetzen? | Bu resim değiştirilsin mi? | Replace this picture?
img_delq | Dieses Bild vom Pad löschen? | Bu resim pad’den silinsin mi? | Delete this picture from the pad?
img_load | Bilder werden geladen … | Resimler yükleniyor … | Loading pictures …
img_up | Wird übertragen … | Aktarılıyor … | Transferring …
img_bad | Dieses Bild lässt sich nicht öffnen. | Bu resim açılamıyor. | This picture cannot be opened.
img_crop | Bild zuschneiden | Resmi kırp | Crop picture
img_crop_d | Mit der Maus verschieben, mit dem Regler oder Mausrad zoomen. | Fareyle kaydır, ayarla veya tekerlekle yakınlaştır. | Drag to move, zoom with the slider or mouse wheel.
img_zoom | Zoom | Yakınlaştırma | Zoom
img_name | Name | Ad | Name
img_save | Aufs Pad laden | Pad’e yükle | Send to pad
img_cover | Ausfüllen | Doldur | Fill
img_fit | Ganz zeigen | Tamamını göster | Fit
d_prof | Profile auf dem Display | Ekrandaki profiller | Profiles on the display
d_prof_d | Farbe, Name und auf Wunsch ein eigenes Bild oder die Live-Visualisierung. Das Bild erscheint beim Wechsel ins Profil und in der Pause, die Visualisierung nach 3 Sekunden, sobald Musik läuft. | Renk, ad ve istersen kendi resmi. Resim profile geçince ve beklemede görünür. | Colour, name and, if you like, its own picture. It appears when switching to the profile and when idle.
d_noimg | kein eigenes Bild | kendi resmi yok | no own picture
l_mode | Effekt | Efekt | Effect
l_m0 | Dauerlicht | Sabit | Solid
l_m1 | Atmen | Nefes | Breathing
l_m2 | Regenbogen | Gökkuşağı | Rainbow
l_m3 | Welle | Dalga | Wave
l_m4 | Lauflicht | Koşan ışık | Runner
l_m5 | Tastendruck | Tuşa basınca | Key press
l_m6 | Musik | Müzik | Music
l_music | Die LEDs folgen dem Ton deines PCs: links Bass, Mitte Stimmen, rechts Höhen. Pad Studio muss laufen. Es wird nichts aufgenommen. | LED’ler bilgisayar sesini takip eder: solda bas, ortada vokal, sağda tiz. Pad Studio açık olmalı. Hiçbir şey kaydedilmez. | The LEDs follow your PC’s sound: bass on the left, voices in the middle, treble on the right. Pad Studio must be running. Nothing is recorded.
l_speed | Tempo | Hız | Speed
l_cols | Farben | Renkler | Colours
l_cols_d | Gilt für Dauerlicht, Atmen, Lauflicht, Tastendruck und Musik. | Sabit, nefes, koşan ışık, tuş ve müzik için geçerli. | Used by solid, breathing, runner, key press and music.
l_same | Alle drei gleich | Üçü de aynı | All three the same
l_other | Andere Farbe … | Başka renk … | Other colour …
l_sleep | LEDs und Display ausschalten, wenn der PC schläft oder aus ist | Bilgisayar uyurken veya kapalıyken LED ve ekranı kapat | Turn LEDs and display off while the PC sleeps or is off
fw_have | LAGZERO-Firmware {0} läuft | LAGZERO yazılımı {0} çalışıyor | LAGZERO firmware {0} is running
fw_have_d | Alles aktuell. Jede Änderung in Pad Studio landet automatisch im Pad. | Her şey güncel. Pad Studio’daki her değişiklik otomatik olarak pad’e gider. | Everything is up to date. Every change in Pad Studio goes to the pad automatically.
fw_new_d | Es gibt eine neuere Version. Das Update braucht kein Werkzeug und behält deine Bilder. | Daha yeni bir sürüm var. Güncelleme için alet gerekmez, resimlerin kalır. | A newer version is available. The update needs no tools and keeps your pictures.
fw_update | Firmware aktualisieren | Yazılımı güncelle | Update firmware
fw_again | Neu aufspielen | Yeniden yükle | Reinstall
fw_install | LAGZERO-Firmware aufspielen | LAGZERO yazılımını yükle | Install LAGZERO firmware
fw_install_d | Eigene Bilder, LED-Effekte, 8 Profile direkt im Pad und keine Ente mehr. Einmalig muss das Pad dafür geöffnet werden. | Kendi resimlerin, LED efektleri, pad’de 8 profil ve ördek yok. Bunun için pad bir kez açılmalı. | Your own pictures, LED effects, 8 profiles stored on the pad and no more duck. The pad has to be opened once for this.
fw_update_d | Das Pad startet kurz neu. Bitte das Kabel stecken lassen, bis hier „Fertig“ steht. | Pad kısaca yeniden başlar. Burada „Bitti“ yazana kadar kabloyu çıkarma. | The pad restarts briefly. Leave the cable plugged in until it says “Done” here.
fw_board | Nur für die Platine „SmartKeyBoard_X3_LCD“ mit dem Chip CH582M (3 Tasten, Knopf, Display). Der Name steht auf der Rückseite der Platine. | Sadece CH582M çipli „SmartKeyBoard_X3_LCD“ kartı için (3 tuş, düğme, ekran). Adı kartın arkasında yazar. | Only for the “SmartKeyBoard_X3_LCD” board with the CH582M chip (3 keys, knob, display). The name is printed on the back of the board.
fw_steps | 1. USB-Kabel abziehen, vier Schrauben lösen, Platine herausnehmen, linken Taster abziehen.\n2. Unten auf „Starten“ klicken.\n3. Die zwei grünen Löcher „P1 Down“ mit einer Pinzette verbinden und dabei das USB-Kabel einstecken.\n4. Sobald „Chip gefunden“ erscheint: Pinzette weg, Kabel stecken lassen. | 1. USB kablosunu çıkar, dört vidayı sök, kartı çıkar, sol tuşu çek.\n2. Aşağıda „Başlat“a tıkla.\n3. İki yeşil „P1 Down“ deliğini cımbızla birleştir ve bu sırada USB kablosunu tak.\n4. „Çip bulundu“ yazınca cımbızı çek, kabloyu bırak. | 1. Unplug USB, remove the four screws, take out the board, pull off the left switch.\n2. Click “Start” below.\n3. Bridge the two green holes “P1 Down” with tweezers while plugging in the USB cable.\n4. As soon as “Chip found” appears: remove the tweezers, leave the cable in.
fw_c1 | Auf meiner Platine steht „SmartKeyBoard_X3_LCD“. | Kartımda „SmartKeyBoard_X3_LCD“ yazıyor. | My board says “SmartKeyBoard_X3_LCD”.
fw_c2 | Mir ist klar: Die Original-Firmware lässt sich nicht wiederherstellen. | Orijinal yazılımın geri getirilemeyeceğini biliyorum. | I understand that the original firmware cannot be restored.
fw_start | Starten | Başlat | Start
fw_enter | Pad wird vorbereitet … | Pad hazırlanıyor … | Preparing the pad …
fw_wait | Warte auf das Pad … Jetzt Pinzette ansetzen und Kabel einstecken. | Pad bekleniyor … Şimdi cımbızı koy ve kabloyu tak. | Waiting for the pad … Apply the tweezers and plug in the cable now.
fw_write | Chip gefunden! Pinzette weg, Kabel stecken lassen. Wird aufgespielt … | Çip bulundu! Cımbızı çek, kabloyu çıkarma. Yükleniyor … | Chip found! Remove the tweezers, leave the cable in. Installing …
fw_nochip | Kein Pad im Lade-Modus gefunden. Kabel abziehen und nochmal versuchen. | Yükleme modunda pad bulunamadı. Kabloyu çıkarıp tekrar dene. | No pad in loading mode found. Unplug the cable and try again.
fw_nodriver | Das Pad ist im Lade-Modus, aber Windows fehlt der Treiber. Bitte den Treiber des Chip-Herstellers installieren, dann geht es hier weiter. | Pad yükleme modunda ama Windows sürücüsü eksik. Çip üreticisinin sürücüsünü kur, sonra burada devam eder. | The pad is in loading mode, but Windows lacks the driver. Please install the chip maker’s driver, then it continues here.
fw_driver | Treiber-Seite öffnen | Sürücü sayfasını aç | Open driver page
fw_wrongchip | Das ist nicht der passende Chip. Es wurde nichts verändert. | Bu uygun çip değil. Hiçbir şey değiştirilmedi. | This is not the right chip. Nothing was changed.
fw_fail | Aufspielen hat nicht geklappt. Kabel stecken lassen und nochmal auf „Starten“ klicken. | Yükleme olmadı. Kabloyu çıkarmadan tekrar „Başlat“a tıkla. | Installing did not work. Leave the cable in and click “Start” again.
fw_restart | Pad startet neu … | Pad yeniden başlıyor … | Pad is restarting …
fw_done | Fertig! Dein Pad läuft mit der LAGZERO-Firmware. | Bitti! Pad’in LAGZERO yazılımıyla çalışıyor. | Done! Your pad runs the LAGZERO firmware.
fw_replug | Fertig! Bitte das Kabel einmal ab- und wieder anstecken. | Bitti! Lütfen kabloyu bir kez çıkarıp tak. | Done! Please unplug the cable and plug it in again.
s_pr_selall | Alles | Tümü | All
s_pr_copy | Kopieren | Kopyala | Copy
s_pr_cut | Schneiden | Kes | Cut
s_pr_paste | Einfügen | Yapıştır | Paste
s_pr_allcopy | Alles kop. | Tümünü al | Copy all
s_pr_clip | Verlauf | Pano | Clipboard
s_pr_undo | Zurück | Geri al | Undo
s_pr_redo | Wieder | Yinele | Redo
s_pr_save | Sichern | Kaydet | Save
s_pr_find | Suchen | Bul | Find
s_pr_alttab | Fenster | Pencere | Window
s_pr_close | Zu | Kapat | Close
s_pr_newtab | Neuer Tab | Yeni sekme | New tab
s_pr_closetab | Tab zu | Sekme kapa | Close tab
k_left | Links | Sol | Left
k_right | Rechts | Sağ | Right
k_tabn | Tab vor | Sonr. sekme | Next tab
k_tabp | Tab zurück | Önc. sekme | Prev tab
k_space | Leertaste | Boşluk | Space
k_enter | Enter | Enter | Enter
k_del | Entf | Sil | Delete
k_esc | Esc | Esc | Esc
k_print | Drucken | Yazdır | Print
k_tab | Tab | Tab | Tab
s_play | Play | Oynat | Play
s_next | Weiter | Sonraki | Next
s_prev | Zurück | Önceki | Back
s_stop | Stopp | Durdur | Stop
s_volup | Lauter | Ses + | Vol +
s_voldown | Leiser | Ses − | Vol −
s_mute | Ton aus | Sessiz | Mute
s_left | Klick | Sol tık | Click
s_right | Rechtsklick | Sağ tık | Right
s_middle | Mitte | Orta tık | Middle
s_up | Hoch | Yukarı | Up
s_down | Runter | Aşağı | Down
s_zoomin | Größer | Büyüt | Zoom +
s_zoomout | Kleiner | Küçült | Zoom −
s_screenshot | Foto | Ekran al | Snip
s_lock | Sperren | Kilitle | Lock
s_dictate | Diktat | Dikte | Dictate
s_desktop | Desktop | Masaüstü | Desktop
s_taskview | Fenster | Görevler | Tasks
s_taskmgr | Task-Mgr | Görev Yön. | Task Mgr
s_emoji | Emoji | Emoji | Emoji
s_nextprofile | Profil + | Profil + | Profile +
s_prevprofile | Profil − | Profil − | Profile −
s_ledmode | LED-Effekt | LED efekti | LED mode
s_ledonoff | LEDs | LED | LEDs
s_ledup | Heller | Parlak | Brighter
s_leddown | Dunkler | Kısık | Dimmer
failed | Hat nicht geklappt: | Olmadı: | That did not work:
""";
    }
}
