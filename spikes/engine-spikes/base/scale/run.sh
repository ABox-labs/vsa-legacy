#!/usr/bin/env bash
set -uo pipefail
projects=$1
types=$2
here=$(cd "$(dirname "$0")" && pwd)
approaches=$(cd "$here/../../approaches" && pwd)
artifacts=$(cd "$here/../.." && pwd)/artifacts/scale
rules=$("$here/make.sh" "$projects" "$types")
root=$(dirname "$(dirname "$rules")")
dotnet build "$rules" -v q -nologo > /dev/null
results="$artifacts/results-p$projects-t$types.txt"
: > "$results"

for approach in none build-log msbuild-args workspace buildalyzer reflection; do
  output=$(cd "$approaches/$approach" && timeout 1800 dotnet run -- check "$rules" 2>&1)
  steps=$(echo "$output" | awk '/ ms$/ { printf "%s=%s ", $1, $2 }')
  findings=$(echo "$output" | awk '/findings:/ { print $3 }')
  echo "$approach findings=$findings $steps" | tee -a "$results"
done

dotnet build "$approaches/analyzer/Analyzer.csproj" -v q -nologo > /dev/null
dotnet build-server shutdown > /dev/null 2>&1
start=$(date +%s%N)
warnings=$(dotnet build "$rules" --no-incremental -nologo \
  -p:CustomAfterMicrosoftCommonTargets="$approaches/analyzer/Umpire.targets" \
  -p:UmpireRulesFolder="$root/out/bin/Rules/debug/" -p:UmpireRoot="$root/" \
  -p:ArtifactsPath="$root/out-analyzer" 2>&1 | grep "UMP001" | sed -E 's# \[/.*\]$##' | sort -u | wc -l)
end=$(date +%s%N)
dotnet build-server shutdown > /dev/null 2>&1
echo "analyzer findings=$warnings build=$(( (end - start) / 1000000 ))" | tee -a "$results"
