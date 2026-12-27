# Station

Durum: **onaylandı ve kuruldu** (2026-12-27)

## Amaç ve bağlam
- Ne zaman görünür: `Station` sahnesinde, sefer boyunca açık duran ana panel. Durum: `Playing`.
- Ana eylem: DEPART. Tasarım: `Docs/UI/Designs/Station.png`.

## Düzen (1920×1080, panelin sol üst köşesinden)
Panel 48, 48; 540×984, dikeyde esner.

| Bölge | Konum | İçerik |
|---|---|---|
| Şehir | üstten 63, 60 px yazı, iki satır | SALT / JUNCTION |
| Bilgiler | 72, 228 / 276 / 324 | GOLD, PASSENGERS "5 OF 8", CARGO "17 OF 20 T" |
| Düğmeler | 72, 408 / 492 / 576 | BOARD NEXT, MARKET, WORKSHOP |
| Kalkış | 72, 702 ve 750 | READY TO LEAVE, DEPART (Main) |
| PAUSE | 72, 864 | 396×60 |

Hiç vagon kalmadıysa READY TO LEAVE yerine NO WAGONS LEFT yazar. Üstte ekran açıkken panel gizlenir.

## İstek tablosu
| Girdi | Sonuç |
|---|---|
| BOARD NEXT | Sıranın önündeki yolcu biner. Koltuk kalmayınca düğme pasifleşir, odak DEPART'a geçer |
| MARKET | `Market` açılır |
| WORKSHOP | `Workshop` açılır |
| DEPART | `RouteMap` açılır |
| PAUSE veya Esc | `Pause` açılır |

## Veri
Hepsi `Expedition`dan: şehir, altın, yolcu, yük.

## Kabul kriterleri
- [x] 1920×1080 görüntüsü tasarımla örtüşüyor; 21:9 ve 4:3'te panel taşmıyor
- [x] Yolcu sayısı binişte hemen yenileniyor
- [x] Duraklatma ve haritadan dönünce odak panele dönüyor
