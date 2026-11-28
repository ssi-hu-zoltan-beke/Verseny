# 2023 H – Szavazás

Téma: dinamikus programozás · Eredeti feladat és beküldés: https://progcont.hu/progcont/100392/?pid=492009

## A feladat

N választókerület. Az i. kerületben A_i szavazó az A pártra, B_i a B pártra szavaz, a kerület H_i mandátumot ér, és egy szavazó átbeszélése G_i érmébe kerül. Egy kerületet az nyer, akinek több szavazója van. Mennyi a legkisebb költség, amivel az A párt megszerzi a mandátumok többségét?

## Bemenet

Első sor: N. Utána N sor: A_i B_i H_i G_i. (N ≤ 100, H_i ≤ 10000, A_i + B_i páratlan, a mandátumok összege páratlan.)

## Kimenet

Egyetlen egész: a legkisebb költség.

## Minták

**1. minta** (`minta1.be` → `minta1.ki`)

```
5
1 2 1 1
1 2 2 2
1 2 3 3
1 2 4 4
1 2 5 5
```

```
8
```

**2. minta** (`minta2.be` → `minta2.ki`)

```
5
1 2 1 1
1 2 2 2
1 2 3 3
1 4 4 4
1 4 5 10
```

```
12
```

**3. minta** (`minta3.be` → `minta3.ki`)

```
5
1 2 1 1
1 2 2 2
1 2 3 3
1 4 4 4
1 4 11 10
```

```
20
```

## Megjegyzés

Először egy kerületre külön: hány szavazót kell átbeszélni, és az mennyibe kerül?

## Futtatás

```
cd feladatok/13_2023H
dotnet run < minta1.be
```

Windows PowerShellben: `Get-Content minta1.be | dotnet run`

A leírás az eredeti feladat rövid, saját szavas összefoglalója. Kétség esetén az eredeti szöveg és a minta dönt.
