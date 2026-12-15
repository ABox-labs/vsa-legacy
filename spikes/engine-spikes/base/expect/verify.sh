#!/usr/bin/env bash
set -uo pipefail
here=$(cd "$(dirname "$0")" && pwd)
spikes=$(cd "$here/../.." && pwd)
out="$spikes/artifacts/verify"
rules="$spikes/base/rules/Rules.csproj"
approaches=(none build-log msbuild-args workspace buildalyzer reflection analyzer)
mkdir -p "$out"

for approach in "${approaches[@]:0:6}"; do
  (cd "$spikes/approaches/$approach" && timeout 1800 dotnet run -- check "$rules" > "$out/$approach.txt" 2>&1)
done
dotnet build "$rules" -v q -nologo > /dev/null
dotnet build "$spikes/approaches/analyzer/Analyzer.csproj" -v q -nologo > /dev/null
dotnet build-server shutdown > /dev/null 2>&1
dotnet build "$spikes/base/sample-app/Storage/Storage.csproj" --no-incremental -nologo \
  -p:CustomAfterMicrosoftCommonTargets="$spikes/approaches/analyzer/Umpire.targets" \
  -p:ArtifactsPath="$spikes/artifacts/approaches/analyzer/sample" 2>&1 | grep "UMP001" | sort -u > "$out/analyzer.txt"
dotnet build-server shutdown > /dev/null 2>&1

{
  printf "| Case | Expected |"
  for approach in "${approaches[@]}"; do printf " \`%s\` |" "$approach"; done
  printf "\n|---|---|"
  for approach in "${approaches[@]}"; do printf -- "---|"; done
  printf "\n"
  while IFS='|' read -r case expected text; do
    printf "| %s | %s |" "$case" "$expected"
    for approach in "${approaches[@]}"; do
      if grep -qF -- "$text" "$out/$approach.txt"; then found=yes; else found=no; fi
      if [ "$found" = "$expected" ]; then printf " ✓ |"; else printf " ✗ |"; fi
    done
    printf "\n"
  done < "$here/expectations.txt"
} | tee "$out/report.md"
