# Market

Durum: **onaylandı ve kuruldu** · tasarım onaylandı (2026-12-27)

## Amaç ve bağlam
- Ne zaman görünür: `World`de yolculuk modunda M'ye basınca. Durum: `Paused`.
- Neden `World`: vagonlar orada. Auto-Arrange'in sonucu ekran kapanınca trende görülür.
- Ana eylem: AUTO-LOAD.
- Tasarım: `Docs/UI/Designs/Market.png` (Figma kullanım sınırı dolu olduğu için yerelde çizildi). Görüntüdeki istasyon yalnızca örnek arka plandır.
- Yığındaki yeri: oyunun üstündeki ilk ekran.

## Düzen (1920×1080)
Konumlar panelin sol üst köşesinden.

| Bölge | Konum | Boyut | İçerik |
|---|---|---|---|
| Panel | ekranın ortası | 1824×984 | Ahşap çerçeveli kâğıt |
| Başlık | üstten 63, ortalı | 90 px yazı | MARKET |
| Ayraç | 72, 162 | 1680×6, Shade | |
| Tablo başlığı | 72, 204 | 1212×60 | GOODS, PRICE, WEIGHT, RARITY, WAGON |
| Satırlar | 72, 276 | 1212×600, satır 60 | 10 satır görünür, altta 3 px Shade çizgi |
| Kaydırma çubuğu | 1302, 276 | 18×600 | 10'dan fazla mal varsa görünür |
| Doluluk | 1356, 204 | 396 genişlik | CARGO WAGON, 396×36 çubuk, 17 OF 20 T |
| AUTO-LOAD | 1356, 342 | 396×84 | |
| Ayraç | 1356, 453 | 396×3, Shade | |
| Tren sırası | 1356, 480 | 396 genişlik, satır 39 | TRAIN ORDER, vagon sayısı, ilk 3 vagon |
| AUTO-ARRANGE | 1356, 648 | 396×60 | |
| LEADERBOARD | 1356, 780 | 396×60 | |
| BACK | 1356, 864 | 396×60 | |

Tablo sütunları (tablonun solundan): GOODS 24, PRICE 300–492, WEIGHT 504–720, RARITY 732–984, WAGON sağdan 24. Sayılar sağa, yazılar sola yaslı.

### Ekran oranı
Panel, ekranın dar kenarına göre ölçeklenir (Canvas Scaler: Expand). Diğer ekranlardaki 0,5 oranı 21:9'da yüksekliği 935'e, 16:10'da genişliği 1821'e düşürür ve bu panel sığmaz.

## Öğeler
| Öğe | Bileşen | Metin | Durumlar |
|---|---|---|---|
| PriceHeader, WeightHeader, RarityHeader | Button / Normal | PRICE, WEIGHT, RARITY | normal, hover, basılı, odak; seçili sütunda ok |
| GoodsRow | satır | veriden | normal, yüklü (Light zemin ve LOADED yazısı) |
| AutoLoadButton | Button / Main | AUTO-LOAD | normal, hover, basılı, odak, devre dışı |
| AutoArrangeButton | Button / Normal | AUTO-ARRANGE | normal, hover, basılı, odak, devre dışı |
| LeaderboardButton | Button / Normal | LEADERBOARD | normal, hover, basılı, odak |
| BackButton | Button / Normal | BACK | normal, hover, basılı, odak |

### Boş durumlar
| Durum | Görünüm |
|---|---|
| Yük vagonu yok | AUTO-LOAD devre dışı, çubuk boş, altında NO CARGO WAGON |
| Hiç vagon yok | AUTO-ARRANGE devre dışı, listede NO WAGONS |
| Tek vagon | AUTO-ARRANGE devre dışı |
| 3'ten fazla vagon | İlk 3 vagon listelenir; başlığın sağında toplam yazar (5 WAGONS) |

## İstek tablosu
| Girdi | Sinyal | Sonuç |
|---|---|---|
| M (yolculukta) | MarketRequested | `Market` yığına eklenir, oyun durur. Durum: `Paused` |
| PRICE, WEIGHT, RARITY | SortRequested(sütun) | Tablo sıralanır. Yeni sütun azalan başlar, aynı sütuna tekrar basmak yönü çevirir. Eşit satırlar önceki sırasını korur |
| AUTO-LOAD | AutoLoadRequested | Lokomotife en yakın yük vagonu, değer/ağırlık oranına göre yeniden doldurulur |
| AUTO-ARRANGE | AutoArrangeRequested | Vagonlar ağırdan hafife dizilir, lokomotif başta kalır |
| LEADERBOARD | LeaderboardRequested | `Leaderboard` yığına eklenir. Durum: `Paused` |
| BACK veya Esc | BackRequested | `Market` yığından çıkar, yolculuk sürer. Durum: `Playing` |

## Kurallar
- M, ray editöründe ve duraklatma ekranında çalışmaz.
- İkinci kez AUTO-LOAD önceki yükü boşaltır; mal iki kez yüklenmez. Yük taşıyan vagon varsa hep o vagon doldurulur.
- Vagon ağırlığı = vagonun kendisi + yükü.
- Mal satışı ve para bu ekranda yok.
- Sıralama, yük ve vagon dizilişi `World` açık kaldıkça korunur.

## Gezinme
- İlk odak: AUTO-LOAD; devre dışıysa PRICE.
- Sağ sütun yukarıdan aşağı: AUTO-LOAD → AUTO-ARRANGE → LEADERBOARD → BACK. Devre dışı düğme atlanır.
- Başlıklar soldan sağa: PRICE → WEIGHT → RARITY → AUTO-LOAD. Sağ sütunda sol tuşu RARITY'ye döner.
- Ok tuşları ve WASD, uçlarda durur. Enter veya Space seçer.
- Fare tekerleği tabloyu satır satır kaydırır.
- `Leaderboard`dan dönünce odak LEADERBOARD düğmesindedir.

## Hareket ve ses
- Giriş: panel 48 px aşağıdan 0,20 sn'de kayar. Çıkış: 0,15 sn.
- Sıralama, yükleme ve dizme sonucu hemen görünür. Düğmede telgraf tıkı, ekran geçişinde kâğıt sesi.

## Veri
| Alan | Kaynak |
|---|---|
| Mal adı, fiyat, ağırlık, nadirlik | `CargoDefinition` ScriptableObject. PDF değer vermediği için tasarımdaki 10 örnek mal kullanılır |
| Tablo sırası, otomatik yük | `MarketBoard` |
| Vagon türü, ağırlığı, kapasitesi | `WagonDefinition` |
| Tren sırası | `TrainChain` |

## Erişilebilirlik
- En küçük metin 30 px. Kontrast: Ink / Paper 9,8; Ink / Light 11,9; Good / Light 6,1; Dim / Paper 5,4; Light / Wood 8,9.
- Yüklü mal renge ek olarak LOADED yazısıyla belli olur; sıralama yönü okla gösterilir.

## Kabul kriterleri
- [x] 1920×1080 ekran görüntüsü tasarımla örtüşüyor
- [x] 16:10, 21:9 ve 1280×720'de panel taşmıyor
- [x] Üç sütun iki yönde sıralıyor; eşit satırlar yer değiştirmiyor
- [x] AUTO-LOAD kapasiteyi aşmıyor, tekrar basınca yük ikiye katlanmıyor
- [x] AUTO-ARRANGE sonrası sahnedeki vagonlar listeyle aynı sırada
- [x] Vagonsuz trende hata çıkmıyor, düğmeler devre dışı
- [x] Esc ve BACK yolculuğa dönüyor, tren kaldığı yerden sürüyor
- [x] Ekran açıkken Update'te 0 B GC (yazı değişirken TMP yalnızca Editor'de bellek ayırır)
