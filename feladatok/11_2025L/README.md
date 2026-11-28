# 2025 L – Tócsa

Téma: csúszó ablak · Eredeti feladat és beküldés: https://progcont.hu/progcont/100397/?pid=492512

> Az eredeti oldalon csak a minta és egy rövid magyarázat látszik. Az alábbi teljes feladatszöveget ezekből írtuk meg; a korlátokat mi adtuk meg, az eredetiek nem ismertek.

## A feladat

Bence az iskola udvarán egy tócsa életét figyeli, és minden nap feljegyzi a déli hőmérsékletet. Ha a hőmérséklet 0 °C vagy annál kevesebb, a tócsa befagy. Ha fagy után megint melegebb lesz, a tócsa felenged.

Bence egy kísérlethez azt a **leghosszabb egybefüggő időszakot** keresi, amely alatt a tócsa **legfeljebb egy napon** fagyott be. Egybefüggő időszak: egymást követő napok sorozata, kihagyás nélkül.

Írj programot, amely megadja ennek a leghosszabb időszaknak a hosszát napokban!

## Bemenet

A standard bemenet egyetlen sorában n darab egész szám áll szóközzel elválasztva: a napi hőmérsékletek, időrendben (1 ≤ n ≤ 100 000, minden érték −100 és 100 közötti). A számok darabszáma nincs külön megadva.

## Kimenet

A standard kimenet egyetlen sorába egy egész számot kell írni: a leghosszabb olyan egybefüggő időszak hosszát, amelyben legfeljebb egy olyan nap van, amikor a hőmérséklet 0 vagy annál kisebb.

## Minta

**1. minta** (`minta1.be` → `minta1.ki`)

```
0 3 -2 -5 1 4 7 2 3 -2 5 8 0 1 9 13 10
```

```
8
```

**Magyarázat:** a fagyos napok értékei: 0, −2, −5, −2 és 0. A leghosszabb jó időszak az `1 4 7 2 3 -2 5 8` (az 5. naptól a 12. napig), ebben csak egy fagyos nap van (−2), a hossza 8. Ha még egy napot hozzávennénk, bármelyik oldalon egy második fagyos nap (−5 vagy 0) kerülne bele.

## Futtatás

```
cd feladatok/11_2025L
dotnet run < minta1.be
```

Windows PowerShellben: `Get-Content minta1.be | dotnet run`
