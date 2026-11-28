# 2023 D – Leghosszabb (szorgalmi)

Téma: gráf, bitmaszk · Eredeti feladat és beküldés: https://progcont.hu/progcont/100392/?pid=492004

## A feladat

N jegy, mindegyiken egy szám. A leghosszabb láncot kell megtalálni különböző jegyekből, ahol az egymás melletti jegyek számainak van közös prímtényezője. A lánc hosszát kell kiírni.

## Bemenet

Első sor: N (N ≤ 20). Második sor: N szám (≤ 100000).

## Kimenet

Egyetlen egész: a leghosszabb lánc hossza.

## Minták

**1. minta** (`minta1.be` → `minta1.ki`)

```
7
1 3 5 7 11 13 17
```

```
1
```

**2. minta** (`minta2.be` → `minta2.ki`)

```
7
2 4 8 16 32 64 128
```

```
7
```

**3. minta** (`minta3.be` → `minta3.ki`)

```
16
1 124 34 45 43 22221 65537 1023 2 4 8 16 32 3 9 27
```

```
13
```

## Megjegyzés

Két számnak akkor van közös prímtényezője, ha a legnagyobb közös osztójuk nagyobb 1-nél. N ≤ 20 nagyon kicsi: ez utal a megoldásra.

## Futtatás

```
cd feladatok/16_2023D
dotnet run < minta1.be
```

Windows PowerShellben: `Get-Content minta1.be | dotnet run`

A leírás az eredeti feladat rövid, saját szavas összefoglalója. Kétség esetén az eredeti szöveg és a minta dönt.
