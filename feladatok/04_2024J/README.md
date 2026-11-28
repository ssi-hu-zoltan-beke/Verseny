# 2024 J – PIN

Téma: bemelegítő · Eredeti feladat és beküldés: https://progcont.hu/progcont/100395/?pid=491025

## A feladat

Telefonbillentyűzet: 1 2 3 / 4 5 6 / 7 8 9, a 0 a 8 alatt. Minden látott számjegy lehet önmaga vagy egy vízszintes/függőleges szomszédja (átlós nem). Ki kell írni az összes lehetséges PIN-t.

## Bemenet

Egy sor, 1–8 számjegy (lehet vezető nulla).

## Kimenet

Az összes lehetséges kód növekvő sorrendben, egyszer-egyszer, szóközzel elválasztva.

## Minták

**1. minta** (`minta1.be` → `minta1.ki`)

```
007
```

```
004 007 008 084 087 088 804 807 808 884 887 888
```

## Megjegyzés

Akár több százezer kód is lehet: `StringBuilder`-rel írjunk ki. A kód szöveg marad (a 004 vezető nullája kell).

## Futtatás

```
cd feladatok/04_2024J
dotnet run < minta1.be
```

Windows PowerShellben: `Get-Content minta1.be | dotnet run`

A leírás az eredeti feladat rövid, saját szavas összefoglalója. Kétség esetén az eredeti szöveg és a minta dönt.
