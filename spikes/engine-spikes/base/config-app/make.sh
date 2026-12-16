#!/usr/bin/env bash
set -euo pipefail
here=$(cd "$(dirname "$0")" && pwd)
spikes=$(cd "$here/../.." && pwd)
app="$spikes/artifacts/config-app"
rm -rf "$app"
mkdir -p "$app"
cp -r "$spikes/base/sample-app/Notes" "$spikes/base/sample-app/Storage" "$spikes/base/sample-app/lib" "$app/"
cp "$here/.umpireconfig" "$app/"
sed -i 's#</Project>#  <ItemGroup>\n    <ProjectReference Include="'"$spikes"'/base/pack/Pack.csproj" />\n  </ItemGroup>\n</Project>#' "$app/Notes/Notes.csproj"
echo "$app"
