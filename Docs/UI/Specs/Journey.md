# Journey

Durum: **onaylandı ve kuruldu** (2026-12-27)

## Amaç ve bağlam
- Ne zaman görünür: `World` sahnesinde yolculuk boyunca, üstte. Durum: `Playing`. Tıklanmaz.
- Tasarım: `Docs/UI/Designs/Journey.png`. Kamera, pikseller eşit kalsın diye istasyondakiyle aynı uzaklıktadır; tasarımda tren daha yakındır.

## Düzen (1920×1080, şeridin sol üst köşesinden)
Şerit ekranın üstünde ortalı, üstten 48; 1320×186.

| Bölge | Konum | İçerik |
|---|---|---|
| Üst satır | 36 | Kalkış (sol), NEXT şehir ve kalan dakika (orta), varış (sağ) |
| Çubuk | 48, 78; 1224×30 | Gidilen yol Orange, fırtınalı hat Bad, duraklar Ink, tren işareti Glow |
| Alt satır | 132 | GOLD, yolcu ve vagon sayısı, STORM AHEAD |
| Uyarı | 390, 198; 540×60 | HOLD Q TO TURN BACK TIME, Rust zemin |

## Kurallar
- Bir dakika 12 birim yoldur; tam hızda yaklaşık 3 saniye.
- STORM AHEAD yalnızca önde fırtınalı hat varken görünür. Fırtınalı hatta tren yavaşlar, durmaz.
- Vagon kopunca yolcu ve vagon sayısı hemen düşer.
- Uyarı, vagon kopunca çıkar; vagonlar geri gelince veya kopuştan 10 saniye sonra kaybolur.
- Son durakta ekran kararır ve `Arrival` açılır.

## Kabul kriterleri
- [x] 1920×1080, 21:9 ve 4:3'te şerit taşmıyor
- [x] Her rota rayın uzunluğuna sığıyor
- [x] Yolculuk sırasında 0 B GC
