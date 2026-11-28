# 2025 J – Hógolyó

Téma: dinamikus programozás · Eredeti feladat és beküldés: https://progcont.hu/progcont/100397/?pid=492510

> Az eredeti oldalon csak a minta és egy rövid magyarázat látszik. Az alábbi teljes feladatszöveget ezekből írtuk meg; a korlátokat mi adtuk meg, az eredetiek nem ismertek.

## A feladat

Az osztály hógolyócsatára készül, de a tanár szerint túl sok a hó az udvaron. Ezért a következő játékot találja ki: N darab hógolyó van, mindegyiknek ismert a mérete (egy pozitív egész szám).

Egy lépésben kiválasztunk két hógolyót, és egymásnak ütjük őket. A kisebb teljesen szétesik, és a nagyobbról is lehullik ugyanannyi hó, amekkora a kisebb volt. Ha az egyik mérete a, a másiké b, akkor a helyükön egyetlen, |a − b| méretű hógolyó marad. Ha a két hógolyó egyforma, mindkettő szétesik, és a helyükön egy 0 méretű „hógolyó” marad.

A lépéseket addig ismételjük, amíg egyetlen hógolyó marad. A tanár azt szeretné, ha ez a lehető legkisebb lenne.

Írj programot, amely megadja, mekkora lehet **a legkisebb** megmaradó hógolyó mérete, ha a lépéseket a lehető legjobb sorrendben végezzük!

## Bemenet

A standard bemenet első sorában egy egész szám áll: N (1 ≤ N ≤ 30), a hógolyók száma. A következő N sorban egy-egy pozitív egész szám áll, a hógolyók mérete (mindegyik legfeljebb 1000).

## Kimenet

A standard kimenet egyetlen sorába egy egész számot kell írni: a legkisebb lehetséges végső méretet.

## Minta

**1. minta** (`minta1.be` → `minta1.ki`)

```
4
1
2
3
4
```

```
0
```

**Magyarázat:** az 1-est a 2-essel ütjük: marad egy 1-es. A 3-ast a 4-essel ütjük: marad egy 1-es. A két 1-est egymásnak ütjük: marad 0. Ennél kisebb nem lehet.

**2. minta** (`minta2.be` → `minta2.ki`, saját példa)

```
3
2
7
4
```

```
1
```

**Magyarázat:** például 7 és 4 → 3, utána 3 és 2 → 1. A 0 nem érhető el, mert a méretek összege (13) páratlan.

## Futtatás

```
cd feladatok/14_2025J
dotnet run < minta1.be
```

Windows PowerShellben: `Get-Content minta1.be | dotnet run`
