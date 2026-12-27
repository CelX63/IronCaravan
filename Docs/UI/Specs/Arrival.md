# Arrival

Durum: **onaylandı ve kuruldu** (2026-12-27)

## Amaç ve bağlam
- Ne zaman görünür: tren varınca, `Station` sahnesinin üstünde. Durum: `Paused`.
- Ana eylem: ENTER STATION. Tasarım: `Docs/UI/Designs/Arrival.png`.

## Düzen (1920×1080, panelin sol üst köşesinden)
Panel ekranın ortasında, 714×660.

| Bölge | Konum | İçerik |
|---|---|---|
| Şehir | üstten 54, 60 px yazı | DUST WELLS |
| Alt başlık | 114 | YOU ARRIVED (Dim) |
| Gelirler | 72, 198 / 252 | "4 FARES" 56, GOVERNOR 70 |
| Kayıp | 72, 306 | WAGONS LOST; 0 ise Good, değilse Bad |
| Altın | 72, 390 | GOLD, Rust |
| ENTER STATION | 159, 510 | 396×84, Main |

## Kurallar
- Yolcu geliri = yolcu × bilet. Vali beş bilet öder.
- Kopan vagon, içindeki yolcuların biletiyle birlikte kaybedilir.
- ENTER STATION paneli kapatır, odak istasyon panelindeki DEPART'a geçer.

## Kabul kriterleri
- [x] 1920×1080 görüntüsü tasarımla örtüşüyor; 21:9 ve 4:3'te panel taşmıyor
- [x] Gelirler `Expedition` hesabıyla aynı
