# MainMenu

Durum: **onaylandı ve kuruldu** (2026-12-27)

## Amaç ve bağlam
- Ne zaman görünür: oyun açılınca (`Boot` sahnesi) ve duraklatmadan MAIN MENU seçilince. Durum: `Menu`.
- Ana eylem: START.
- Tasarım: `Docs/UI/Designs/MainMenu.png`
- Yığındaki yeri: `UIScreenStack`in en altındaki ekran.

## Düzen (1920×1080)
| Bölge | Konum | Boyut | İçerik |
|---|---|---|---|
| Arka plan | tam ekran | kamera görüntüsü | İstasyon ve duran tren; telgraf panosu kapalı |
| Panel | sol, üst ve alt kenardan 48 | 540 genişlik, dikeyde esner (984) | Ahşap çerçeveli kâğıt |
| Başlık | panel üstünden 96, ortalı | 90 px yazı, iki satır | IRON / CARAVAN |
| Ayraç | panel üstünden 306 | 396×6, Shade | |
| Ana düğmeler | panel üstünden 360, yandan 72 | 396 genişlik, dikey | START |
| Çıkış | panel altından 60, yandan 72 | 396×60 | QUIT |

Oyuna tek giriş START'tır; öbür sahnelere oyunun içinden geçilir.

## Öğeler
| Öğe | Bileşen | Metin | Durumlar |
|---|---|---|---|
| StartButton | Button / Main (84 px) | START | normal, hover, basılı, odak |
| QuitButton | Button / Normal | QUIT | normal, hover, basılı, odak |

Sahne yüklenirken iki düğme de tıklama almaz; ikinci tıklama ikinci yükleme başlatmaz.

## İstek tablosu
| Düğme | Sinyal | Sonuç |
|---|---|---|
| START | StartRequested | Yeni sefer başlar, ekran kararır, `Station` açılır. Durum: `Playing` |
| QUIT | QuitRequested | `QuitConfirm` yığına eklenir. Durum: `Menu` |

## Gezinme
- İlk odak: START. Sıra: START → QUIT; ok tuşları ve W/S, uçlarda durur.
- Enter veya Space seçer.
- Esc bir şey yapmaz: altında dönülecek ekran yok.
- Çıkış onayından dönünce odak QUIT düğmesindedir.
- Fare bir düğmenin üstüne gelince odak oraya geçer; ekranda aynı anda tek ok görünür.

## Hareket ve ses
- Giriş: panel 48 px aşağıdan 0,20 sn'de kayar. Çıkış: 0,15 sn. Konum 3 px'lik adımlara oturur.
- Düğme tepkisi 0,10 sn içinde. Seçmede telgraf tıkı, ekran geçişinde kâğıt sesi.

## Veri
Gösterilen değişken veri yok.

## Erişilebilirlik
- En küçük metin 30 px. Kontrast: Ink / Paper 9,8; Light / Wood 8,9; Light / Rust 5,8.
- Seçili düğme renge ek olarak ok ve çerçeveyle belli olur.

## Kabul kriterleri
- [x] 1920×1080 ekran görüntüsü tasarımla örtüşüyor
- [x] 16:10, 21:9 ve 1280×720'de panel taşmıyor, pixeller belirgin biçimde bozulmuyor
- [x] İki düğme fare ve klavyeyle tablodaki sonucu veriyor
- [x] Çift tıklama tek sahne yüklüyor
- [x] Menü açıkken Update'te 0 B GC
