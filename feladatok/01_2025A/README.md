# 2025 A – Az elfoglalt Télapó

Téma: bemelegítő · Eredeti feladat és beküldés: https://progcont.hu/progcont/100397/?pid=492501

## A feladat

N név érkezik. Az elsőt megtartjuk, utána egy nevet csak akkor, ha ábécérendben az utoljára megtartott név után jön.

## Bemenet

Első sor: N. Utána N név, soronként egy.

## Kimenet

A megtartott nevek egy sorban, egy-egy szóközzel elválasztva.

## Minták

**1. minta** (`minta1.be` → `minta1.ki`)

```
5
eszter
anasztazia
judit
bela
zoe
csilla
```

```
eszter judit zoe
```

## Megjegyzés

A mintában N = 5, de 6 név jön. Pontosan N nevet olvassunk. Ábécérendhez `string.CompareOrdinal(a, b)`.

## Futtatás

```
cd feladatok/01_2025A
dotnet run < minta1.be
```

Windows PowerShellben: `Get-Content minta1.be | dotnet run`

A leírás az eredeti feladat rövid, saját szavas összefoglalója. Kétség esetén az eredeti szöveg és a minta dönt.
