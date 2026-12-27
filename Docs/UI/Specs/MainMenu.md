# MainMenu

Durum: **onay bekliyor** · Figma tasarımı onaylandı (2026-12-27)

## Amaç ve bağlam
- Ne zaman görünür: oyun açılınca (`Boot` sahnesi) ve duraklatmadan MAIN MENU seçilince. Durum: `Menu`.
- Ana eylem: START.
- Tasarım: [Figma, 1 Main menu](https://www.figma.com/design/v9boHuUmGH416KVQ8tyTaZ?node-id=1-87)
- Yığındaki yeri: `UIScreenStack`in en altındaki ekran.

## Düzen (1920×1080)
| Bölge | Konum | Boyut | İçerik |
|---|---|---|---|
| Arka plan | tam ekran | kamera görüntüsü | İstasyon ve duran tren; telgraf panosu kapalı |
| Panel | sol, üst ve alt kenardan 48 | 540 genişlik, dikeyde esner (984) | Ahşap çerçeveli kâğıt |
| Başlık | panel üstünden 96, ortalı | 90 px yazı, iki satır | IRON / CARAVAN |
| Ayraç | panel üstünden 306 | 396×6, Shade | |
| Ana düğmeler | panel üstünden 360, yandan 72 | 396 genişlik, dikey | START, 36 boşluk, TRACK EDITOR, 24 boşluk, STATION |
| Çıkış | panel altından 60, yandan 72 | 396×60 | QUIT |

START ile altındaki düğme arasında 24 yerine 36 px var: odak çerçevesi 9 px taşıyor.

## Öğeler
| Öğe | Bileşen | Metin | Durumlar |
|---|---|---|---|
| StartButton | Button / Main (84 px) | START | normal, hover, basılı, odak |
| TrackEditorButton | Button / Normal (60 px) | TRACK EDITOR | normal, hover, basılı, odak |
| StationButton | Button / Normal | STATION | normal, hover, basılı, odak |
| QuitButton | Button / Normal | QUIT | normal, hover, basılı, odak |

Sahne yüklenirken dört düğme de tıklama almaz; ikinci tıklama ikinci yükleme başlatmaz.

## İstek tablosu
| Düğme | Sinyal | Sonuç |
|---|---|---|
| START | StartRequested | `World` yüklenir, yolculuk açık. Durum: `Playing` |
| TRACK EDITOR | TrackEditorRequested | `World` yüklenir, ray editörü açık. Durum: `Playing` |
| STATION | StationRequested | `Station` yüklenir. Durum: `Playing` |
| QUIT | QuitRequested | `QuitConfirm` yığına eklenir. Durum: `Menu` |

## Gezinme
- İlk odak: START. Sıra: START → TRACK EDITOR → STATION → QUIT; ok tuşları ve W/S, uçlarda durur.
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
- [ ] 1920×1080 ekran görüntüsü Figma ile örtüşüyor
- [ ] 16:10, 21:9 ve 1280×720'de panel taşmıyor, pixeller belirgin biçimde bozulmuyor
- [ ] Dört düğme fare ve klavyeyle tablodaki sonucu veriyor
- [ ] Çift tıklama tek sahne yüklüyor
- [ ] Menü açıkken Update'te 0 B GC
