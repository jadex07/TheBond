# The Spark Between Us — Game Design Document

**Takım:** Freak Labs · **Jam:** Kingdom Jam 2026 · **Tema:** The Bond
**Tür:** 2D yandan görünüm, iki karakterli bulmaca-platform · **Platform:** WebGL (Unity 6.7)

## Oyun fikri
Bir laboratuvarda tutulan iki robot birlikte kaçmaya çalışır. Hiçbiri tek başına çıkamaz: biri güçlü ama hantal, diğeri küçük ve çevik. Oyuncu iki robot arasında geçiş yaparak yeteneklerini birleştirir ve bölümleri geçer.

## Karakterler
- **Büyük mavi robot:** Ağır kutuları iter, kapıları kaldırır, terminalleri hack'ler. Öfke modunda engelleri yumruklayarak kırar.
- **Küçük pembe robot:** Tekerlekleriyle hızlıdır. Top formuna girip dar havalandırma kanallarından geçer, ızgaraları kaynakla açar, büyük robotun omzuna çıkarak taşınır.

## Tema bağlantısı
"The Bond" iki robot arasındaki bağdır. Robotlar arasında görünen bir bağ ışığı vardır. Bulmacalar ancak ikisinin yetenekleri birlikte kullanıldığında çözülür. Son bölümde küçük robot kaçırılır ve büyük robot öfkeyle onu kurtarmaya koşar; bağ, hikâyenin duygusal merkezidir.

## Temel döngü
Bölümü keşfet → engeli gör → hangi robotun ne yapabileceğini düşün → robotlar arasında geçiş yapıp yetenekleri birleştir → kapıyı aç, ilerle → bölüm çıkışına iki robot birlikte ulaş.

## Mekanikler
Ağır kutu itme, basınç plakaları, kollar, lazer kapılar, hack ve kablo bağlama mini oyunları, havalandırma kanalları, kaynakla açılan ızgaralar, kırılgan zeminler, omuzda taşınma, kontrol noktaları, üç ışıklı kapı. Robotlar düşünce balonlarıyla (emote) duygularını gösterir.

## İlerleyiş
- **Bölüm 1:** Hücreden kaçış. Temel hareket, robot değiştirme ve iş birliği öğretilir.
- **Bölüm 2:** Laboratuvar bulmacaları. Hack, kablo, havalandırma ve kaynak birlikte kullanılır.
- **Bölüm 3:** Küçük robot kaçırılır, büyük robot öfke koşusuyla engelleri kırar, onu kurtarır. İkisi birlikte üç ışıklı kapıdan çıkar.

## Kontroller
A/D veya ok tuşları: hareket · Space: zıplama · Tab: robot değiştir · E: etkileşim · W/S: top formu ve omuz · R: yeniden başla · Esc: mini oyundan çık

## Görsel ve ses
Tüm çizimler ekip tarafından elle yapıldı: endüstriyel, karanlık laboratuvar ve sıcak bağ ışığı. Sesler mekanik ve metalik; yapay zekâ kullanımı ve harici kaynaklar BEYAN.md dosyasında.
