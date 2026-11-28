# 2024 E – A nagy emberrablás

Téma: csúszó ablak · Eredeti feladat és beküldés: https://progcont.hu/progcont/100395/?pid=491020

## A feladat

Van n pénzünk, m napig kell szobát bérelni, és adottak az egymást követő napok szobaárai. Ha van m egymás utáni nap, amelynek az összege legfeljebb n, a legolcsóbb ilyen összeg a válasz. Ha nincs, akkor a leghosszabb olyan egymás utáni szakasz hossza, amelynek az összege legfeljebb n.

## Bemenet

Első sor: n m. Második sor: az árak (legfeljebb 100 pozitív egész).

## Kimenet

Egyetlen pozitív egész.

## Minták

**1. minta** (`minta1.be` → `minta1.ki`)

```
10 2
3 7 6 3
```

```
9
```

**2. minta** (`minta2.be` → `minta2.ki`)

```
50 3
10 40 5 8 47
```

```
2
```

## Megjegyzés

Az árak száma nincs megadva: ami a második sorban van, az mind ár.

## Futtatás

```
cd feladatok/10_2024E
dotnet run < minta1.be
```

Windows PowerShellben: `Get-Content minta1.be | dotnet run`

A leírás az eredeti feladat rövid, saját szavas összefoglalója. Kétség esetén az eredeti szöveg és a minta dönt.
