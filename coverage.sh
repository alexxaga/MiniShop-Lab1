#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
mode="${1:-after}"
case "$mode" in
  before) filter='Stage=Initial';;
  after) filter='Stage!=Performance';;
  *) echo 'Usage: bash coverage.sh before|after'; exit 2;;
esac
mkdir -p "results/$mode"
run_dir=$(mktemp -d "$(pwd)/results/$mode/run.XXXXXX")
dotnet test MiniShop.sln --filter "$filter" --collect 'XPlat Code Coverage' --settings coverage.runsettings --results-directory "$run_dir" --logger 'console;verbosity=normal'
report=$(find "$run_dir" -name coverage.cobertura.xml -type f -print -quit)
if [[ -z "$report" ]]; then echo 'Coverage report not found'; exit 1; fi
# Read integer totals rather than rounded rates; no additional tools/packages needed.
read_attr() { awk -v key="$1" 'match($0, key "=\"[0-9]+\"") {v=substr($0,RSTART,RLENGTH); split(v,a,"\""); print a[2]; exit}' "$report"; }
lc=$(read_attr lines-covered); lv=$(read_attr lines-valid)
bc=$(read_attr branches-covered); bv=$(read_attr branches-valid)
if [[ -z "$lc" || -z "$lv" || -z "$bc" || -z "$bv" || "$lv" -eq 0 || "$bv" -eq 0 ]]; then echo 'Invalid coverage totals'; exit 1; fi
{
  printf '\n========== MiniShop coverage: %s ==========\n' "$mode"
  awk -v c="$lc" -v t="$lv" 'BEGIN {printf "Line coverage:   %.2f%% (%d/%d)\n",100*c/t,c,t}'
  awk -v c="$bc" -v t="$bv" 'BEGIN {printf "Branch coverage: %.2f%% (%d/%d)\n",100*c/t,c,t}'
  printf 'XML: %s\n' "$report"
} | tee "$run_dir/summary.txt"
if [[ "$mode" == after && ( "$lc" -ne "$lv" || "$bc" -ne "$bv" ) ]]; then
  echo 'Coverage below 100%'; exit 1
fi
