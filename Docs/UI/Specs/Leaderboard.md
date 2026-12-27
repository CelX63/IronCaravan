# Leaderboard

Durum: **onaylandı ve kuruldu** · tasarım onaylandı (2026-12-27)

## Amaç ve bağlam
- Ne zaman görünür: `Market` ekranında LEADERBOARD seçilince. Durum: `Paused`.
- Ana eylem: BACK.
- Tasarım: `Docs/UI/Designs/Leaderboard.png` (Figma kullanım sınırı dolu olduğu için yerelde çizildi). Görüntüdeki istasyon yalnızca örnek arka plandır.
- Yığındaki yeri: `Market`in üstünde. Pazar panelinin kenarda görünmemesi için `Market` bu sırada gizlenir.

## Düzen (1920×1080)
Konumlar panelin sol üst köşesinden.

| Bölge | Konum | Boyut | İçerik |
|---|---|---|---|
| Panel | ekranın ortası | 1080×984 | Ahşap çerçeveli kâğıt |
| Başlık | üstten 63, ortalı | 90 px yazı | LEADERBOARD |
| Ayraç | 72, 162 | 936×6, Shade | |
| Sütun adları | 72, 222 | 900 genişlik, 30 px yazı, Dim | RANK, TRADER, PROFIT |
| Satırlar | 72, 276 | 900×480, satır 60 | 8 satır görünür, altta 3 px Shade çizgi |
| Kaydırma çubuğu | 990, 276 | 18×480, tutamaç en az 36 | |
| BACK | 342, 828 | 396×84 | |

Sütunlar (tablonun solundan): RANK 24, TRADER 192, YOU 420, PROFIT sağdan 24 ve sağa yaslı.

Ekran oranı kuralı `Market` ile aynıdır (Canvas Scaler: Expand).

## Öğeler
| Öğe | Bileşen | Metin | Durumlar |
|---|---|---|---|
| TraderRow | satır | veriden | normal, oyuncu (Light zemin ve YOU yazısı) |
| BackButton | Button / Main | BACK | normal, hover, basılı, odak |

## İstek tablosu
| Girdi | Sinyal | Sonuç |
|---|---|---|
| Fare tekerleği, yukarı/aşağı ok, W/S | ScrollRequested | Liste satır satır kayar, uçlarda durur |
| BACK veya Esc | BackRequested | `Leaderboard` yığından çıkar, `Market` geri gelir. Durum: `Paused` |

## Kurallar
- 10.000 tüccar listelenir (PDF: "10,000+ row leaderboard").
- Sıra kâra göre azalandır, eşitlikte ada göre.
- Yalnızca görünen 8 satır çizilir; kaydırınca aynı satırların yazısı değişir.
- Liste oyuncunun satırında açılır.

## Gezinme
- Tek düğme BACK, odak hep ondadır. Enter veya Space seçer, Esc önceki ekrana döner.
- Yukarı/aşağı tuşları odağı değil listeyi hareket ettirir.

## Hareket ve ses
- Giriş: panel 48 px aşağıdan 0,20 sn'de kayar. Çıkış: 0,15 sn. Liste satır satır atlar, yumuşatma yok.
- Düğmede telgraf tıkı, ekran geçişinde kâğıt sesi.

## Veri
| Alan | Kaynak |
|---|---|
| Tüccar adı ve kârı | Örnek veri: ad listesi ve sıra numarası (KEMAL 0417), sabit tohumla üretilen kâr |
| Oyuncu | NEVRA; kâr = biletler + mal satışı − mal alışı (`Expedition.Profit`). Atölye harcaması kârdan düşmez |
| Sıra | `MarketBoard.RankTraders` |

## Erişilebilirlik
- En küçük metin 30 px. Kontrast: Ink / Paper 9,8; Ink / Light 11,9; Good / Light 6,1; Dim / Paper 5,4.
- Oyuncunun satırı renge ek olarak YOU yazısıyla belli olur.

## Kabul kriterleri
- [x] 1920×1080 ekran görüntüsü tasarımla örtüşüyor
- [x] 16:10, 21:9 ve 1280×720'de panel taşmıyor
- [x] 10.000 satır doğru sırada; ilk ve son satıra kaydırılabiliyor
- [x] Oyuncunun satırı doğru sırada YOU ile görünüyor
- [x] BACK ve Esc pazara dönüyor, odak LEADERBOARD düğmesinde
- [x] Kaydırırken takılma yok, Update'te 0 B GC (yazı değişirken TMP yalnızca Editor'de bellek ayırır)
