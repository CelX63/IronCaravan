# RouteMap

Durum: **onaylandı ve kuruldu** · tasarım onaylandı (2026-12-27)

## Amaç ve bağlam
- PDF: "The map draws the fastest route around stormy lines."
- Ne zaman görünür: `World`de yolculuk modunda R'ye basınca. Durum: `Paused`.
- Harita yalnızca rota önerir, treni başka şehre götürmez.
- Ana eylem: BACK.
- Tasarım: `Docs/UI/Designs/RouteMap.png` (yerelde çizildi). Arka plandaki istasyon yalnızca örnektir.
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
| Duraklar | 1356, 522 | 396 genişlik, satır 39, 4 satır | Sıra, ad, varış dakikası (sağa yaslı) |
| Ayraç | 1356, 684 | 396×3, Shade | |
| Açıklama | 1356, 714 | 396 genişlik, satır 42 | YOUR ROUTE, STORMY LINE |
| BACK | 1356, 852 | 396×84 | |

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
| SALT JUNCTION – IRON GATE (trenin hattı) | 9 | DUST WELLS – EAST PORT, kırılma 822, 294 | 9 |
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
| Tren simgesi (48×36) | | Her zaman kalkış istasyonunun üstünde |
| Line | dakika | normal: 9 px Edge · rotada: 15 px Orange, 3 px Ink kenar · fırtınalı: 9 px kesikli Bad |
| StormTag | fırtınadaki dakika veya CLOSED | Yalnızca fırtınalı hatta; fırtına simgesi ve Bad yazı |
| BackButton (Button / Main) | BACK | normal, hover, basılı, odak |

Fırtınalı hat rotadaysa rota gibi turuncu çizilir, fırtına simgesi ve Bad renkli süresi kalır.

### Boş durum
Bütün yollar kapalıysa rota çizilmez, süre yerine NO ROUTE yazar ve durak listesi boş kalır.

## İstek tablosu
| Girdi | Sinyal | Sonuç |
|---|---|---|
| R (yolculukta) | MapRequested | `RouteMap` yığına eklenir, oyun durur. Durum: `Paused` |
| İstasyona tıklama veya ok tuşları, WASD | DestinationChanged(istasyon) | Varış değişir; rota, süre ve duraklar hemen yenilenir |
| BACK veya Esc | BackRequested | `RouteMap` yığından çıkar, yolculuk sürer. Durum: `Playing` |

## Kurallar
- Rota `RoutePlanner.TryFindFastest` (Dijkstra) ile bulunur. Hattın süresi = dakika × fırtına çarpanı.
- Kalkış her zaman SALT JUNCTION'dır ve varış olarak seçilemez.
- İlk varış EAST PORT'tur. Seçim, `World` açık kaldıkça korunur.
- Oyun durduğu için harita açıkken hava değişmez. Harita her açılışta o anki havayı okur.
- R, ray editöründe (orada parça döndürür), duraklatmada, başka bir ekran açıkken ve geri sararken haritayı açmaz. Tren kopukken açar.

### Fırtınalar
Süreler `World`e girince başlar, hepsi 60 saniyede bir tekrarlanır.

| Hat | Başlangıç | Süre | Etki |
|---|---|---|---|
| NORTH MINE – DUST WELLS | 10. sn | 40 sn | CLOSED |
| COAL HILL – EAST PORT | 20. sn | 30 sn | ×2 |
| SALT JUNCTION – IRON GATE | 35. sn | 15 sn | ×2; `World`de görünen, treni yavaşlatan fırtına (şimdiki haliyle aynı) |

EAST PORT rotasının beklenen sonucu:

| Saniye | Rota | Dakika |
|---|---|---|
| 0–10 | NORTH MINE, DUST WELLS | 23 |
| 10–35 | IRON GATE, DUST WELLS | 26 |
| 35–50 | RED CANYON, OLD BRIDGE | 34 |
| 50–70 | NORTH MINE, DUST WELLS | 23 |

## Gezinme
- İlk odak: BACK. Sol tuşu haritadaki varış istasyonuna geçer.
- Haritada ok tuşu, o yöndeki komşu istasyona geçer ve onu varış yapar. SALT JUNCTION atlanır.
- EAST PORT'ta sağ tuşu BACK'e döner. Diğer uçlarda durur.
- BACK'te Enter veya Space ekranı kapatır.

| İstasyon | Yukarı | Aşağı | Sol | Sağ |
|---|---|---|---|---|
| NORTH MINE | – | IRON GATE | – | DUST WELLS |
| DUST WELLS | – | COAL HILL | NORTH MINE | EAST PORT |
| IRON GATE | NORTH MINE | RED CANYON | – | COAL HILL |
| COAL HILL | DUST WELLS | OLD BRIDGE | IRON GATE | EAST PORT |
| RED CANYON | IRON GATE | – | – | OLD BRIDGE |
| OLD BRIDGE | COAL HILL | – | RED CANYON | EAST PORT |
| EAST PORT | DUST WELLS | OLD BRIDGE | COAL HILL | BACK |

## Hareket ve ses
- Giriş: panel 48 px aşağıdan 0,20 sn'de kayar. Çıkış: 0,15 sn.
- Rota hemen değişir, animasyonu yok. Düğme ve istasyonda telgraf tıkı, ekran geçişinde kâğıt sesi.

## Veri
| Alan | Kaynak |
|---|---|
| İstasyon adı ve yeri, hat, dakika | Yeni `RouteMapDefinition` ScriptableObject. PDF değer vermediği için tasarımdaki örnek değerler kullanılır |
| Fırtınalar | `StormDefinition`; hattı tamamen kapatma seçeneği eklenir |
| Anlık hava | `StormClock` içindeki `Weather` |
| Rota ve süre | `RoutePlanner` |

## Erişilebilirlik
- En küçük metin 30 px. Kontrast: Ink / Light 11,9; Bad / Light 6,9; Dim / Paper 5,4; Rust / Paper 4,7. Çizgiler (sınır 3:1): Edge / Light 4,4; Orange / Light 3,3.
- Fırtına renge ek olarak kesikli çizgi, simge ve yazıyla; rota kalınlık ve koyu kenarla belli olur.

## Kabul kriterleri
- [x] 1920×1080 ekran görüntüsü tasarımla örtüşüyor
- [x] 16:10, 21:9 ve 1280×720'de panel taşmıyor
- [x] Rota, yukarıdaki dört zaman aralığında beklenen yolu ve dakikayı gösteriyor
- [x] 7 varışın hepsinde duraklar 4 satıra sığıyor
- [x] Fare ve klavye aynı varışı seçiyor
- [x] R; editörde, duraklatmada ve geri sararken ekran açmıyor
- [x] Esc ve BACK yolculuğa dönüyor, tren kaldığı yerden sürüyor
- [x] Ekran açıkken Update'te 0 B GC (yazı değişirken TMP yalnızca Editor'de bellek ayırır)
