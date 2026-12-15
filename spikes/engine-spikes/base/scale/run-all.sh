#!/usr/bin/env bash
set -euo pipefail
here=$(cd "$(dirname "$0")" && pwd)
for scenario in "1 1" "1 20" "20 1"; do
  echo "== projects × types: $scenario"
  "$here/run.sh" $scenario
done
"$here/report.sh" | tee "$here/../../artifacts/scale/report.md"
