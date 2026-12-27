# Market

Durum: **onaylandı ve kuruldu** (2026-12-28). İstasyona taşındı, para eklendi.

## Amaç ve bağlam
- Ne zaman görünür: `Station`da MARKET seçilince. Durum: `Paused`. Başlık şehrin adını taşır.
- Ana eylem: SELL ALL. Tasarım: `Docs/UI/Designs/Market.png`.

## Düzen (1920×1080, panelin sol üst köşesinden)
Panel ortada, 1824×984; ekrana her oranda sığar (Canvas Scaler: Expand).

| Bölge | Konum | İçerik |
|---|---|---|
| Başlık | üstten 63, 90 px yazı | IRON GATE MARKET |
| Tablo başlığı | 72, 204; 1212×60 | GOODS, PRICE, WEIGHT, RARITY, WAGON |
| Satırlar | 72, 276; 1212×600, satır 60 | 10 mal, altta 3 px çizgi |
| Kaydırma çubuğu | 1302, 276; 18×600 | Yalnızca 10'dan fazla mal varsa |
| Altın ve yük | 1356, 204 ve 270 | GOLD, CARGO "17 OF 20 T", 396×36 çubuk |
| SELL ALL, AUTO-LOAD | 1356, 366 ve 468 | 396×84, 396×60 |
| Tren sırası | 1356, 576 | İlk 3 vagon; daha uzunsa başlıkta toplam |
| AUTO-ARRANGE, LEADERBOARD, BACK | 1356, 720 / 798 / 876 | 396×60 |

## Satır durumları
| Durum | Görünüm |
|---|---|
| Vagonda | Light zemin, LOADED; odakta SELL |
| Alınabilir | Odakta BUY |
| Altın yetmiyor | Odakta NO GOLD |
| Hiçbir vagona sığmıyor | Odakta NO ROOM |
| Şehirde ucuz / pahalı | Adın yanında LOW / HIGH |

## İstek tablosu
| Girdi | Sonuç |
|---|---|
| Satır (Enter, Space, tık) | Mal vagondaysa satılır, değilse alınır |
| PRICE, WEIGHT, RARITY | Tablo sıralanır; aynı sütun yönü çevirir, eşit satırlar sırasını korur |
| SELL ALL | Vagondaki bütün mallar bu şehrin fiyatıyla satılır |
| AUTO-LOAD | Değer/ağırlık oranı en yüksek maldan başlayarak altının ve yerin yettiği kadar alır; HIGH malları almaz |
| AUTO-ARRANGE | Vagonlar ağırdan hafife dizilir; istasyondaki tren de değişir |
| LEADERBOARD | `Leaderboard` açılır |
| BACK veya Esc | `Station`a dönülür |

## Kurallar
- Her maldan bir parti taşınır; bir parti tek bir vagona sığmalıdır.
- Fiyat: ucuz %70, pahalı %140, diğerleri %100. Aynı şehirde alış ve satış fiyatı aynıdır.
- Kopan vagon taşıdığı malları da götürür.

## Gezinme
- İlk odak ilk satır. Yukarı ucu PRICE'a, sağ SELL ALL'a gider. Devre dışı düğme atlanır.
- Odaktaki düğme devre dışı kalırsa odak AUTO-LOAD'a, o da kapalıysa BACK'e geçer.

## Veri
| Alan | Kaynak |
|---|---|
| Mal | `CargoDefinition` |
| Şehir fiyatları | `Data/Market.asset` (`MarketDefinition`), oyunda `PriceBook` |
| Alım satım | `Market`, sıralama `MarketBoard`, dizme `TrainArranger` ve `TrainChain` |

## Kabul kriterleri
- [x] 1920×1080 görüntüsü tasarımla örtüşüyor; 21:9 ve 4:3'te taşmıyor
- [x] Alım, satım, SELL ALL ve AUTO-LOAD altını ve yükü doğru değiştiriyor
- [x] Yüksüz, vagonsuz ve altınsız durumda hata yok
- [x] AUTO-ARRANGE sonrası sahnedeki vagonlar listeyle aynı sırada
