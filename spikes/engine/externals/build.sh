#!/usr/bin/env bash
set -euo pipefail
here=$(cd "$(dirname "$0")" && pwd)
dotnet build "$here/Shared/Shared.csproj" -c Release -v q -nologo
cp "$here/../artifacts/bin/Shared/release/Shared.dll" "$here/Shared.dll"
echo "$here/Shared.dll"
