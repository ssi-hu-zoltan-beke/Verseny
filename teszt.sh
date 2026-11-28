#!/bin/bash
# Használat: ./teszt.sh 01_2025A            (a feladatok mappából)
#            ./teszt.sh megoldasok/01_2025A (a kész megoldás)
if [[ "$1" == */* ]]; then dir="$1"; else dir="feladatok/$1"; fi
[ -d "$dir" ] || { echo "Nincs ilyen feladat: $dir"; exit 1; }
dotnet build "$dir" -v q -nologo > /dev/null || { echo "FORDÍTÁSI HIBA"; dotnet build "$dir" -v q -nologo; exit 1; }
for be in "$dir"/minta*.be; do
  ki="${be%.be}.ki"
  kapott=$(dotnet run --no-build --project "$dir" < "$be")
  if [ "$kapott" == "$(cat "$ki")" ]; then echo "JÓ     $(basename "$be")"
  else echo "HIBÁS  $(basename "$be")"; echo "  várt:   $(head -c 300 "$ki")"; echo "  kapott: $(echo "$kapott" | head -c 300)"; fi
done
