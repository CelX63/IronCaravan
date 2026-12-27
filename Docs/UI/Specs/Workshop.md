# Workshop

Durum: **onaylandı ve kuruldu** (2026-12-28). GO TO CANYON kanyonu açar.

## Amaç ve bağlam
- Ne zaman görünür: `Station`da WORKSHOP seçilince. Durum: `Paused`.
- Ana eylem: BUY. Tasarım: `Docs/UI/Designs/Workshop.png`.

## Düzen (1920×1080, panelin sol üst köşesinden)
Panel ortada, 1824×984 (Canvas Scaler: Expand).

| Bölge | Konum | İçerik |
|---|---|---|
| Sütun adları | üstten 210 | PART 96, GIVES 480, OWNED, PRICE |
| Satırlar | 72, 258; 1230×120 | Ad, ne verdiği, adet, fiyat, BUY 150×60 |
| Kanyon | 96, 780 | RED CANYON LINE, GO TO CANYON; hat bitince pasif, yanında OLD BRIDGE IS OPEN |
| Altın | 1356, 204 | GOLD |
| Tren | 1356, 276 | LOCOMOTIVE ve en çok 11 vagon, satır 39 |
| BACK | 1356, 852 | 396×84 (Main) |

## Parçalar
| Parça | Fiyat | Verdiği | Üst sınır |
|---|---|---|---|
| CARGO WAGON | 150 | 20 T | toplam 11 vagon |
| ARMORED WAGON | 200 | 8 koltuk | toplam 11 vagon |
| TRACK | 15 | 1 kanyon karosu | 13 |
| BOILER | 250 | %25 hız | 1 |

## Kurallar
- Yeni vagon trenin sonuna eklenir ve istasyonda hemen görünür.
- Altın yetmiyorsa fiyat Bad renkte, düğme yerine NO GOLD. Sınır dolunca FULL.
- Hiç vagon kalmadıysa ve altın bir yük vagonuna yetmiyorsa zırhlı vagon FREE olur. Boş yük vagonu olup en ucuz malı alamayan oyuncu için de aynıdır; böylece oyun tıkanmaz.
- Odaktaki BUY kaybolursa odak BACK'e geçer.

## Veri
`Data/Workshop.asset` (`WorkshopDefinition`), kazan hızı `Data/Balance.asset`. Mantık: `Workshop`.

## Kabul kriterleri
- [x] 1920×1080 görüntüsü tasarımla örtüşüyor; 21:9 ve 4:3'te taşmıyor
- [x] Alınan vagon listede, panelde ve sahnede görünüyor
- [x] Vagonsuz ve altınsız oyuncu bedava vagonla devam edebiliyor
- [x] GO TO CANYON kanyona gider, Esc bu ekrana döner
- [x] Kazan alınınca tren %25 hızlı
