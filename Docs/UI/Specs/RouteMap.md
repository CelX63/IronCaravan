# RouteMap

Durum: **onaylandı ve kuruldu** · tasarım onaylandı (2026-12-27)

## Amaç ve bağlam
- PDF: "The map draws the fastest route around stormy lines."
- Ne zaman görünür: `Station`da DEPART'a basınca. Durum: `Paused`.
- Tren seçilen şehre gider. Ana eylem: DEPART.
- Tasarım: `Docs/UI/Designs/RouteMap.png` (yerelde çizildi).
- Yığındaki yeri: oyunun üstündeki ilk ekran.

## Düzen (1920×1080)
Konumlar panelin sol üst köşesinden.

| Bölge | Konum | Boyut | İçerik |
|---|---|---|---|
| Panel | ekranın ortası | 1824×984 | Ahşap çerçeveli kâğıt |
| Başlık | üstten 63, ortalı | 90 px yazı | ROUTE MAP |
| Ayraç | 72, 162 | 1680×6, Shade | |
| Harita | 72, 204 | 1212×732 | Light zemin, 3 px Edge çerçeve |
| Kalkış | 1356, 210 | 396 genişlik | FROM (Dim), altında istasyon adı |
| Varış | 1356, 303 | 396 genişlik | TO (Dim), altında istasyon adı |
| Ayraç | 1356, 387 | 396×3, Shade | |
| Süre | 1356, 414 | 396 genişlik | FASTEST ROUTE (Dim), altında 60 px Rust yazıyla 26 MIN |
| Duraklar | 1356, 522 | 396 genişlik, satır 33, 5 satır | Sıra, ad, varış dakikası (sağa yaslı) |
| Ayraç | 1356, 690 | 396×3, Shade | |
| Bilet | 1356, 714 | 396 genişlik | FARE FOR EACH (Dim), sağda bilet |
| DEPART | 1356, 762 | 396×84 | |
| BACK | 1356, 876 | 396×60 | |
| Açıklama | 99, 231 | satır 39 | YOUR ROUTE, STORM, NO TRACK |
| İpucu | 102, 903 | | BUILD THE CANYON TO REACH OLD BRIDGE; ray gelince kaybolur |

Ekran oranı kuralı `Market` ile aynıdır (Canvas Scaler: Expand).

### İstasyonlar
Merkezler, panelin sol üst köşesinden:

| İstasyon | Merkez | İstasyon | Merkez |
|---|---|---|---|
| SALT JUNCTION | 222, 564 | DUST WELLS | 762, 294 |
| NORTH MINE | 492, 294 | COAL HILL | 762, 564 |
| IRON GATE | 492, 564 | OLD BRIDGE | 762, 834 |
| RED CANYON | 492, 834 | EAST PORT | 1092, 564 |

### Hatlar
| Hat | Dakika | Hat | Dakika |
|---|---|---|---|
| SALT JUNCTION – IRON GATE | 9 | DUST WELLS – EAST PORT, kırılma 822, 294 | 9 |
| SALT JUNCTION – NORTH MINE | 8 | COAL HILL – EAST PORT | 11 |
| SALT JUNCTION – RED CANYON | 12 | COAL HILL – OLD BRIDGE | 7 |
| NORTH MINE – DUST WELLS | 6 | RED CANYON – OLD BRIDGE | 10 |
| IRON GATE – DUST WELLS | 8 | OLD BRIDGE – EAST PORT, kırılma 822, 834 | 12 |
| IRON GATE – COAL HILL | 9 | | |

Çizgiler yalnızca yatay, dikey ve 45° gider. Çapraz çizgi 3 px'lik basamaklarla çizilir, yumuşatma yok.

## Öğeler
| Öğe | Metin | Durumlar |
|---|---|---|
| StationMarker (36×36) | istasyon adı | normal: Paper · rotada: Rust · hover: Glow · varış: Rust ve 60×60 Orange çerçeve |
| Tren simgesi (48×36) | | Trenin bulunduğu istasyonda |
| Line | dakika | normal: 9 px Edge · rotada: 15 px Orange, 3 px Ink kenar · fırtınalı: 9 px kesikli Bad · raysız: kesikli Shade |
| StormTag | fırtınadaki dakika veya CLOSED | Yalnızca fırtınalı hatta; fırtına simgesi ve Bad yazı |
| DepartButton (Button / Main) | DEPART | normal, hover, basılı, odak, yol yokken pasif |
| BackButton (Button / Normal) | BACK | normal, hover, basılı, odak |

Fırtınalı hat rotadaysa rota gibi turuncu çizilir, fırtına simgesi ve Bad renkli süresi kalır.

### Boş durum
Bütün yollar kapalıysa rota çizilmez, süre yerine NO ROUTE yazar ve durak listesi boş kalır.

## İstek tablosu
| Girdi | Sinyal | Sonuç |
|---|---|---|
| DEPART (istasyon paneli) | DepartRequested | `RouteMap` yığına eklenir, oyun durur. Durum: `Paused` |
| DEPART (harita) | DepartRequested | Yolculuk başlar, `World` açılır. Durum: `Playing` |
| İstasyona tıklama veya ok tuşları, WASD | DestinationChanged(istasyon) | Varış değişir; rota, süre ve duraklar hemen yenilenir |
| BACK veya Esc | BackRequested | `RouteMap` yığından çıkar, istasyona dönülür. Durum: `Playing` |

## Kurallar
- Rota `FastestRoute.Find` (Dijkstra) ile bulunur. Hattın süresi = dakika × fırtına çarpanı.
- Kalkış, trenin bulunduğu şehirdir ve varış olarak seçilemez.
- İlk varış EAST PORT'tur. Tren EAST PORT'taysa ilk varış başka bir şehirdir.
- Oyun durduğu için harita açıkken hava değişmez. Harita her açılışta o anki havayı okur.
- OLD BRIDGE'e giden üç hattın rayı, kanyon tamamlanana kadar yoktur; rota onları kullanmaz.
- Bilet = açık havadaki en kısa süre, dakika başına 1 altın. Fırtına yolu uzatır, bileti değiştirmez.

### Fırtınalar
Süreler sefer başlayınca işler ve şehirler arasında sürer, hepsi 60 saniyede bir tekrarlanır.

| Hat | Başlangıç | Süre | Etki |
|---|---|---|---|
| NORTH MINE – DUST WELLS | 10. sn | 40 sn | CLOSED |
| COAL HILL – EAST PORT | 20. sn | 30 sn | ×2 |
| SALT JUNCTION – IRON GATE | 35. sn | 15 sn | ×2 |

EAST PORT rotasının beklenen sonucu:

| Saniye | Rota | Dakika |
|---|---|---|
| 0–10 | NORTH MINE, DUST WELLS | 23 |
| 10–35 | IRON GATE, DUST WELLS | 26 |
| 35–50 | IRON GATE, DUST WELLS (ilk hat ×2) | 35 |
| 50–70 | NORTH MINE, DUST WELLS | 23 |

## Gezinme
- İlk odak: DEPART. Sol tuşu haritadaki varış istasyonuna geçer.
- Haritada ok tuşu, o yöndeki komşu istasyona geçer ve onu varış yapar. Trenin bulunduğu şehir atlanır.
- EAST PORT'ta sağ tuşu DEPART'a döner. Diğer uçlarda durur.
- DEPART'ın altında BACK vardır.

| İstasyon | Yukarı | Aşağı | Sol | Sağ |
|---|---|---|---|---|
| SALT JUNCTION | NORTH MINE | RED CANYON | – | IRON GATE |
| NORTH MINE | – | IRON GATE | SALT JUNCTION | DUST WELLS |
| DUST WELLS | – | COAL HILL | NORTH MINE | EAST PORT |
| IRON GATE | NORTH MINE | RED CANYON | SALT JUNCTION | COAL HILL |
| COAL HILL | DUST WELLS | OLD BRIDGE | IRON GATE | EAST PORT |
| RED CANYON | IRON GATE | – | SALT JUNCTION | OLD BRIDGE |
| OLD BRIDGE | COAL HILL | – | RED CANYON | EAST PORT |
| EAST PORT | DUST WELLS | OLD BRIDGE | COAL HILL | DEPART |

## Hareket ve ses
- Giriş: panel 48 px aşağıdan 0,20 sn'de kayar. Çıkış: 0,15 sn.
- Rota hemen değişir, animasyonu yok. Düğme ve istasyonda telgraf tıkı, ekran geçişinde kâğıt sesi.

## Veri
| Alan | Kaynak |
|---|---|
| İstasyon adı ve yeri, hat, dakika | Yeni `RouteMapDefinition` ScriptableObject. PDF değer vermediği için tasarımdaki örnek değerler kullanılır |
| Fırtınalar | `StormDefinition`; hattı tamamen kapatma seçeneği eklenir |
| Anlık hava | `Expedition` içindeki `Weather` |
| Rota ve süre | `FastestRoute` |
| Bilet | `FareBook` |

## Erişilebilirlik
- En küçük metin 30 px. Kontrast: Ink / Light 11,9; Bad / Light 6,9; Dim / Paper 5,4; Rust / Paper 4,7. Çizgiler (sınır 3:1): Edge / Light 4,4; Orange / Light 3,3.
- Fırtına renge ek olarak kesikli çizgi, simge ve yazıyla; rota kalınlık ve koyu kenarla belli olur.

## Kabul kriterleri
- [x] 1920×1080 ekran görüntüsü tasarımla örtüşüyor
- [x] 16:10, 21:9 ve 1280×720'de panel taşmıyor
- [x] Rota, yukarıdaki dört zaman aralığında beklenen yolu ve dakikayı gösteriyor
- [x] 7 varışın hepsinde duraklar 5 satıra sığıyor
- [x] Fare ve klavye aynı varışı seçiyor
- [x] OLD BRIDGE seçilince NO ROUTE yazıyor, DEPART pasif
- [x] Esc ve BACK istasyon paneline dönüyor
- [x] Ekran açıkken Update'te 0 B GC (yazı değişirken TMP yalnızca Editor'de bellek ayırır)
