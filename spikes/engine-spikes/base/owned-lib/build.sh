#!/usr/bin/env bash
set -euo pipefail
here=$(cd "$(dirname "$0")" && pwd)
dotnet build "$here/Shared/Shared.csproj" -c Release -v q -nologo
cp "$here/../../artifacts/base/owned-lib/bin/Shared/release/Shared.dll" "$here/../sample-app/lib/Shared.dll"
echo "$here/../sample-app/lib/Shared.dll"
