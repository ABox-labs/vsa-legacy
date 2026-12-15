#!/usr/bin/env bash
set -euo pipefail
artifacts=$(cd "$(dirname "$0")/../.." && pwd)/artifacts/scale
echo "| Case | Spike | Findings | Fact time (s) | Load (s) |"
echo "|---|---|---|---|---|"
for results in "$artifacts"/results-p*-t*.txt; do
  case=$(basename "$results" .txt | sed -E 's/results-p([0-9]+)-t([0-9]+)/\1 × \2/')
  awk -v case="$case" '{
    fact = 0; load = 0; findings = ""
    for (i = 2; i <= NF; i++) {
      split($i, pair, "=")
      if (pair[1] == "findings") findings = pair[2]
      else if (pair[1] == "load") load = pair[2]
      else if (pair[1] != "build" || $1 == "analyzer") fact += pair[2]
    }
    printf "| %s | `%s` | %s | %.2f | %.2f |\n", case, $1, findings, fact / 1000, load / 1000
  }' "$results"
done
