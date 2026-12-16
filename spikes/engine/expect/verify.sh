#!/usr/bin/env bash
set -uo pipefail
here=$(cd "$(dirname "$0")" && pwd)
engine=$(cd "$here/.." && pwd)
out="$engine/artifacts/verify"
mkdir -p "$out"
dotnet build "$engine/tool/Tool.csproj" -v q -nologo > /dev/null
umpire() { (cd "$engine/sample-app" && dotnet "$engine/artifacts/bin/Tool/debug/umpire.dll" check "$@"); }

umpire > "$out/app.txt" 2>&1
umpire --architecture "Sample.Pack.SamplePack, Sample.Pack" > "$out/pack.txt" 2>&1

{
  echo "| Case | Expected | Result |"
  echo "|---|---|---|"
  while IFS='|' read -r case expected text; do
    if grep -qF -- "$text" "$out/app.txt"; then found=yes; else found=no; fi
    if [ "$found" = "$expected" ]; then result="✓"; else result="✗"; fi
    echo "| $case | $expected | $result |"
  done < "$here/expectations.txt"
  echo
  echo "App architecture: $(grep -E '^[0-9]+ rules' "$out/app.txt")"
  echo "Pack architecture: $(grep -E '^[0-9]+ rules' "$out/pack.txt")"
} | tee "$out/report.md"
