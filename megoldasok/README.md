# Megoldások magyarázattal

Minden mappában egy teljes, kommentezett megoldás van (`Program.cs`) és a minták. A fájl elején egy keretes blokk magyarázza el a feladatot, az ötletet, a hatékonyságot és a tipikus buktatókat; a kódban soronként vannak a kommentek.

Javasolt használat: előbb a `feladatok/` mappában próbálkozzatok, és csak utána nézzétek meg itt a megoldást. Ha valami másképp jött ki, az is lehet jó, ha a teszt JÓ-t ír.

Futtatás és ellenőrzés a Verseny mappából: `./teszt.sh megoldasok/04_2024J` (Windows: `.\teszt.ps1 megoldasok\04_2024J`).

Minden megoldás a verseny bírálójához hasonló mono C# fordítóval lett lefordítva, és a mintákon helyes eredményt ad. Véletlen bemeneteken egy második, független megoldással is össze lett hasonlítva.

| Feladat | Mit tanulunk belőle |
| --- | --- |
| [2025 A – Az elfoglalt Télapó](01_2025A/Program.cs) | egy menet, utolsó elem megjegyzése, CompareOrdinal |
| [2024 K – A térkép](02_2024K/Program.cs) | Manhattan-távolság, minimum + holtverseny egy menetben |
| [2024 A – Bináris átalakítások](03_2024A/Program.cs) | bináris hozzáfűzés = szorzás 2-vel, maradék |
| [2024 J – PIN](04_2024J/Program.cs) | összes kombináció jegyenkénti építéssel |
| [2024 B – Csigavonal](05_2024B/Program.cs) | iránytömb, csigavonal lépésszámai |
| [2023 I – Game of Life](06_2023I/Program.cs) | szimuláció két táblával |
| [2023 B – Brainf.ck](07_2023B/Program.cs) | értelmező, zárójelpárok veremmel |
| [2024 H – A kód](08_2024H/Program.cs) | Eratoszthenész szitája, Legendre-képlet |
| [2024 I – Titkosítás](09_2024I/Program.cs) | maradékos aritmetika, moduláris inverz |
| [2024 E – A nagy emberrablás](10_2024E/Program.cs) | csúszó ablak, két mutató |
| [2025 L – Tócsa](11_2025L/Program.cs) | két mutató számlálóval |
| [2023 K – Kirándulás Manhattanben](12_2023K/Program.cs) | DP rácson, út visszafejtése |
| [2023 H – Szavazás](13_2023H/Program.cs) | 0/1 hátizsák DP |
| [2025 J – Hógolyó](14_2025J/Program.cs) | részhalmaz-összeg DP, kettéosztás |
| [2024 G – A zár](15_2024G/Program.cs) | rekurzió memoizálással |
| [2023 D – Leghosszabb (szorgalmi, ez a legnehezebb)](16_2023D/Program.cs) | gráf + bitmaszk DP |
