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
nav_dev | Hardware | Donanım | Hardware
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
dv_d | Oben steht, was heute läuft und was an diesem PC steckt. Mit den anderen Geräten arbeitet Pad Studio noch nicht. „Möglich“ heißt: Das USB-Protokoll ist öffentlich beschrieben. „Offen“ heißt: noch nicht geprüft. | Üstte bugün çalışanlar ve bu bilgisayara takılı olanlar var. Pad Studio diğer cihazlarla henüz çalışmıyor. “Mümkün”: USB protokolü herkese açık anlatılmış. “Belirsiz”: henüz incelenmedi. | At the top you see what works today and what is plugged into this PC. Pad Studio does not work with the other devices yet. “Possible” means the USB protocol is publicly documented. “Open” means not checked yet.
dv_known | Möglich | Mümkün | Possible
dv_idea | Offen | Belirsiz | Open
dv_all | Alle Geräte mit Hersteller-Seite | Üretici sayfalarıyla tüm cihazlar | All devices with maker pages
dv_all_d | {0} Einträge. Tippe zum Suchen, zum Beispiel „Elgato“ oder „32“. | {0} kayıt. Aramak için yaz, örneğin “Elgato” veya “32”. | {0} entries. Type to search, for example “Elgato” or “32”.
dv_page | Produktseite | Ürün sayfası | Product page
dv_site | Hersteller-Seite | Üretici sayfası | Maker page
dv_nolink | keine Hersteller-Seite gefunden | üretici sayfası bulunamadı | no maker page found
dv_none | Nichts gefunden. | Hiçbir şey bulunamadı. | Nothing found.
ds_dn | Display-Tasten | ekranlı tuş | display keys
ds_kn | Tasten | tuş | keys
ds_k | Tasten | tuşlar | keys
ds_r1 | Drehknopf | döner düğme | knob
ds_rn | Drehknöpfe | döner düğme | knobs
ds_r | Drehknöpfe | döner düğmeler | knobs
ds_t | Touch-Leiste | dokunmatik şerit | touch strip
ds_pn | Fußtasten | ayak pedalı | foot pedals
ds_old | wird nicht mehr hergestellt | artık üretilmiyor | discontinued
ds_app | App für Handy und Tablet | telefon ve tablet uygulaması | app for phone and tablet
ds_kb | ganze Tastatur | tam klavye | full keyboard
ds_mod | Tasten und Regler in vielen Varianten | birçok çeşitte tuş ve kontrol | keys and controls in many versions
ds_num | programmierbarer Ziffernblock | programlanabilir sayısal tuş takımı | programmable number pad
dv_ok | Läuft | Çalışıyor | Works
dv_part | Teilweise | Kısmen | Partly
dv_plan | Geplant | Planlandı | Planned
dv_here | angeschlossen | bağlı | connected
dv_n1 | 3 Tasten, Knopf, Display, LEDs. Mit eigener LAGZERO-Firmware, alle Funktionen. | 3 tuş, düğme, ekran, LED. Kendi LAGZERO yazılımıyla tüm işlevler. | 3 keys, knob, display, LEDs. With its own LAGZERO firmware, all features.
dv_n2 | Günstige Pads mit 3 bis 16 Tasten und Knöpfen aus derselben Chip-Familie. Heute geht nur das Modell 1189:8890, die anderen brauchen eine Anpassung und ein Testgerät. | Aynı çip ailesinden 3–16 tuşlu ucuz padler. Bugün sadece 1189:8890 çalışır, diğerleri uyarlama ve test cihazı ister. | Cheap pads with 3 to 16 keys and knobs from the same chip family. Today only model 1189:8890 works, the others need adapting and a test device.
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
help_1 | 1. Unter „Belegung“ eine Aktion von rechts auf eine Taste oder den Knopf ziehen. Oder Taste anklicken, dann Aktion anklicken.\n2. Unten einstellen: Kurz, Doppelt oder Halten und die Einzelheiten.\n3. Tasten kannst du untereinander tauschen, indem du sie aufeinander ziehst. Rechtsklick kopiert, fügt ein oder leert.\n4. Unter „Display“ und „LEDs“ stellst du Bilder, Namen und Farben ein.\n5. Mit „Neu“ (Plus) legst du mehr Profile an, zum Beispiel eins für Chrome. | 1. „Atamalar“ sayfasında sağdaki bir eylemi tuşa veya düğmeye sürükle. Ya da önce tuşa, sonra eyleme tıkla.\n2. Altta ayarla: kısa, çift veya basılı tutma ve ayrıntılar.\n3. Tuşları birbirinin üstüne sürükleyerek yer değiştirebilirsin. Sağ tık kopyalar, yapıştırır veya temizler.\n4. „Ekran“ ve „LED’ler“ sayfasında resim, ad ve renkleri ayarla.\n5. Artı ile yeni profil aç, örneğin Chrome için. | 1. Under “Mapping”, drag an action from the right onto a key or the knob. Or click a key, then an action.\n2. Adjust it below: short, double or hold, and the details.\n3. Swap keys by dragging one onto the other. Right-click copies, pastes or clears.\n4. Under “Display” and “LEDs” you set pictures, names and colours.\n5. Use the plus to add more profiles, for example one for Chrome.
help_h2 | Gut zu wissen | Bilmekte fayda var | Good to know
help_2 | • Tasten, Medien, Maus, Profile, Bilder und LED-Effekte laufen im Pad selbst, an jedem PC.\n• Pad Studio muss laufen für: Text einfügen, Programme öffnen, Ton einzelner Programme, Makros mit mehreren Schritten, Musik-Modus und Visualisierung. Die Uhr stellt es einmal, danach läuft sie im Pad weiter, bis das Kabel gezogen wird.\n• Schließt du das Fenster, läuft Pad Studio unten rechts neben der Uhr weiter. | • Tuşlar, medya, fare, profiller, resimler ve LED efektleri pad’in kendisinde, her bilgisayarda çalışır.\n• Şunlar için Pad Studio açık olmalı: metin yazma, program açma, tek program sesi, çok adımlı makrolar, müzik modu ve saat.\n• Pencereyi kapatınca Pad Studio sağ altta, saatin yanında çalışmaya devam eder. | • Keys, media, mouse, profiles, pictures and LED effects run on the pad itself, on any PC.\n• Pad Studio must be running for: inserting text, opening programs, volume of single programs, multi-step macros, music mode and the clock.\n• When you close the window, Pad Studio keeps running next to the clock.
tray_open | Öffnen | Aç | Open
tray_exit | Beenden | Çıkış | Quit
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
tile_empty | Aktion hierher ziehen | Eylemi buraya sürükle | Drag an action here
apps_short | Automatisch aktiv bei: | Otomatik etkin: | Automatically active in:
ctx_paste | Einfügen | Yapıştır | Paste
lb_title | Aktionen | Eylemler | Actions
lb_hint | Auf eine Taste ziehen oder anklicken. | Tuşa sürükle veya tıkla. | Drag onto a key, or click.
lb_find | Suchen … | Ara … | Search …
lb_keys | Tasten und Text | Tuşlar ve metin | Keys and text
lb_open | Öffnen | Aç | Open
lb_media | Medien und Lautstärke | Medya ve ses | Media and volume
lb_mouse | Maus | Fare | Mouse
lb_sys | Windows und Profile | Windows ve profiller | Windows and profiles
lb_led | LEDs am Pad | Pad LED’leri | Pad LEDs
lb_pre | Fertige Kombinationen | Hazır kombinasyonlar | Ready-made shortcuts
lb_app | Programm, Datei oder Ordner | Program, dosya veya klasör | Program, file or folder
lb_web | Webseite | Web sitesi | Website
lb_one | Ein Programm: | Tek program: | One program:
ds_k1 | Taste | tuş | key
ds_p1 | Fußtaste | ayak pedalı | foot pedal
ds_d1 | Display | ekran | display
ds_lcd | Display | ekran | display
pr_from | ab {0} | {0} ve üzeri | from {0}
dv_price | Preise: Hersteller-Shop, geprüft am {0}, ohne Versand und Einfuhr. Sie ändern sich oft. | Fiyatlar: üretici mağazası, kontrol: {0}, kargo ve gümrük hariç. Sık değişir. | Prices: maker’s shop, checked on {0}, without shipping and import costs. They change often.
hw_mine | Meine Geräte | Cihazlarım | My devices
hw_buy | Günstige Pads | Uygun pad’ler | Budget pads
hw_which | Welches Pad habe ich? | Hangi pad bende? | Which pad do I have?
hw_sd | Stream Deck | Stream Deck | Stream Deck
hw_kb | Tastaturen | Klavyeler | Keyboards
hw_all | Alle Geräte | Tüm cihazlar | All devices
by_title | Günstige Pads | Uygun fiyatlı pad’ler | Budget pads
by_d | Die Preise habe ich am {0} direkt im Shop nachgesehen, bei eBay.de mit Versand. SikaiCase kommt ohne Versand und Einfuhr dazu. Preise ändern sich, die Knöpfe zeigen dir den aktuellen Stand. Amazon und AliExpress sind nur verlinkt, dort ist kein Preis geprüft. | Fiyatlara {0} tarihinde doğrudan mağazada bakıldı, eBay.de fiyatları kargo dahil. SikaiCase fiyatlarına kargo ve gümrük eklenir. Fiyatlar değişir, düğmeler güncel durumu gösterir. Amazon ve AliExpress sadece bağlantıdır, fiyatları kontrol edilmedi. | Prices were checked directly in the shop on {0}, eBay.de including shipping. SikaiCase is without shipping and import costs. Prices change, the buttons show the current state. Amazon and AliExpress are links only, no price was checked there.
by_rec | Unsere Empfehlungen | Önerilerimiz | Our picks
by_all | Alle Bauformen | Tüm modeller | All shapes
by_r_own | Läuft mit Pad Studio | Pad Studio ile çalışır | Works with Pad Studio
by_r_cheap | Günstiger Einstieg | Uygun başlangıç | Low-cost start
by_r_many | Viele Tasten | Çok tuş | Many keys
by_r_pic | Bilder auf den Tasten | Tuşlarda resim | Pictures on the keys
by_msd | Shop in der EU. Pad Studio steuert es noch nicht. | AB’de mağaza. Pad Studio henüz desteklemiyor. | Shop in the EU. Pad Studio does not support it yet.
by_ebay | eBay.de mit Versand | eBay.de kargo dahil | eBay.de incl. shipping
by_sikai | SikaiCase | SikaiCase | SikaiCase
by_maker | Beim Hersteller | Üreticide | From the maker
by_noprice | Kein geprüfter Preis | Kontrol edilmiş fiyat yok | No checked price
by_small | Oft ein Chip mit freier Firmware | Çoğunda serbest yazılımlı çip | Often a chip with free firmware
by_big | Oft im Browser belegbar | Çoğu tarayıcıda ayarlanır | Often set up in the browser
by_own | Nur mit der Nummer 1189:8890 und CH582M | Sadece 1189:8890 ve CH582M ile | Only with number 1189:8890 and CH582M
by_knob | Regelt meist sofort die Lautstärke | Genelde sesi hemen ayarlar | Usually controls the volume right away
by_pedal | Für Aufnahme, Schnitt oder Spiele | Kayıt, kurgu veya oyun için | For recording, editing or games
by_tip | Worauf du achten solltest | Nelere dikkat etmeli | What to look out for
by_tip_d | • Der Chip steht fast nie im Angebot. Frag den Verkäufer nach der USB-Nummer (VID und PID).\n• „Programmierbar“ heißt nicht, dass eine Software oder Anleitung dabei ist.\n• Gleiches Aussehen bedeutet nicht gleiches Innenleben. Pad Studio prüft das beim Anstecken.\n• Achte auf eine Rückgabe, wenn du unsicher bist. | • Çip ilanda neredeyse hiç yazmaz. Satıcıya USB numarasını (VID ve PID) sor.\n• “Programlanabilir” demek, yazılım veya kılavuz var demek değildir.\n• Aynı görünüm aynı iç yapı demek değildir. Pad Studio takınca kontrol eder.\n• Emin değilsen iade hakkına dikkat et. | • The chip is almost never listed. Ask the seller for the USB number (VID and PID).\n• “Programmable” does not mean that software or a manual is included.\n• The same look does not mean the same inside. Pad Studio checks it when you plug it in.\n• Make sure you can return it if you are unsure.
wh_title | Was steckt an diesem PC? | Bu bilgisayarda ne takılı? | What is plugged into this PC?
wh_d | Pad anstecken, Pad Studio liest die USB-Nummer und sucht die passende Software. Es wird nichts verändert. | Pad’i tak, Pad Studio USB numarasını okur ve uygun yazılımı arar. Hiçbir şey değiştirilmez. | Plug in the pad. Pad Studio reads the USB number and looks for matching software. Nothing is changed.
wh_none | Kein bekanntes Pad gefunden. Steckt es dran, hat es eine Nummer, die hier noch fehlt. | Bilinen bir pad bulunamadı. Takılıysa numarası bu listede yok. | No known pad found. If it is plugged in, its number is not in this list yet.
wh_scan | Neu suchen | Yeniden ara | Search again
wh_own | Dein Pad. Läuft mit Pad Studio. | Senin pad’in. Pad Studio ile çalışır. | Your pad. Works with Pad Studio.
wh_fam | Pad-Familien und freie Software | Pad aileleri ve ücretsiz yazılımlar | Pad families and free software
wh_fam_d | Diese Programme kommen von anderen Entwicklern. Sie sind frei, aber von uns nicht getestet. | Bu programlar başka geliştiricilere ait. Ücretsizdir ama tarafımızdan denenmedi. | These programs come from other developers. They are free, but not tested by us.
wh_hand | Nummer von Hand finden | Numarayı elle bulma | Find the number by hand
wh_hand_d | 1. Rechtsklick auf Start, dann „Geräte-Manager“.\n2. „Tastaturen“ aufklappen. Pad abziehen und anstecken: Der Eintrag, der verschwindet, ist es.\n3. Doppelklick, Reiter „Details“, bei „Eigenschaft“ die „Hardware-IDs“ wählen.\n4. VID_1189&PID_8890 heißt 1189:8890. | 1. Başlat’a sağ tıkla, “Aygıt Yöneticisi”ni seç.\n2. “Klavyeler”i aç. Pad’i çıkarıp tak: kaybolan satır odur.\n3. Çift tıkla, “Ayrıntılar” sekmesinde “Donanım Kimlikleri”ni seç.\n4. VID_1189&PID_8890, 1189:8890 demektir. | 1. Right-click Start, then “Device Manager”.\n2. Open “Keyboards”. Unplug and plug in the pad: the entry that disappears is the one.\n3. Double-click it, tab “Details”, choose “Hardware Ids”.\n4. VID_1189&PID_8890 means 1189:8890.
wh_warn | Vorsicht bei Links vom Verkäufer | Satıcı bağlantılarına dikkat | Careful with links from the seller
wh_warn_d | Viele legen nur einen Zettel mit einem Link zu einer ZIP-Datei bei. Wenn du nicht weißt, von wem die Datei kommt, nimm lieber eins der Programme oben. | Çoğu, sadece ZIP dosyasına bağlantı olan bir kâğıt koyar. Dosyanın kimden geldiğini bilmiyorsan yukarıdaki programlardan birini kullan. | Many only include a note with a link to a ZIP file. If you do not know who made the file, use one of the programs above instead.
fm_small | Kleine Pads mit 3 bis 6 Tasten | 3–6 tuşlu küçük pad’ler | Small pads with 3 to 6 keys
fm_small_d | Meist mit Chip CH552, dafür gibt es freie Firmware. Vorher prüfen, ob dein Pad in der Liste des Projekts steht. Mit Display und CH582M nimmst du die LAGZERO-Firmware. | Çoğunda CH552 çipi var, onun için serbest yazılım mevcut. Önce pad’inin proje listesinde olup olmadığına bak. Ekranlı ve CH582M’li pad için LAGZERO yazılımını kullan. | Mostly with a CH552 chip, for which free firmware exists. Check first whether your pad is on the project’s list. With a display and CH582M, use the LAGZERO firmware.
fm_big | Größere Pads, oft mit 2 bis 4 Knöpfen | Büyük pad’ler, çoğu 2–4 düğmeli | Larger pads, often with 2 to 4 knobs
fm_big_d | Belegen geht direkt im Browser mit Chrome oder Edge, ohne Installation. | Chrome veya Edge ile doğrudan tarayıcıda ayarlanır, kurulum gerekmez. | Can be set up right in the browser with Chrome or Edge, no installation.
fm_sayo | SayoDevice, oft als Copy-Paste-Tastatur verkauft | SayoDevice, çoğu kopyala-yapıştır klavyesi olarak satılır | SayoDevice, often sold as a copy-paste keyboard
fm_sayo_d | Die USB-Sprache ist bekannt. Für das Modell O3C mit Display gibt es sogar offene Firmware. | USB dili biliniyor. Ekranlı O3C modeli için açık yazılım bile var. | The USB language is known. For the O3C model with display there is even open firmware.
fm_vay | Vaydeer mit 9 Tasten | 9 tuşlu Vaydeer | Vaydeer with 9 keys
fm_vay_d | Freies Programm für Windows und Linux. | Windows ve Linux için ücretsiz program. | Free program for Windows and Linux.
fm_ped | Fußpedale von PCsensor und iKKEGOL | PCsensor ve iKKEGOL ayak pedalları | Foot pedals by PCsensor and iKKEGOL
fm_ped_d | Freies Programm, um jedes Pedal zu belegen. | Her pedalı ayarlamak için ücretsiz program. | Free program to set up each pedal.
fm_deck | Decks mit Display-Tasten von Ajazz, Mirabox, Soomfon und Co. | Ajazz, Mirabox, Soomfon ve benzeri ekranlı deck’ler | Decks with display keys by Ajazz, Mirabox, Soomfon and others
fm_deck_d | Laufen mit der Software des Herstellers oder mit OpenDeck und dem passenden Zusatz. | Üreticinin yazılımıyla veya OpenDeck ve uygun eklentiyle çalışır. | Work with the maker’s software, or with OpenDeck and the matching add-on.
fm_elg | Elgato Stream Deck | Elgato Stream Deck | Elgato Stream Deck
fm_elg_d | Läuft mit der kostenlosen Software von Elgato. Alles dazu steht im Reiter „Stream Deck“. | Elgato’nun ücretsiz yazılımıyla çalışır. Ayrıntılar “Stream Deck” sekmesinde. | Works with Elgato’s free software. Everything about it is in the “Stream Deck” tab.
fm_boot | Pad im Lademodus | Pad yükleme modunda | Pad in loading mode
fm_boot_d | Das Pad wartet auf neue Firmware. Abziehen und neu anstecken, dann ist es meist wieder normal. | Pad yeni yazılım bekliyor. Çıkarıp yeniden tak, genelde normale döner. | The pad is waiting for new firmware. Unplug and plug it in again, then it is usually back to normal.
sd_found | Du hast ein Stream Deck | Bir Stream Deck’in var | You have a Stream Deck
sd_found_d | Im Ratgeber steht, was alles damit geht und wie du es Schritt für Schritt einrichtest. | Rehberde neler yapılabildiği ve adım adım kurulum anlatılıyor. | The guide shows what it can do and how to set it up step by step.
sd_go | Zum Ratgeber | Rehbere git | Open the guide
sd_title | Stream Deck: alles, was damit geht | Stream Deck: yapabileceğin her şey | Stream Deck: everything it can do
sd_intro | Ein Stream Deck hat Tasten mit kleinen Bildschirmen. Jede Taste zeigt ein Bild und startet, was du willst. Trotz des Namens musst du nicht streamen: Es hilft genauso beim Lernen, im Büro und beim Spielen. | Stream Deck’in tuşlarında küçük ekranlar vardır. Her tuş bir resim gösterir ve istediğin işi başlatır. Adına rağmen yayın yapman gerekmez: ders, ofis ve oyunda da işe yarar. | A Stream Deck has keys with small screens. Each key shows a picture and starts whatever you want. Despite the name you do not need to stream: it helps just as much with studying, office work and gaming.
sd_on | An diesem PC angeschlossen | Bu bilgisayara bağlı | Connected to this PC
sd_dl | Kostenlose Elgato-Software | Ücretsiz Elgato yazılımı | Free Elgato software
sd_mk | Marketplace mit Plugins und Icons | Eklenti ve simge mağazası | Marketplace with plugins and icons
sd_help | Hilfe von Elgato | Elgato yardım | Elgato help
sd_can | Was ist alles möglich? | Neler mümkün? | What is possible?
sc1 | Öffnen | Açma | Open things
sc1_d | Programme, Dateien, Ordner und Webseiten mit einem Druck. | Program, dosya, klasör ve web siteleri tek tuşla. | Programs, files, folders and websites with one press.
sc2 | Tastenkürzel | Kısayollar | Shortcuts
sc2_d | Kopieren, Bildschirmausschnitt oder jedes andere Kürzel aus deinen Programmen. | Kopyalama, ekran alıntısı veya programlarındaki her kısayol. | Copy, screen snip or any other shortcut from your programs.
sc3 | Fertige Texte | Hazır metinler | Ready-made text
sc3_d | Mail-Antworten, Adresse oder Textbausteine einfügen. Keine Passwörter speichern. | E-posta yanıtı, adres veya hazır metin ekler. Şifre kaydetme. | Insert mail replies, your address or text blocks. Do not store passwords.
sc4 | Musik und Ton | Müzik ve ses | Music and sound
sc4_d | Play, Pause, Titel und Lautstärke. Dazu eigene Klänge als Soundboard. | Oynat, duraklat, parça ve ses. Ayrıca kendi seslerinle soundboard. | Play, pause, tracks and volume. Plus your own sounds as a soundboard.
sc5 | Aufnehmen und Streamen | Kayıt ve yayın | Recording and streaming
sc5_d | Szenen in OBS wechseln, Aufnahme starten, live gehen. Mit Plugin. | OBS’te sahne değiştir, kaydı başlat, yayına gir. Eklentiyle. | Switch scenes in OBS, start recording, go live. With a plugin.
sc6 | Chat und Besprechungen | Sohbet ve toplantılar | Chat and meetings
sc6_d | Mikrofon und Kamera in Discord, Teams oder Zoom schalten. Mit Plugin oder Kürzel. | Discord, Teams veya Zoom’da mikrofon ve kamera. Eklenti veya kısayolla. | Switch mic and camera in Discord, Teams or Zoom. With a plugin or shortcut.
sc7 | Ganze Abläufe | Tüm iş akışları | Whole routines
sc7_d | Eine Taste macht mehrere Dinge nacheinander, auch mit Pausen dazwischen. | Bir tuş birkaç işi sırayla yapar, aralarda beklemeyle. | One key does several things in a row, with delays in between.
sc8 | Ordner und Seiten | Klasörler ve sayfalar | Folders and pages
sc8_d | Mehr Platz: Eine Taste öffnet eine neue Ebene mit weiteren Tasten. | Daha çok yer: bir tuş yeni tuşlarla dolu bir katman açar. | More room: one key opens a new level with more keys.
sc9 | Profile je Programm | Programa göre profil | Profiles per program
sc9_d | Wechselst du das Programm, wechselt auch die Belegung. | Program değişince tuşlar da değişir. | When you switch programs, the layout switches too.
sc10 | Licht und Zuhause | Işık ve ev | Lights and home
sc10_d | Lampen und Smart-Home-Geräte schalten, wenn es für die Marke ein Plugin gibt. | Markanın eklentisi varsa lamba ve akıllı ev cihazlarını yönetir. | Switch lamps and smart home devices if there is a plugin for the brand.
sc11 | PC-Werte | Bilgisayar değerleri | PC readings
sc11_d | Temperatur und Auslastung direkt auf einer Taste. Mit Plugin. | Sıcaklık ve yük doğrudan tuşta. Eklentiyle. | Temperature and load right on a key. With a plugin.
sc12 | Zeit im Blick | Zaman takibi | Keep track of time
sc12_d | Uhr und Timer auf der Taste, zum Beispiel für Lernpausen. | Tuşta saat ve zamanlayıcı, örneğin ders molaları için. | Clock and timer on a key, for example for study breaks.
sd_steps | So gehst du vor | Nasıl ilerlersin | How to go about it
sd_steps_d | In etwa dieser Reihenfolge klappt es am leichtesten. Die Namen gelten für die deutsche Elgato-Software 8. | En kolayı bu sırayla ilerlemek. Adlar İngilizce Elgato yazılımına göredir. | This order works best. Names are those of the Elgato software 8.
ss1 | Anschließen | Bağla | Plug it in
ss1_d | Am besten direkt an den PC. Ein USB-Hub ohne Netzteil macht öfter Probleme. | En iyisi doğrudan bilgisayara. Güç adaptörsüz USB hub sorun çıkarabilir. | Best directly into the PC. A USB hub without its own power often causes trouble.
ss2 | Elgato-Software installieren | Elgato yazılımını kur | Install the Elgato software
ss2_d | Sie ist kostenlos. Danach zeigt das Fenster dein Deck, rechts stehen die Aktionen. | Ücretsizdir. Sonra pencerede deck’in, sağda eylemler görünür. | It is free. The window then shows your deck, with the actions on the right.
ss3 | Erste Taste belegen | İlk tuşu ayarla | Set up the first key
ss3_d | Zieh „Programm öffnen“ von rechts auf eine Taste und wähle unten das Programm. Fertig, gleich drücken. | Sağdan “Open Application”ı bir tuşa sürükle, altta programı seç. Hazır, hemen bas. | Drag “Open Application” from the right onto a key and pick the program below. Done, press it.
ss4 | Aussehen anpassen | Görünümü ayarla | Change the look
ss4_d | Unten den Titel eintippen. Ein Klick auf das Bild der Taste lässt dich ein eigenes Icon wählen. | Alta başlığı yaz. Tuşun resmine tıklayınca kendi simgeni seçebilirsin. | Type the title below. Click the picture of the key to choose your own icon.
ss5 | Klein anfangen | Küçük başla | Start small
ss5_d | Belege zuerst nur, was du jeden Tag brauchst. Erst wenn die Seite voll ist, kommen Ordner und Seiten dazu. | Önce sadece her gün gerekenleri koy. Sayfa dolunca klasör ve sayfa ekle. | First add only what you need every day. Once the page is full, add folders and pages.
ss6 | Mehr aus einer Taste holen | Bir tuştan daha fazlası | Get more out of one key
ss6_d | „Multi-Aktion“ startet mehrere Dinge nacheinander. „Key Logic“ gibt einer Taste drei Belegungen: drücken, doppelt drücken, halten. | “Multi Action” birkaç işi sırayla başlatır. “Key Logic” bir tuşa üç görev verir: bas, çift bas, basılı tut. | “Multi Action” starts several things in a row. “Key Logic” gives one key three jobs: press, double press, hold.
ss7 | Profile automatisch wechseln | Profilleri otomatik değiştir | Switch profiles automatically
ss7_d | Zahnrad, „Profile“, Profil wählen, Programm zuweisen. Das wechselt nur, wenn das Stream-Deck-Fenster geschlossen oder minimiert ist. Bei Apps aus dem Microsoft Store klappt es oft nicht. | Dişli simgesi, “Profiles”, profili seç, programı ata. Sadece Stream Deck penceresi küçültülmüş veya kapalıyken değişir. Microsoft Store uygulamalarında çoğu zaman çalışmaz. | Gear icon, “Profiles”, choose a profile, assign a program. It only switches while the Stream Deck window is minimised or closed. It often does not work with Microsoft Store apps.
ss8 | Sichern | Yedekle | Back it up
ss8_d | In den Einstellungen unter „Profile“ gibt es eine Sicherung für alle Profile. Mach sie vor jedem großen Umbau. | Ayarlarda “Profiles” altında tüm profiller için yedek var. Her büyük değişiklikten önce al. | In the settings under “Profiles” you can back up all profiles. Do it before every big change.
sd_plans | Drei fertige Belegungen als Idee | Fikir için üç hazır düzen | Three ready layouts as ideas
sd_plans_d | Klick auf eine Taste, dann steht rechts, wie du sie in der Elgato-Software einrichtest. | Bir tuşa tıkla, sağda Elgato yazılımında nasıl ayarlanacağı yazar. | Click a key and the right side tells you how to set it up in the Elgato software.
sd_p0 | Alltag | Günlük | Everyday
sd_p1 | Aufnehmen und Streamen | Kayıt ve yayın | Recording and streaming
sd_p2 | Lernen und Büro | Ders ve ofis | Study and office
sd_click | Klick links auf eine Taste. | Solda bir tuşa tıkla. | Click a key on the left.
sd_action | Aktion: | Eylem: | Action:
sp_browser | Browser | Tarayıcı | Browser
sp_mail | Mail | E-posta | Mail
sp_cal | Kalender | Takvim | Calendar
sp_files | Dateien | Dosyalar | Files
sp_calc | Rechner | Hesap | Calculator
sp_snip | Ausschnitt | Alıntı | Snip
sp_sleep | Ruhezustand | Uyku | Sleep
sp_play | Play / Pause | Oynat / dur | Play / pause
sp_s1 | Szene PC | PC sahnesi | PC scene
sp_s2 | Szene Kamera | Kamera sahnesi | Camera scene
sp_break | Pausenbild | Mola ekranı | Break screen
sp_rec | Aufnahme | Kayıt | Record
sp_live | Live gehen | Yayına gir | Go live
sp_mic | Mikro | Mikrofon | Mic
sp_cam | Kamera | Kamera | Camera
sp_cheer | Jubel | Alkış | Cheer
sp_fail | Fail-Ton | Hata sesi | Fail sound
sp_timer | Timer | Süre | Timer
sp_chat | Chat | Sohbet | Chat
sp_clip | Clip speichern | Klip kaydet | Save clip
sp_light | Licht | Işık | Light
sp_start | Alles starten | Hepsini başlat | Start all
sp_docs | Unterlagen | Belgeler | Documents
sp_learn | Lernseite | Ders sitesi | Study site
sp_notes | Notizen | Notlar | Notes
sp_focus | 25 Minuten | 25 dakika | 25 minutes
sp_block | Text-Baustein | Hazır metin | Text block
sp_addr | Meine Mail-Adresse | E-posta adresim | My mail address
sp_dict | Diktieren | Dikte | Dictate
sp_trans | Übersetzer | Çevirmen | Translator
sp_print | Drucken | Yazdır | Print
sp_meet | Meeting | Toplantı | Meeting
sp_logic | Kopieren / Einfügen | Kopyala / yapıştır | Copy / paste
sp_work | Arbeit starten | İşe başla | Start work
sp_prof | Anderes Profil | Başka profil | Other profile
sp_more | Mehr | Daha fazla | More
sh_app | Programm öffnen | Open Application | Open Application
sh_app_d | 1. Aktion auf die Taste ziehen.\n2. Unten das Programm aus der Liste wählen.\nDas Icon des Programms erscheint von selbst. | 1. Eylemi tuşa sürükle.\n2. Altta listeden programı seç.\nProgramın simgesi kendiliğinden gelir. | 1. Drag the action onto the key.\n2. Pick the program from the list below.\nThe program’s icon appears by itself.
sh_open | Öffnen | Open | Open
sh_open_d | 1. Aktion auf die Taste ziehen.\n2. Unten Datei oder Ordner wählen.\nGut für den Ordner, in dem du gerade am meisten arbeitest. | 1. Eylemi tuşa sürükle.\n2. Altta dosya veya klasörü seç.\nEn çok çalıştığın klasör için ideal. | 1. Drag the action onto the key.\n2. Choose a file or folder below.\nGood for the folder you work in most.
sh_web | Webseite | Website | Website
sh_web_d | 1. Aktion auf die Taste ziehen.\n2. Unten die Adresse einfügen, am besten aus dem Browser kopiert. | 1. Eylemi tuşa sürükle.\n2. Alta adresi yapıştır, en iyisi tarayıcıdan kopyala. | 1. Drag the action onto the key.\n2. Paste the address below, best copied from the browser.
sh_key | Hotkey | Hotkey | Hotkey
sh_key_d | 1. Aktion auf die Taste ziehen.\n2. Unten ins Feld klicken und das Kürzel einmal drücken.\nBeispiele: Strg+C kopiert, Win+Umschalt+S macht einen Ausschnitt, Win+H startet das Windows-Diktat, Strg+P druckt. | 1. Eylemi tuşa sürükle.\n2. Alttaki alana tıkla ve kısayola bir kez bas.\nÖrnekler: Ctrl+C kopyalar, Win+Shift+S alıntı yapar, Win+H Windows diktesini açar, Ctrl+P yazdırır. | 1. Drag the action onto the key.\n2. Click the field below and press the shortcut once.\nExamples: Ctrl+C copies, Win+Shift+S takes a snip, Win+H starts Windows dictation, Ctrl+P prints.
sh_text | Text | Text | Text
sh_text_d | 1. Aktion auf die Taste ziehen.\n2. Unten den Text eintragen.\n3. Cursor ins Zielfeld setzen und Taste drücken.\nKeine Passwörter eintragen. | 1. Eylemi tuşa sürükle.\n2. Alta metni yaz.\n3. İmleci hedef alana koy ve tuşa bas.\nŞifre yazma. | 1. Drag the action onto the key.\n2. Enter the text below.\n3. Put the cursor into the target field and press the key.\nDo not enter passwords.
sh_media | Multimedia | Multimedia | Multimedia
sh_media_d | 1. Aktion auf die Taste ziehen.\n2. Unten wählen: Wiedergabe, Titel vor oder zurück, lauter, leiser oder stumm. | 1. Eylemi tuşa sürükle.\n2. Altta seç: oynat, sonraki, önceki, ses aç, ses kıs veya sessiz. | 1. Drag the action onto the key.\n2. Choose below: play, next, previous, volume up, volume down or mute.
sh_sleep | Ruhezustand | Sleep | Sleep
sh_sleep_d | Schaltet die Anzeige des Stream Decks aus. Die nächste Taste weckt es wieder auf. Der PC bleibt an. | Stream Deck’in ekranını kapatır. Bir sonraki tuş onu uyandırır. Bilgisayar açık kalır. | Turns off the Stream Deck’s screen. The next key wakes it up. The PC stays on.
sh_sound | Audio abspielen | Play Audio | Play Audio
sh_sound_d | 1. Aktion aus „Soundboard“ auf die Taste ziehen.\n2. Unten die Tondatei wählen.\nDamit andere sie im Stream hören, muss das Ausgabegerät dort mit aufgenommen werden. | 1. “Soundboard” içinden eylemi tuşa sürükle.\n2. Altta ses dosyasını seç.\nYayında duyulması için çıkış aygıtı da kaydedilmeli. | 1. Drag the action from “Soundboard” onto the key.\n2. Choose the sound file below.\nFor others to hear it in a stream, that output device must be captured too.
sh_timer | Timer | Timer | Timer
sh_timer_d | 1. Aktion auf die Taste ziehen.\n2. Unten die Zeit einstellen.\nDie Restzeit läuft direkt auf der Taste. | 1. Eylemi tuşa sürükle.\n2. Altta süreyi ayarla.\nKalan süre doğrudan tuşta görünür. | 1. Drag the action onto the key.\n2. Set the time below.\nThe remaining time runs right on the key.
sh_plug | Plugin aus dem Marketplace | Marketplace eklentisi | Plugin from the Marketplace
sh_plug_d | 1. Marketplace öffnen und nach dem Programm oder der Lampe suchen, zum Beispiel OBS.\n2. Installieren. Die neuen Aktionen stehen danach rechts in der Liste.\n3. Auf die Taste ziehen und unten verbinden.\nManche Plugins kosten Geld, der Preis steht vorher dabei. | 1. Marketplace’i aç ve programı veya lambayı ara, örneğin OBS.\n2. Kur. Yeni eylemler sağdaki listede çıkar.\n3. Tuşa sürükle ve altta bağlan.\nBazı eklentiler ücretlidir, fiyatı önceden yazar. | 1. Open the Marketplace and search for the program or lamp, for example OBS.\n2. Install it. The new actions then appear in the list on the right.\n3. Drag one onto the key and connect it below.\nSome plugins cost money, the price is shown beforehand.
sh_multi | Multi-Aktion | Multi Action | Multi Action
sh_multi_d | 1. „Multi-Aktion“ auf die Taste ziehen und doppelt anklicken.\n2. Aktionen in der Reihenfolge untereinander ablegen.\n3. Mit „Verzögerung“ wartet der Ablauf, bis ein Programm offen ist.\nTeste jede Aktion erst einzeln. | 1. “Multi Action”ı tuşa sürükle ve çift tıkla.\n2. Eylemleri sırayla alt alta bırak.\n3. “Delay” ile program açılana kadar bekletebilirsin.\nHer eylemi önce tek tek dene. | 1. Drag “Multi Action” onto the key and double-click it.\n2. Drop the actions below each other in order.\n3. “Delay” makes it wait until a program is open.\nTest each action on its own first.
sh_folder | Ordner erstellen | Create Folder | Create Folder
sh_folder_d | 1. „Ordner erstellen“ auf die Taste ziehen.\n2. Doppelt anklicken, dann bist du im Ordner und hast neue leere Tasten.\nDie Zurück-Taste ist schon da. | 1. “Create Folder”ı tuşa sürükle.\n2. Çift tıkla, klasöre girersin ve yeni boş tuşların olur.\nGeri tuşu hazırdır. | 1. Drag “Create Folder” onto the key.\n2. Double-click it. You are now in the folder with new empty keys.\nThe back key is already there.
sh_logic | Key Logic | Key Logic | Key Logic
sh_logic_d | Eine Taste, drei Belegungen: einmal drücken kopiert, doppelt drücken fügt ein, halten markiert alles. Zieh „Key Logic“ auf die Taste und fülle die drei Felder. | Bir tuş, üç görev: bir kez basınca kopyalar, çift basınca yapıştırır, basılı tutunca tümünü seçer. “Key Logic”i tuşa sürükle ve üç alanı doldur. | One key, three jobs: press copies, double press pastes, hold selects all. Drag “Key Logic” onto the key and fill the three fields.
sh_prof | Profil wechseln | Switch Profile | Switch Profile
sh_prof_d | 1. Zuerst oben ein zweites Profil anlegen.\n2. „Profil wechseln“ auf die Taste ziehen und unten das Profil wählen.\nLeg auch im zweiten Profil eine Taste zurück an. | 1. Önce üstte ikinci bir profil oluştur.\n2. “Switch Profile”ı tuşa sürükle ve altta profili seç.\nİkinci profile de bir geri tuşu koy. | 1. First create a second profile at the top.\n2. Drag “Switch Profile” onto the key and choose the profile below.\nAdd a key back in the second profile too.
sh_page | Nächste Seite | Next Page | Next Page
sh_page_d | 1. Unter dem Deck mit dem Plus eine neue Seite anlegen.\n2. „Nächste Seite“ auf die Taste ziehen.\nAuf der zweiten Seite kommt „Vorige Seite“ an dieselbe Stelle. | 1. Deck’in altındaki artı ile yeni sayfa aç.\n2. “Next Page”i tuşa sürükle.\nİkinci sayfada aynı yere “Previous Page” koy. | 1. Add a new page with the plus below the deck.\n2. Drag “Next Page” onto the key.\nOn the second page, put “Previous Page” in the same spot.
sd_models | Welches Modell? | Hangi model? | Which model?
sd_models_d | Preise im deutschen Elgato-Shop am {0}. Sie ändern sich, dann war es vielleicht gerade ein Angebot. | Almanya Elgato mağazası fiyatları, {0}. Değişebilir, o gün indirim olmuş olabilir. | Prices in the German Elgato shop on {0}. They change, and some may have been on offer.
sm_15d | Für die meisten die beste Größe. | Çoğu kişi için en iyi boyut. | The best size for most people.
sm_6d | Zum Reinschnuppern, wenig Platz auf dem Tisch. | Denemek için, masada az yer kaplar. | To try it out, takes little desk space.
sm_8d | Für Büro und Schule. | Ofis ve okul için. | For office and school.
sm_32d | Alles auf einen Blick, ohne Ordner. | Klasörsüz, her şey bir bakışta. | Everything at a glance, without folders.
sm_8dp | Gut für Ton und Licht, weil man drehen kann. | Çevrilebildiği için ses ve ışıkta iyi. | Good for sound and light because you can turn it.
sm_36d | Für Schnitt und große Studios. | Kurgu ve büyük stüdyolar için. | For editing and big studios.
sm_32ds | Für feste Studios im Schrank. | Dolaba monte stüdyolar için. | For fixed studio racks.
sm_3p | Hände bleiben frei. | Ellerin serbest kalır. | Keeps your hands free.
sd_trouble | Wenn etwas nicht klappt | Bir şey çalışmazsa | If something does not work
sx1 | Taste reagiert in einem Programm nicht | Tuş bir programda tepki vermiyor | Key does nothing in one program
sx1_d | Läuft das Programm als Administrator, muss auch die Stream-Deck-Software als Administrator starten. | Program yönetici olarak çalışıyorsa Stream Deck yazılımı da yönetici olarak başlamalı. | If the program runs as administrator, the Stream Deck software must run as administrator too.
sx2 | Tasten sind schwarz oder zeigen nur das Logo | Tuşlar siyah veya sadece logo var | Keys are black or show only the logo
sx2_d | Prüfen, ob die Software läuft. Dann anderen USB-Anschluss, direkt am PC, und ein anderes Kabel testen. | Yazılımın çalıştığını kontrol et. Sonra bilgisayarda başka USB girişi ve başka kablo dene. | Check that the software is running. Then try another USB port directly on the PC and another cable.
sx3 | Profil wechselt nicht von selbst | Profil kendiliğinden değişmiyor | Profile does not switch by itself
sx3_d | Das Stream-Deck-Fenster schließen oder minimieren. Solange es offen ist, bleibt das Profil stehen. | Stream Deck penceresini kapat veya küçült. Açık kaldıkça profil değişmez. | Close or minimise the Stream Deck window. While it is open, the profile stays.
sx4 | Zwei Programme wollen das Deck | İki program deck’i istiyor | Two programs want the deck
sx4_d | Immer nur eins laufen lassen, zum Beispiel Elgato oder OpenDeck. | Her zaman yalnızca birini çalıştır, örneğin Elgato veya OpenDeck. | Run only one at a time, for example Elgato or OpenDeck.
sx5 | Ein Ablauf bricht mittendrin ab | Akış yarıda kalıyor | A routine stops halfway
sx5_d | Zwischen die Schritte eine „Verzögerung“ setzen. Programme brauchen oft ein paar Sekunden zum Öffnen. | Adımların arasına “Delay” koy. Programların açılması çoğu zaman birkaç saniye sürer. | Put a “Delay” between the steps. Programs often need a few seconds to open.
sd_honest | Und Pad Studio? | Peki Pad Studio? | And Pad Studio?
sd_honest_d | Pad Studio steuert das Stream Deck noch nicht. Beide laufen aber gut nebeneinander: das Deck mit der Elgato-Software, dein Pad mit Pad Studio. | Pad Studio henüz Stream Deck’i yönetmiyor. İkisi yan yana çalışır: deck Elgato yazılımıyla, pad’in Pad Studio ile. | Pad Studio does not control the Stream Deck yet. They work side by side: the deck with the Elgato software, your pad with Pad Studio.
kt_title | Tastaturen mit Drehregler | Döner düğmeli klavyeler | Keyboards with a knob
kt_d | Preise beim Hersteller am {0}, ohne Versand und Einfuhr. Achte beim Kauf auf das Tastenlayout deiner Sprache. Pad Studio steuert diese Tastaturen noch nicht. | Üretici fiyatları, {0}, kargo ve gümrük hariç. Alırken kendi dilinin tuş düzenine dikkat et. Pad Studio bu klavyeleri henüz yönetmiyor. | Maker’s prices on {0}, without shipping and import costs. Check for your keyboard layout before buying. Pad Studio does not control these keyboards yet.
kt_pro | Bestes Bastelgerät: Für Knopf und Display gibt es schon eigene Firmware von Bastlern. | Kurcalamak için en iyisi: düğme ve ekran için topluluk yazılımı var. | Best for tinkering: community firmware for the knob and display already exists.
kt_rk | Die Version mit Kabel ist ab Werk offen (QMK und VIA). | Kablolu sürüm fabrikadan açık (QMK ve VIA). | The wired version is open from the factory (QMK and VIA).
kt_via | Belegen im Browser mit VIA, ohne neue Firmware. | VIA ile tarayıcıda ayarlanır, yeni yazılım gerekmez. | Set up in the browser with VIA, no new firmware.
kt_ak | Freie Firmware nur für die erste Kabel-Version. Neuere haben andere Chips. | Serbest yazılım sadece ilk kablolu sürüm için. Yenilerinde başka çip var. | Free firmware only for the first wired version. Newer ones have other chips.
kt_fw | Firmware-Projekt | Yazılım projesi | Firmware project
kt_old | Ältere Billig-Tastaturen | Eski uygun klavyeler | Older budget keyboards
kt_old_d | Viele Modelle von Redragon, Royal Kludge und Ajazz haben einen Chip von Sonix, für den es offene Firmware gibt. Hersteller tauschen den Chip aber gern mitten in der Serie. Erst die Nummer prüfen, dann aufspielen. | Redragon, Royal Kludge ve Ajazz’ın birçok modelinde açık yazılımı olan Sonix çipi var. Üreticiler çipi seri ortasında değiştirebilir. Önce numarayı kontrol et, sonra yükle. | Many models by Redragon, Royal Kludge and Ajazz have a Sonix chip with open firmware. Makers sometimes swap the chip mid-series. Check the number first, then flash.
kt_list | Liste passender Modelle | Uygun modeller listesi | List of matching models
kt_logi | Logitech | Logitech | Logitech
kt_logi_d | Ein funktionierendes Projekt für eigene Firmware haben wir nicht gefunden. Umbelegen, Licht und Akku gehen aber ohne neue Firmware, weil die Sprache der Geräte (HID++) großteils bekannt ist. | Çalışan bir özel yazılım projesi bulamadık. Ama tuş atama, ışık ve pil yeni yazılım olmadan mümkün, çünkü cihazların dili (HID++) büyük ölçüde biliniyor. | We found no working custom firmware project. Remapping, lighting and battery work without new firmware though, because the devices’ language (HID++) is largely known.
kt_warn | Vor dem Aufspielen | Yüklemeden önce | Before flashing
kt_warn_d | Passt die Firmware nicht genau, kann die Tastatur unbrauchbar werden. Die Garantie ist danach meist weg. | Yazılım tam uymuyorsa klavye kullanılamaz hale gelebilir. Garanti genelde biter. | If the firmware does not match exactly, the keyboard can become unusable. The warranty is usually gone afterwards.
""";
    }
}
