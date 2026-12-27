# QuitConfirm

Durum: **onaylandı ve kuruldu** (2026-12-27)

## Amaç ve bağlam
- Ne zaman görünür: ana menüde QUIT seçilince. Durum: `Menu`.
- Ana eylem: BACK. Yanlışlıkla çıkmayı önler.
- Tasarım: [Figma, 3 Quit confirmation](https://www.figma.com/design/v9boHuUmGH416KVQ8tyTaZ?node-id=1-167)
- Yığındaki yeri: `MainMenu`nün üstünde; ana menü arkada görünür kalır.

## Düzen (1920×1080)
| Bölge | Konum | Boyut | İçerik |
|---|---|---|---|
| Karartma | tam ekran | esner | `#171A21`, Figma'da %55, Unity'de %77 (doğrusal renk uzayında aynı koyuluk); ana menüye tıklamayı engeller |
| Panel | ekranın ortası | 780×414 | Ahşap çerçeveli kâğıt |
| Başlık | panel üstünden 72, ortalı | 60 px yazı | QUIT GAME? |
| Metin | panel üstünden 147, ortalı | 30 px yazı | THE CARAVAN WILL WAIT. STOP. |
| Düğmeler | panel altından 84, yandan 72 | yatay, 36 boşluk, dikeyde ortalı | BACK, QUIT |

## Öğeler
| Öğe | Bileşen | Metin | Durumlar |
|---|---|---|---|
| BackButton | Button / Main (300×84) | BACK | normal, hover, basılı, odak |
| ConfirmQuitButton | Button / Normal (300×60) | QUIT | normal, hover, basılı, odak |

## İstek tablosu
| Girdi | Sinyal | Sonuç |
|---|---|---|
| BACK veya Esc | BackRequested | `QuitConfirm` yığından çıkar, ana menü geri gelir. Durum: `Menu` |
| QUIT | QuitConfirmed | Oyun kapanır; Unity Editor'da Play durur |

## Gezinme
- İlk odak: BACK. Sıra: BACK → QUIT; sol/sağ ok ve A/D, uçlarda durur.
- Enter veya Space seçer. Esc önceki ekrana döner.
- Odak bu ekrandayken arkadaki ana menü düğmelerine geçemez.
- Fare bir düğmenin üstüne gelince odak oraya geçer.

## Hareket ve ses
- Giriş: panel 48 px aşağıdan 0,20 sn'de kayar, karartma hemen gelir. Çıkış: 0,15 sn.
- Düğme tepkisi 0,10 sn içinde. Seçmede telgraf tıkı, açılış ve kapanışta kâğıt sesi.

## Veri
Gösterilen değişken veri yok.

## Erişilebilirlik
- En küçük metin 30 px. Kontrast: Ink / Paper 9,8; Light / Wood 8,9; Light / Rust 5,8.
- Seçili düğme renge ek olarak ok ve çerçeveyle belli olur.

## Kabul kriterleri
- [x] 1920×1080 ekran görüntüsü Figma ile örtüşüyor
- [x] 16:10, 21:9 ve 1280×720'de panel ortada, karartma tam ekran
- [x] BACK ve Esc ana menüye dönüyor, odak QUIT düğmesinde
- [x] Yalnızca QUIT çıkışı onaylıyor; açılışta basılan Enter kapatmıyor
- [ ] Oyunun gerçekten kapanması derlenmiş oyunda denenecek
- [x] Menü açıkken Update'te 0 B GC
