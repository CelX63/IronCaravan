# Pause

Durum: **onaylandı ve kuruldu** (2026-12-27)

## Amaç ve bağlam
- Ne zaman görünür: `World` veya `Station` oynanırken Esc'e basınca. Durum: `Paused`.
- Ana eylem: RESUME.
- Tasarım: [Figma, 2 Pause](https://www.figma.com/design/v9boHuUmGH416KVQ8tyTaZ?node-id=1-134)
- Yığındaki yeri: oyunun üstündeki ilk ekran.

## Düzen (1920×1080)
| Bölge | Konum | Boyut | İçerik |
|---|---|---|---|
| Karartma | tam ekran | esner | `#171A21`, Figma'da %55, Unity'de %77 (doğrusal renk uzayında aynı koyuluk); arkadaki oyuna tıklamayı engeller |
| Panel | ekranın ortası | 540×474 | Ahşap çerçeveli kâğıt |
| Başlık | panel üstünden 72, ortalı | 90 px yazı | PAUSED |
| Ayraç | panel üstünden 171 | 396×6, Shade | |
| Düğmeler | panel üstünden 219, yandan 72 | 396 genişlik, dikey, 36 boşluk | RESUME, MAIN MENU |

## Öğeler
| Öğe | Bileşen | Metin | Durumlar |
|---|---|---|---|
| ResumeButton | Button / Main (84 px) | RESUME | normal, hover, basılı, odak |
| MainMenuButton | Button / Normal (60 px) | MAIN MENU | normal, hover, basılı, odak |

## İstek tablosu
| Girdi | Sinyal | Sonuç |
|---|---|---|
| Esc (oynarken) | PauseRequested | `Pause` yığına eklenir, oyun durur. Durum: `Paused` |
| RESUME veya Esc | BackRequested | `Pause` yığından çıkar, oyun kaldığı yerden sürer. Durum: `Playing` |
| MAIN MENU | MainMenuRequested | Yığın boşalır, `Boot` yüklenir. Durum: `Menu` |

## Duraklatma kuralları
- Tren, yolcular ve telgraf durur; menü hareketi durmaz (ölçeklenmemiş zaman).
- Sürüş, ray döşeme, geri alma ve T tuşu duraklatmada çalışmaz.
- Devam edince aynı mod açılır: yolculuk ya da ray editörü. Ray geçmişi korunur.
- MAIN MENU ile çıkınca döşenen raylar silinir; oyunda kayıt sistemi yok.
- Sahne değişirken zaman ölçeği 1'e döner.

## Gezinme
- İlk odak: RESUME. Sıra: RESUME → MAIN MENU; ok tuşları ve W/S, uçlarda durur.
- Enter veya Space seçer. Esc önceki ekrana, yani oyuna döner.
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
- [x] Esc iki sahnede de açıp kapatıyor; hızlı basmak ikinci bir ekran eklemiyor
- [x] Duraklatmada tren ilerlemiyor, ray döşenmiyor
- [x] Ray editöründen duraklatıp dönünce editör ve geri alma geçmişi aynı
- [x] Menü açıkken Update'te 0 B GC
