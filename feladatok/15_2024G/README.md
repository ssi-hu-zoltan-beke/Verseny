# 2024 G – A zár

Téma: dinamikus programozás · Eredeti feladat és beküldés: https://progcont.hu/progcont/100395/?pid=491022

## A feladat

Egy nulla nélküli számjegysor. Ha az első jegy d, akkor választunk egy k-t (1 ≤ k ≤ d), letöröljük az első k karaktert, és az új első jegyből levonunk k-t, ha az eredmény pozitív marad. A számot teljesen el kell tüntetni úgy, hogy az utolsó lépésben az első jegy pontosan a hátralévő hossz legyen. Lehetséges-e?

## Bemenet

Egy sor: a szám.

## Kimenet

1, ha lehetséges, különben 0.

## Minták

**1. minta** (`minta1.be` → `minta1.ki`)

```
7645
```

```
1
```

**2. minta** (`minta2.be` → `minta2.ki`)

```
12345
```

```
0
```

**3. minta** (`minta3.be` → `minta3.ki`)

```
3531211749446117
```

```
1
```

## Megjegyzés

Ha a levonás nem maradna pozitív, a 3. minta csak akkor jön ki, ha a jegy változatlan marad (és a lépés nem tilos). Ezt a minták kipróbálásával lehet kideríteni.

## Futtatás

```
cd feladatok/15_2024G
dotnet run < minta1.be
```

Windows PowerShellben: `Get-Content minta1.be | dotnet run`

A leírás az eredeti feladat rövid, saját szavas összefoglalója. Kétség esetén az eredeti szöveg és a minta dönt.
