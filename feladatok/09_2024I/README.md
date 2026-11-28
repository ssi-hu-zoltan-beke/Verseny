# 2024 I – Titkosítás

Téma: számelmélet · Eredeti feladat és beküldés: https://progcont.hu/progcont/100395/?pid=491024

## A feladat

A karakterek számai: a–z = 0–25, A–Z = 26–51, szóköz = 52. A titkosítás: y = K·x + L (mod 53). A második sor két (eredeti, titkosított) karakterpárt ad meg, ebből kell kitalálni K-t és L-t, és visszafejteni az első sort.

## Bemenet

Első sor: a titkosított szöveg (betűk és szóközök). Második sor: négy karakter szóközzel elválasztva: eredeti1 titkos1 eredeti2 titkos2.

## Kimenet

Egy sor: a visszafejtett szöveg.

## Minták

**1. minta** (`minta1.be` → `minta1.ki`)

```
xYMxJjoFhCJlxFx j
a x l Y
```

```
alma korte barack
```

## Megjegyzés

Az első sort `ReadLine()`-nal kell olvasni, mert a szóköz is adat. A második sorban a karakterek a 0., 2., 4. és 6. helyen vannak.

## Futtatás

```
cd feladatok/09_2024I
dotnet run < minta1.be
```

Windows PowerShellben: `Get-Content minta1.be | dotnet run`

A leírás az eredeti feladat rövid, saját szavas összefoglalója. Kétség esetén az eredeti szöveg és a minta dönt.
