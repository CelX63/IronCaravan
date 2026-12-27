# Iron Caravan: UI Stil Rehberi

Durum: **onaylandı** (2026-12-27)

Görünümün kaynağı istasyondaki telgraf panosu: krem kâğıt, koyu ahşap çerçeve, turuncu vurgu, pixel yazı. Başka bir oyun referans alınmadı.

- Stil sayfası: `StyleSheet.png`
- Örnek görünüm: `SampleMenu.png` (yalnızca stili gösterir; menüdeki düğmeler kesin liste değildir)

## Pixel ızgarası
- 1 UI pixeli = 1080p'de 3 ekran pixeli. Oyun dünyası da aynı oranda çizilir.
- Bütün boyut, boşluk ve hareketler 3'ün katıdır. Ara değer, yumuşatma ve döndürme yok.

## Renkler

| Ad | Hex | Kullanım |
|---|---|---|
| Ink | `#3A2418` | Ana metin, dış çizgi |
| Paper | `#E6D2A2` | Panel zemini |
| Light | `#F4E8C6` | Koyu zemindeki metin |
| Dim | `#684B2B` | İkincil ve devre dışı metin |
| Shade | `#C9AD78` | Ayraç, devre dışı düğme |
| Wood | `#54361F` | Düğme |
| Edge | `#8A6239` | Çerçeve, düğmenin üst ışığı |
| Rust | `#8F431C` | Ana eylem, hover |
| Orange | `#C2652A` | Klavye odağı, köşe perçinleri |
| Glow | `#E08A4F` | Ana eylemin üst ışığı |
| Iron | `#232833` | Koyu tam ekran zemin |
| Good | `#4B5A2E` | Başarı |
| Warn | `#E0A03C` | Uyarı zemini (üstünde Ink) |
| Bad | `#8A2C36` | Hata |

### Kontrast
Sınır: normal metin 4,5:1, devre dışı metin 3:1.

| Metin / zemin | Oran |
|---|---|
| Ink / Paper | 9,8 |
| Light / Wood | 8,9 |
| Light / Rust | 5,8 |
| Light / Iron | 12,1 |
| Ink / Warn | 6,4 |
| Good / Paper | 5,0 |
| Bad / Paper | 5,7 |
| Dim / Paper | 5,4 |
| Dim / Shade (devre dışı) | 3,7 |

Başarı ve hata yalnızca renkle verilmez, yanında her zaman yazı olur.

## Yazı
- Tek aile: **IronTelegraph**. Bu proje için çizildi, dış lisansı yok.
- Yalnızca büyük harf (telgraf dili). Oyun metni İngilizce; Türkçe istenirse Ç, Ğ, İ, Ö, Ş, Ü harfleri çizilip eklenir.
- Boyutlar (1080p): gövde ve düğme 30 px, başlık 60 px, ekran adı 90 px.
- Metin görsele gömülmez. Uzun metin sola yaslanır; yalnızca başlık ve düğme ortalanır.

## Şekil
- **Panel:** 15 px ahşap çerçeve, krem zemin, dört köşede turuncu perçin, sağ altta 6 px düz gölge. Köşeler dik.
- **Düğme:** 60 px yüksek, üstte 3 px ışık, altta 3 px gölge. Ana eylem 84 px yüksek ve Rust rengi.
- Her ekranda tek ana eylem olur. Çıkış diğerlerinden ayrı durur ve onay ister.

## Düğme durumları

| Durum | Görünüm |
|---|---|
| Normal | Wood zemin, Light yazı |
| Hover | Rust zemin, solda ok |
| Basılı | Ink zemin, 3 px aşağı iner |
| Klavye odağı | 6 px turuncu çerçeve, solda ok |
| Devre dışı | Shade zemin, Dim yazı |

## İkonlar
- 16×16 UI pixeli (48 px), dolgulu, en fazla 3 renk. CelPride ile çizilir, dış ikon seti kullanılmaz.

## Boşluk
- 12 / 24 / 48 / 72 px. Panel iç boşluğu 48 px, düğme arası 24 px, ekran kenarı 48 px.

## Hareket
- Panel açılışı 0,20 sn aşağıdan kayar, kapanışı 0,15 sn. Yavaşlayarak durur, konum 3 px'lik adımlara oturur.
- Hover ve basma geri bildirimi 0,10 sn içinde.

## Ses
- Düğmede kısa telgraf tıkı, ekran geçişinde kâğıt sesi.

## Geri tuşu
- Esc ve her alt ekrandaki BACK düğmesi bir önceki ekrana döner (PDF s. 15, `UIScreenStack`).
