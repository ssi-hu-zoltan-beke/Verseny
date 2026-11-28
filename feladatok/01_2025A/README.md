# 2025 A – Az elfoglalt Télapó

Téma: bemelegítő · Eredeti feladat és beküldés: https://progcont.hu/progcont/100397/?pid=492501

> Az eredeti oldalon csak a minta és egy rövid magyarázat látszik. Az alábbi teljes feladatszöveget ezekből írtuk meg; a korlátokat mi adtuk meg, az eredetiek nem ismertek.

## A feladat

Télapó idén nagyon elfoglalt, ezért a gyerekek levelei közül nem tud mindegyikkel foglalkozni. A leveleket abban a sorrendben veszi a kezébe, ahogy a postás hozta őket, és a következő szabályt követi:

- Az első levelet mindig megtartja.
- Minden további levelet csak akkor tart meg, ha a feladó neve ábécérendben **később** következik, mint az utoljára megtartott levél feladójáé. A többit félreteszi.

Írj programot, amely megadja, kiknek a leveleit tartja meg Télapó!

## Bemenet

A standard bemenet első sorában egy egész szám áll: N (1 ≤ N ≤ 1000), a levelek száma. A következő N sorban egy-egy név áll, a levelek érkezési sorrendjében. A nevek az angol ábécé kisbetűiből állnak, hosszuk legalább 1 és legfeljebb 20 karakter.

## Kimenet

A standard kimenet egyetlen sorába a megtartott levelek feladóinak nevét kell írni, a megtartás sorrendjében, egy-egy szóközzel elválasztva.

Két név összehasonlítása a szokásos ábécérend szerint történik, betűről betűre: az első eltérő betű dönt. Ha az egyik név a másik eleje (pl. `ann` és `anna`), a rövidebb van előrébb. Két egyforma név esetén a második nem kerül később sorra, tehát nem tartjuk meg.

## Minta

**1. minta** (`minta1.be` → `minta1.ki`)

```
5
eszter
anasztazia
judit
bela
zoe
csilla
```

```
eszter judit zoe
```

**Magyarázat:** az `eszter` az első, megtartjuk. Az `anasztazia` ábécében előrébb van, mint az `eszter`, ezt félretesszük. A `judit` később jön, mint az `eszter`, megtartjuk. A `bela` előrébb van, mint a `judit`, félretesszük. A `zoe` később jön, mint a `judit`, megtartjuk.

Megjegyzés: az eredeti mintában az N = 5 után 6 név áll. A programnak pontosan N nevet kell feldolgoznia, így a `csilla` már nem számít.

## Futtatás

```
cd feladatok/01_2025A
dotnet run < minta1.be
```

Windows PowerShellben: `Get-Content minta1.be | dotnet run`
