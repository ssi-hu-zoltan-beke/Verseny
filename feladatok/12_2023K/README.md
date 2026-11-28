# 2023 K – Kirándulás Manhattanben

Téma: dinamikus programozás · Eredeti feladat és beküldés: https://progcont.hu/progcont/100392/?pid=491007

## A feladat

n×m-es rács, minden mezőn egy egész szám (−100 és 100 között). A bal felső sarokból a jobb alsóba csak jobbra vagy lefelé lépve kell eljutni úgy, hogy az érintett mezők összege a legnagyobb legyen. Az utat kell kiírni.

## Bemenet

Első sor: n. Második sor: m. Utána n sor, soronként m egész (n, m ≤ 200).

## Kimenet

Egy sor: az út mezői `sor,oszlop` alakban, szóközzel elválasztva, a `0,0`-tól az `n-1,m-1`-ig. Az optimum egyértelmű.

## Minták

**1. minta** (`minta1.be` → `minta1.ki`)

```
4
4
98 18 -28 68
-76 57 -74 -75
-70 25 80 54
13 91 34 -33
```

```
0,0 0,1 1,1 2,1 2,2 2,3 3,3
```

## Megjegyzés

200×200-as rácson csillagászati számú út van, nem lehet mindet kipróbálni.

## Futtatás

```
cd feladatok/12_2023K
dotnet run < minta1.be
```

Windows PowerShellben: `Get-Content minta1.be | dotnet run`

A leírás az eredeti feladat rövid, saját szavas összefoglalója. Kétség esetén az eredeti szöveg és a minta dönt.
