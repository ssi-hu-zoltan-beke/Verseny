# 2023 I – Game of Life

Téma: szimuláció · Eredeti feladat és beküldés: https://progcont.hu/progcont/100392/?pid=491005

## A feladat

Conway életjátéka n×n-es táblán, I generáción át. Egy cellának 8 szomszédja van. Élő cella: 2 vagy 3 élő szomszéddal életben marad, különben meghal. Üres cella: pontosan 3 élő szomszéddal életre kel.

## Bemenet

Első sor: n. Második sor: I. Utána n sor, n karakter: `x` = élő, `o` = üres.

## Kimenet

A tábla I generáció után, ugyanebben a formában.

## Minták

**1. minta** (`minta1.be` → `minta1.ki`)

```
5
1
ooxoo
xxxoo
oxxoo
oooox
oooxo
```

```
ooxoo
xooxo
xoxxo
ooxxo
ooooo
```

## Megjegyzés

A táblán kívüli mezők halottnak számítanak. Vigyázat: a régi táblából olvassunk, egy újba írjunk!

## Futtatás

```
cd feladatok/06_2023I
dotnet run < minta1.be
```

Windows PowerShellben: `Get-Content minta1.be | dotnet run`

A leírás az eredeti feladat rövid, saját szavas összefoglalója. Kétség esetén az eredeti szöveg és a minta dönt.
