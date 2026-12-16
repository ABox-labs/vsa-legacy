#!/usr/bin/env bash
set -uo pipefail
here=$(cd "$(dirname "$0")" && pwd)
spike=$(cd "$here/../.." && pwd)
tool=${TOOL:-$spike/artifacts/bin/Tool/debug/umpire.dll}
dotnet build "$spike/engine/tool/Tool.csproj" -v q -nologo > /dev/null
for projects in 1 20; do
  app=$("$here/make.sh" "$projects")
  for run in 1 2 3; do
    output=$(cd "$app" && dotnet "$tool" check 2>&1)
    steps=$(echo "$output" | awk '/ ms$/ { printf "%s=%s ", $(NF-2), $(NF-1) }')
    echo "p$projects run$run $steps $(echo "$output" | grep -E '^[0-9]+ rules')"
  done
done
