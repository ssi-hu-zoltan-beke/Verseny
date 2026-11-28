# 2024 B – Csigavonal

Téma: szimuláció · Eredeti feladat és beküldés: https://progcont.hu/progcont/100395/?pid=491017

## A feladat

Páratlan n×n-es mátrix. A középső elemtől indulunk jobbra, és az óramutatóval ellentétes irányban, kifelé csavarodó csigavonalon haladunk, amíg a bal felső sarokba (M[0][0]) nem érünk. 1 a válasz, ha a bejárt értékek sosem csökkennek, különben 0.

## Bemenet

Első sor: n (páratlan). Utána n sor, soronként n egész szám.

## Kimenet

1 vagy 0.

## Minták

**1. minta** (`minta1.be` → `minta1.ki`)

```
5
1 2 3 4 5
6 7 8 9 10
11 12 13 14 15
16 17 18 19 20
21 22 23 24 25
```

```
0
```

**2. minta** (`minta2.be` → `minta2.ki`)

```
3
9 8 7
4 5 6
1 2 3
```

```
1
```

## Megjegyzés

A [0,0] mezőnél megállunk, nem járjuk be az egész mátrixot (a 2. minta csak így ad 1-et).

## Futtatás

```
cd feladatok/05_2024B
dotnet run < minta1.be
```

Windows PowerShellben: `Get-Content minta1.be | dotnet run`

A leírás az eredeti feladat rövid, saját szavas összefoglalója. Kétség esetén az eredeti szöveg és a minta dönt.
