# The Spark Between Us — Yapay Zekâ Kullanımı ve Harici Kaynak Beyanı

Kingdom Jam 2026 · Tema: "The Bond" · Oyun: The Spark Between Us · Motor: Unity 6.7 LTS (URP 2D)

## 1. Yapay zekâ kullanımı

| Alan | Kullanılan araç | Ne ölçüde |
|---|---|---|
| Oyun fikri, tema yorumu, mekanik ve bölüm tasarımı | — | Ekip. |
| Kodlama (`Assets/Scripts`) | Claude Code (Anthropic) | Yüksek. Scriptlerin büyük kısmı ekibin tarif ettiği mekaniklere göre Claude ile yazıldı; ekip test edip yönlendirdi. |
| Sahne kurulumu | Claude Code | Orta. Ekibin bölüm planlarına göre nesnelerin yerleşimi, collider ve ışık ayarları Claude'un Unity editör komutlarıyla yapıldı. |
| Animasyon | Claude Code, Gemini (Antigravity) | Orta. Robot animasyonları kodla (prosedürel) yapıldı; pençe yumruğu animasyonu Gemini ile yazıldı. Çizimler ekibe ait. |
| Ses efektleri | Claude Code | Yüksek. Ses efektlerinin çoğu, Claude'un yazdığı ses sentezi scriptleriyle üretildi (bkz. bölüm 3). |
| Görseller | — | Yok. Tüm karakter, arka plan ve nesne çizimleri ekip tarafından elle yapıldı. Claude yalnızca bu çizimleri kırptı, döşenebilir hâle getirdi ve oyuna aktardı. |
| Trailer / oynanış videosu | Yapay zekâ destekli video aracı | Orta. Görüntüler oyunun kendi oynanışından kaydedildi; kurgu yapay zekâ ile yapıldı. Görüntü üretimi yok. |
| Basit kod üretimi görseller | Claude Code | Çok az: kablo paneli çerçevesi (vidalı metal çerçeve, içindeki boru parçaları ekip çizimi), lazer ışını için 16×16 beyaz kare, kapı içi siyah dolgu. |

AI, oyunun sanat dilinde ve eğlence konseptinde baskın değildir: fikir, mekanikler, bölüm tasarımı ve tüm çizimler ekibe aittir.

## 2. Harici kaynaklar

| Dosya | Kaynak | Lisans | Link |
|---|---|---|---|
| `big_step_1…5` (heavywalk.mp3) | Pixabay — "Heavy walking footsteps" | Pixabay Content License | https://pixabay.com/sound-effects/film-special-effects-heavy-walking-footsteps-352771/ |
| `big_rage_step_1…10` (dragemodwalking.mp3) | Pixabay — "Robot heavy mechanical footsteps" | Pixabay Content License | https://pixabay.com/sound-effects/film-special-effects-robot-heavy-mechanical-footsteps-194039/ |
| `lift_door_start`, `lift_door_loop` | Pixabay — "Large metal lift door opening" | Pixabay Content License | https://pixabay.com/sound-effects/film-special-effects-large-metal-lift-door-openingwav-14459/ |

Kullanılan Unity paketleri (2D Animation, PSD Importer, Input System, URP vb.) Unity'nin resmî paketleridir.

## 3. Sentezle üretilen sesler (Claude scriptleri)

land_heavy, wheel_servo_loop, ball_transform, weld_loop, sparks, metal_clank, hack_beep, hack_error, hack_success, pipe_rotate, circuit_complete, door_open, door_close, pressure_plate, laser_hum_loop, lever, floor_crack, floor_collapse, retry, bond_hum_loop, lab_ambience_loop, alarm_loop, switch_robot, ui_click
