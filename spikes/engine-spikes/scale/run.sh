#!/usr/bin/env bash
set -uo pipefail
count=$1
here=$(cd "$(dirname "$0")" && pwd)
spikes=$(cd "$here/.." && pwd)
rules=$("$here/make.sh" "$count")
root=$(dirname "$(dirname "$rules")")
dotnet build "$rules" -v q -nologo > /dev/null
results="$here/artifacts/results-$count.txt"
: > "$results"

for approach in build-log msbuild-args workspace buildalyzer reflection; do
  output=$(cd "$spikes/$approach" && timeout 1800 dotnet run -- check "$rules" 2>&1)
  steps=$(echo "$output" | awk '/ ms$/ { printf "%s=%s ", $1, $2 }')
  findings=$(echo "$output" | awk '/findings:/ { print $3 }')
  echo "$approach findings=$findings $steps" | tee -a "$results"
done

dotnet build "$spikes/analyzer/Analyzer.csproj" -v q -nologo > /dev/null
start=$(date +%s%N)
warnings=$(dotnet build "$rules" --no-incremental -nologo \
  -p:CustomAfterMicrosoftCommonTargets="$spikes/analyzer/Umpire.targets" \
  -p:UmpireRulesFolder="$root/out/bin/Rules/debug/" -p:UmpireRoot="$root/" \
  -p:ArtifactsPath="$root/out-analyzer" 2>&1 | grep "UMP001" | sed -E 's# \[/.*\]$##' | sort -u | wc -l)
end=$(date +%s%N)
dotnet build-server shutdown > /dev/null 2>&1
echo "analyzer findings=$warnings build=$(( (end - start) / 1000000 ))" | tee -a "$results"
