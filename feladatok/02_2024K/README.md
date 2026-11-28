# 2024 K – A térkép

Téma: bemelegítő · Eredeti feladat és beküldés: https://progcont.hu/progcont/100395/?pid=491026

## A feladat

8×8-as térkép: egy `p` (ahol állunk), `u` (nagy valószínűségű) és `m` (kis valószínűségű) mezők, a többi `~`. Ha van `u`, csak azok közül, különben az `m` mezők közül kell kiírni a `p`-hez legközelebbieket. A távolság Manhattan-távolság (|sorkülönbség| + |oszlopkülönbség|).

## Bemenet

8 sor, mindegyikben 8 karakter szóközzel elválasztva.

## Kimenet

A legközelebbi célmezők `[sor,oszlop]` alakban (0-tól számozva), sor, majd oszlop szerinti sorrendben, szóközzel elválasztva.

## Minták

**1. minta** (`minta1.be` → `minta1.ki`)

```
p ~ ~ ~ ~ ~ ~ ~
~ u ~ ~ ~ ~ m ~
u ~ ~ ~ ~ ~ ~ ~
~ ~ ~ ~ ~ ~ ~ ~
~ ~ ~ ~ u ~ ~ ~
~ ~ ~ ~ ~ ~ ~ ~
~ ~ ~ ~ ~ ~ ~ ~
~ ~ ~ ~ ~ ~ ~ ~
```

```
[1,1] [2,0]
```

## Megjegyzés

A mellékelt minta saját példa, nem az eredeti feladat mintája (azt nézd meg a linken).

## Futtatás

```
cd feladatok/02_2024K
dotnet run < minta1.be
```

Windows PowerShellben: `Get-Content minta1.be | dotnet run`

A leírás az eredeti feladat rövid, saját szavas összefoglalója. Kétség esetén az eredeti szöveg és a minta dönt.
