# 2024 H – A kód

Téma: számelmélet · Eredeti feladat és beküldés: https://progcont.hu/progcont/100395/?pid=491023

## A feladat

Az n! prímtényezős felbontását kell kiírni.

## Bemenet

Egyetlen pozitív egész: n (n ≤ 4000).

## Kimenet

Egy sor: a prímek növekvő sorrendben. Ha a kitevő 1, csak a prím, egyébként `p^k`. A tagok között ` * ` (szóköz, csillag, szóköz).

## Minták

**1. minta** (`minta1.be` → `minta1.ki`)

```
25
```

```
2^22 * 3^10 * 5^6 * 7^3 * 11^2 * 13 * 17 * 19 * 23
```

## Megjegyzés

4000! kiszámolhatatlanul nagy. Kell egyáltalán kiszámolni?

## Futtatás

```
cd feladatok/08_2024H
dotnet run < minta1.be
```

Windows PowerShellben: `Get-Content minta1.be | dotnet run`

A leírás az eredeti feladat rövid, saját szavas összefoglalója. Kétség esetén az eredeti szöveg és a minta dönt.
