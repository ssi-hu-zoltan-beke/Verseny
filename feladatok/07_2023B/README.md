# 2023 B – Brainf.ck

Téma: szimuláció · Eredeti feladat és beküldés: https://progcont.hu/progcont/100392/?pid=491004

## A feladat

Egy pici programnyelv értelmezője. Parancsok: `>` `<` mutató jobbra/balra, `+` `-` a cella növelése/csökkentése, `.` a cella értékének kiírása, `[` ... `]` ciklus, amíg a cella nem 0, és `,ddd`, ami a cellába írja a háromjegyű ddd számot.

## Bemenet

Egy sor: a program (legfeljebb 500 karakter).

## Kimenet

A `.` parancsokkal kiírt számok egy sorban, szóközzel elválasztva.

## Minták

**1. minta** (`minta1.be` → `minta1.ki`)

```
++.>+++++.[<+>-]<.>.
```

```
2 5 7 0
```

**2. minta** (`minta2.be` → `minta2.ki`)

```
,250.++++++.,007.
```

```
250 0 7
```

## Megjegyzés

A szalag 100 cellás és körkörös (a 99. után a 0. jön). A cellák 0–255 közöttiek, és körbefordulnak (255 + 1 = 0, 0 − 1 = 255). Nincs végtelen ciklus. A 2. minta saját példa.

## Futtatás

```
cd feladatok/07_2023B
dotnet run < minta1.be
```

Windows PowerShellben: `Get-Content minta1.be | dotnet run`

A leírás az eredeti feladat rövid, saját szavas összefoglalója. Kétség esetén az eredeti szöveg és a minta dönt.
