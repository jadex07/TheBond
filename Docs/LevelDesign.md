# The Bond — Bölüm Tasarımı

Kingdom Jam 2026, tema "The Bond". Yandan görünüm, iki robot, Tab ile geçiş.

## İlkeler

- **Ayrıl ve birbirinin yolunu aç:** Her bulmacada robotlar ayrılır, birinin eylemi diğerinin yolunu açar.
- **Önce öğret, sonra birleştir, sonra boz:** Mekanik tek başına öğretilir, sonra başka bir mekanikle birleşir, en son beklenmedik biçimde kullanılır.
- **Bir nesne iki kez:** Aynı nesne bir bölümde iki farklı işe yarar (kutu önce basamak, sonra ağırlık).
- **Tek yönlü düşüşler:** Robotları ayırmanın ucuz yolu. Geri dönüş yolu öbür robottan gelir.
- **Bölüm uzatmak, yeni bölüm eklemekten ucuz:** 5 bölüm kalır, gerekirse oda eklenir.

## Robotlar ve kontroller

| | Büyük (mavi) | Kız (pembe) |
|---|---|---|
| Güç | Hack (terminal), ağır kapı tutma, kutu itme | Top hali (alçak tünel, vent), kaynak, kablo paneli |
| Özel | Kızı omzunda taşır | W/↑: yanındaysa omza tırmanır. Space: omuzdan zıplar (yüksek vent). Space+A/D: iner |

Tab: robot değiştir. E: etkileşim.

## 1. Uyanış — tanışma, hareket, Tab

1. **A odası:** Büyük robot kızı omzuna alır, kız oradan yüksek vente zıplar.
2. Kız vent boyunca duvarın üstünden geçer. Bu sırada büyük robot B'de kapının önüne yürür.
3. Kız C odasına düşer (tek yönlü) ve şalteri çeker.
4. A–B kapısı açılır, ikisi B'de buluşur.
5. **Taşıma öğretilir:** Kız büyüğün omzuna biner, büyük robot onu sağdaki vente / çıkışa taşır.

## 2. Merak — kız önde: top hali, karanlık vent, kablo

1. Kız top olup yerdeki alçak tünele girer. İçerisi karanlık, yalnız kendi ışığı yanar.
2. **Panel 1 (kablo)** çözülür. Lazer kapanmaz; onun yerine asansör iner (beklenti bozulur).
3. Büyük robot asansörle üst kata çıkar.
4. Üst katta kızı omzunda yüksek vente taşır, kız ilerleyip panel 2'ye ulaşır.
5. **Panel 2** çözülür, çıkıştaki lazer kapanır, ikisi çıkışta buluşur.

## 3. Koruma — büyük robotun gücü ve hack, sonunda kaçırılma

1. Büyük robot **ağır kapıyı** tutar, kız altından kablo odasına girer.
2. Kız kabloyu çözer, terminalin önündeki lazer kapanır. Büyük robot kapıyı bırakır, kız içeride kalır.
3. Büyük robot terminalde **hack (OPEN)** çözer.
4. Kızın odasının kapısı açılır: birbirlerini kurtarırlar.
5. **Kutu odası (bir nesne iki kez):** Kutu önce basamak (kutu → büyüğün omzu → yüksek çıkıntı), sonra basınç plakasına ağırlık olur.
6. **Takviyeli duvar ve kaçırılma:** Büyük robot duvarı iter ama kıpırdatamaz. Kısa nefes anı, ardından kız kaçırılır.

## 4. Öfke — 60–90 saniye, kontrol tek robotta

- Tab çalışmaz ("sinyal yok"). Büyük robot kırmızıya döner (`RobotSkin.raging`).
- Borudaki pembe ışık / iz yolu gösterir.
- Ağır kapı tek yumrukta uçar: ekran sarsıntısı + kısa donma (hitstop).
- Önceki bölümlerin lazerleri ve kutuları durmadan parçalanır.
- 3. bölümdeki takviyeli duvar 3 vuruşta yıkılır.
- **Kapsül:** Büyük robot yumruğunu kaldırır ama vurmaz; E basılı tutarak camı nazikçe kaldırır. Kırmızı maviye döner.

## 5. Kaçış — tek büyük döngü, her şey birlikte

Son kapı için iki kanadın da çalışması gerekir.

1. **Sol kanat:** Kız karanlık vent labirentinden geçer, tek yönlü düşüşle odaya iner, kablo bulmacasını çözer. Sağ kanattaki asansör çalışır; kız odada kilitli kalır.
2. **Sağ kanat:** Büyük robot asansörle çıkar, terminalde hack yapar. Kızın kapısı açılır.
3. **Basınç plakası kapısı:** Büyük robot plakada durur, kapı açık kalır, kız geçer. Kız içeriden şalterle büyüğe yolu açar.
4. **Son kapı:** Önce BOND hack'i (büyük), ardından kaynak (kız). İkisi de kapının önünde.
5. **Outro:** Dışarı çıkarlar, kız büyüğün omzunda, gün doğumu.

## Durum

| Parça | Durum |
|---|---|
| Hareket, Tab, top hali, vent, karanlık | Hazır |
| Kablo paneli, hack (CableGame / HackGame), kapı, lazer, ağır kapı, kutu | Hazır |
| Omuzda taşıma ve tırmanma (`ShoulderRide`) | Hazır |
| Büyük robot çizimleri: normal, öfke, sola bakış (`RobotSkin`) | Hazır |
| Basınç plakası | Yapılacak |
| Asansör platformu | Yapılacak |
| Bölüm çıkışı (`LevelExit`), ipucu bölgesi (`HintZone`) | Yapılacak |
| L1–L5 sahneleri | Yapılacak |
| L3 kaçırılma, L4 öfke modu + kırılabilirler + sarsıntı/hitstop | Yapılacak |
| Son kapı: BOND hack + kaynak | Yapılacak |
| Kız robot çizimi | Çizim bekleniyor |
