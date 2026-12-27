# Canyon

Durum: **kuruldu** (2026-12-28). Ayrı bir arayüz ekranı yok; bilgiyi kanyondaki tabela verir.

## Amaç ve bağlam
- Ne zaman görünür: `Workshop`ta GO TO CANYON seçilince. `World` sahnesi yolculuk yerine kanyonla açılır.
- Amaç: soldaki hattı sağdaki hatta bağlayıp OLD BRIDGE'i açmak.

## Tabela
Üstte kalan ray, altta 3 saniyede bir değişen ipucu.

| Durum | Yazı |
|---|---|
| Hat eksik | TRACK LEFT: n ve CLICK TO LAY / R TURNS THE TRACK / RIGHT CLICK LIFTS / CTRL-Z TO UNDO / ESC TO GO BACK |
| Hat bağlı | LINE CONNECTED ve OLD BRIDGE IS OPEN / ESC TO GO BACK |

## İstek tablosu
| Girdi | Sonuç |
|---|---|
| Sol tık | Seçili ray konur (yeşil önizleme: konabilir, kırmızı: konamaz) |
| Sağ tık | Ray kalkar, eldeki raya geri eklenir |
| R | Sıradaki ray parçası |
| Ctrl+Z / Ctrl+Y | Geri / ileri alır |
| Esc | `Station` açılır, `Workshop` ekranı önde gelir |

## Kurallar
- Yalnızca atölyeden alınan kadar ray konur. Çözüm 13 ray ister.
- Konan raylar oyun boyunca kalır. Geri alma geçmişi kanyondan çıkınca sıfırlanır.
- Hat bağlanınca haritadaki COAL HILL, RED CANYON ve EAST PORT – OLD BRIDGE hatları açılır; kanyon artık değiştirilemez.
- Kanyondayken fırtına saati durur.

## Kabul kriterleri
- [x] Ray kalmayınca yeni ray konmuyor
- [x] Kanyondan çıkıp dönünce raylar yerinde
- [x] Hat bağlanınca OLD BRIDGE'e yola çıkılabiliyor
- [x] 21:9 ve 4:3'te tabela ve kanyon görünüyor
- [x] Her karede 0 B GC; yalnızca tabela yazısı değişirken küçük bir ayırma olur
