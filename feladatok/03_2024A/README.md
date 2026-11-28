# 2024 A – Bináris átalakítások

Téma: bemelegítő · Eredeti feladat és beküldés: https://progcont.hu/progcont/100395/?pid=491016

## A feladat

Az n szám bináris alakja mögé a lehető legrövidebb (azon belül a legkisebb) nem üres bitsorozatot írjuk, hogy a kapott szám osztható legyen 5-tel. A kapott számot kell kiírni tízes számrendszerben.

## Bemenet

Egyetlen egész szám: n.

## Kimenet

Egyetlen egész szám.

## Minták

**1. minta** (`minta1.be` → `minta1.ki`)

```
8
```

```
35
```

**2. minta** (`minta2.be` → `minta2.ki`)

```
5
```

```
10
```

## Megjegyzés

8 = 1000₂, mögé 11 → 100011₂ = 35. Gondolkodjatok: mit jelent számként, ha egy bináris szám mögé L bitet írunk?

## Futtatás

```
cd feladatok/03_2024A
dotnet run < minta1.be
```

Windows PowerShellben: `Get-Content minta1.be | dotnet run`

A leírás az eredeti feladat rövid, saját szavas összefoglalója. Kétség esetén az eredeti szöveg és a minta dönt.
